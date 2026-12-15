namespace ET
{
    public class ServerService
    {
        private readonly LogService logService;
        private readonly AdminActorService adminActorService;
        private readonly AgentActorService agentActorService;
        private readonly ConfigService configService;
        private readonly ILogger<ServerService> logger;

        public event Action OnProcessStatusChanged = delegate { };

        public bool MaintenanceMode { get; private set; }

        public ServerService(LogService logService, AdminActorService adminActorService, AgentActorService agentActorService, ConfigService configService, ILogger<ServerService> logger)
        {
            this.logService = logService;
            this.adminActorService = adminActorService;
            this.agentActorService = agentActorService;
            this.configService = configService;
            this.logger = logger;
            MaintenanceMode = configService.MaintenanceEnabled;
        }

        public List<ServerInfo> GetAllServers()
        {
            string startConfig = Options.Instance.StartConfig;
            List<ServerInfo> servers = new();
            foreach (var processConfig in Tables.Instance.DTStartProcessConfig.DataList)
            {
                if (!string.Equals(processConfig.StartConfig, startConfig))
                {
                    continue;
                }

                int processId = processConfig.Id;
                if (processId == Options.Instance.Process)
                {
                    continue;
                }

                var processScenes = Tables.Instance.DTStartSceneConfig.GetByProcess(processId);
                if (processScenes.Count > 0 && processScenes[0].Type is SceneType.Admin or SceneType.Agent)
                {
                    continue;
                }

                servers.Add(new ServerInfo
                {
                    ProcessId = processId,
                    Name = string.Join(", ", processScenes.ConvertAll(s => s.Name)),
                    Status = adminActorService.IsProcessAlive(processId) ? ServerStatus.Running : ServerStatus.Stopped,
                    InnerIP = processConfig.InnerIP,
                    InnerPort = processConfig.Port,
                    OuterIP = processConfig.OuterIP,
                    OuterPort = processScenes.Count == 1 ? processScenes[0].Port : 0,
                });
            }

            return servers;
        }

        public Task<List<FiberInfo>> GetFibersAsync(int processId)
        {
            return adminActorService.GetFibersAsync(processId);
        }

        public Task<List<SceneInfo>> GetScenesAsync(int processId)
        {
            return adminActorService.GetScenesAsync(processId);
        }

        public async Task<List<SceneInfo>> GetAllScenesAsync()
        {
            List<SceneInfo>[] results = await Task.WhenAll(
                GetAllServers().Where(s => s.Status == ServerStatus.Running).Select(s => GetScenesAsync(s.ProcessId)));
            List<SceneInfo> all = new();
            foreach (List<SceneInfo> scenes in results)
            {
                all.AddRange(scenes);
            }

            return all;
        }

        public async Task<bool> StartServerAsync(int processId)
        {
            if (MaintenanceMode)
            {
                return false;
            }

            return await SendProcessCommandAsync(processId, agentActorService.StartProcessAsync, "服务器启动命令已发送");
        }

        public Task<bool> StopServerAsync(int processId)
        {
            return SendProcessCommandAsync(processId, agentActorService.StopProcessAsync, "服务器停止命令已发送");
        }

        public async Task<bool> RestartServerAsync(int processId)
        {
            if (!await StopServerAsync(processId))
            {
                logger.LogWarning("Restart aborted because process {ProcessId} could not be stopped", processId);
                return false;
            }

            await Task.Delay(1000);
            return await StartServerAsync(processId);
        }

        public async Task<int> StartAllServersAsync()
        {
            bool[] results = await Task.WhenAll(GetAllServers().Where(s => s.Status != ServerStatus.Running).Select(s => StartServerAsync(s.ProcessId)));
            return results.Count(r => r);
        }

        public async Task<int> StopAllServersAsync()
        {
            bool[] results = await Task.WhenAll(GetAllServers().Where(s => s.Status == ServerStatus.Running).Select(s => StopServerAsync(s.ProcessId)));
            return results.Count(r => r);
        }

        public void SetMaintenanceMode(bool enabled)
        {
            MaintenanceMode = enabled;
            configService.MaintenanceEnabled = enabled;
            OnProcessStatusChanged();
        }

        private async Task<bool> SendProcessCommandAsync(int processId, Func<int, int, Task<bool>> command, string successLog)
        {
            var agent = Tables.Instance.DTStartSceneConfig.GetAgentForProcess(processId);
            if (agent == null)
            {
                logger.LogError("No Agent found for process {ProcessId}", processId);
                return false;
            }

            bool success = await command(agent.Process, processId);
            if (success)
            {
                logService.AddLog("INFO", $"Process-{processId}", successLog);
                OnProcessStatusChanged();
            }

            return success;
        }
    }
}
