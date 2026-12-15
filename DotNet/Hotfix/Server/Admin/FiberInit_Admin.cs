using Cysharp.Threading.Tasks;

namespace ET.Server
{
    [Invoke((long)SceneType.Admin)]
    public class FiberInit_Admin : AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddComponent<MailBoxComponent, MailBoxType>(MailBoxType.UnOrderedMessage);
            root.AddComponent<TimerComponent>();
            root.AddComponent<ProcessInnerSender>();
            root.AddComponent<MessageSender>();

            Fiber fiber = fiberInit.Fiber;
            World.Instance.AddSingleton<ActorRpcBridge, Func<int, int, IRequest, UniTask<IResponse>>>((processId, fiberId, request) =>
            {
                AutoResetUniTaskCompletionSource<IResponse> tcs = AutoResetUniTaskCompletionSource<IResponse>.Create();
                fiber.ThreadSynchronizationContext.Post(async () =>
                {
                    try
                    {
                        IResponse response = await root.GetComponent<MessageSender>().Call(new ActorId(processId, fiberId), request);
                        tcs.TrySetResult(response);
                    }
                    catch (Exception e)
                    {
                        tcs.TrySetException(e);
                    }
                });
                return tcs.Task;
            });

            World.Instance.AddSingleton<AdminComponent>();
            await AdminComponent.Instance.StartAsync();
        }
    }
}
