using System.Collections.Concurrent;

namespace ET
{
    /// <summary>
    /// 定时向运行中的游戏进程拉 Fiber/Scene，写入 ServerMonitorNotifier。
    /// 启停进程不在这里做。
    /// </summary>
    public class ServerMonitorBackgroundService : BackgroundService
    {
        private readonly ServerMonitorNotifier notifier;
        private readonly ServerService servers;
        private readonly ILogger<ServerMonitorBackgroundService> logger;
        private readonly int pollingIntervalSeconds;
        private readonly ConcurrentDictionary<int, int> failureCounts = new();
        private readonly ConcurrentDictionary<int, byte> pendingQueries = new();
        private const int MaxBackoffCycles = 6;
        private int pollCycle;
        private bool initialProbeCompleted;

        public ServerMonitorBackgroundService(
            ServerMonitorNotifier notifier,
            ServerService servers,
            AdminActorService actorService,
            IConfiguration configuration,
            ILogger<ServerMonitorBackgroundService> logger)
        {
            this.notifier = notifier;
            this.servers = servers;
            this.logger = logger;
            this.pollingIntervalSeconds = configuration.GetValue<int>("Monitoring:PollingIntervalSeconds");
            if (this.pollingIntervalSeconds <= 0)
            {
                throw new InvalidOperationException("Monitoring:PollingIntervalSeconds must be greater than zero");
            }

            actorService.OnServerStatusChanged += (processId, status) =>
            {
                this.logger.LogDebug("Push: process {ProcessId} status -> {Status}", processId, status);
                this.notifier.UpdateServers(this.servers.GetAllServers());
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield();
            this.logger.LogInformation("Server monitor polling started (interval: {Interval}s)", this.pollingIntervalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await PollAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    this.logger.LogError(ex, "Error during server monitoring poll");
                }

                await Task.Delay(TimeSpan.FromSeconds(this.pollingIntervalSeconds), stoppingToken);
            }
        }

        private async Task PollAsync(CancellationToken ct)
        {
            this.pollCycle++;

            if (!this.initialProbeCompleted)
            {
                if (ActorRpcBridge.Instance == null)
                {
                    this.logger.LogDebug("Waiting for ET runtime to initialize...");
                    return;
                }

                this.initialProbeCompleted = true;
                this.logger.LogInformation("Initial probe: discovering running servers via ET network...");
                await Task.WhenAll(this.servers.GetAllServers().Select(s => PollServerAsync(s.ProcessId, ct)));
            }

            List<ServerInfo> allServers = this.servers.GetAllServers();
            this.notifier.UpdateServers(allServers);

            foreach (ServerInfo server in allServers.Where(s => s.Status != ServerStatus.Running))
            {
                this.notifier.RemoveProcessData(server.ProcessId);
                this.failureCounts.TryRemove(server.ProcessId, out _);
            }

            await Task.WhenAll(allServers
                .Where(server => server.Status == ServerStatus.Running && ShouldPoll(server.ProcessId))
                .Select(server => PollServerAsync(server.ProcessId, ct)));
        }

        private bool ShouldPoll(int processId)
        {
            if (!this.failureCounts.TryGetValue(processId, out int failures) || failures == 0)
            {
                return true;
            }

            int skipCycles = Math.Min(failures, MaxBackoffCycles);
            return this.pollCycle % (skipCycles + 1) == 0;
        }

        private async Task PollServerAsync(int processId, CancellationToken ct)
        {
            if (!this.pendingQueries.TryAdd(processId, 0))
            {
                return;
            }

            try
            {
                Task<List<FiberInfo>> fibersTask = this.servers.GetFibersAsync(processId);
                Task<List<SceneInfo>> scenesTask = this.servers.GetScenesAsync(processId);
                await Task.WhenAll(fibersTask, scenesTask);
                List<FiberInfo> fibers = await fibersTask;
                List<SceneInfo> scenes = await scenesTask;
                if (fibers.Count == 0 && scenes.Count == 0)
                {
                    this.failureCounts.AddOrUpdate(processId, 1, (_, count) => count + 1);
                    return;
                }

                this.failureCounts.TryRemove(processId, out _);
                this.notifier.UpdateFibers(processId, fibers);
                this.notifier.UpdateScenes(processId, scenes);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                this.failureCounts.AddOrUpdate(processId, 1, (_, count) => count + 1);
                this.logger.LogDebug(ex, "Failed to poll process {ProcessId}", processId);
            }
            finally
            {
                this.pendingQueries.TryRemove(processId, out _);
            }
        }
    }
}
