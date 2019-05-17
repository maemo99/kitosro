using System.Net;
using Phoenix.Framework.Network;
using Phoenix.ServerSample1.MsgHandlers;
using Phoenix.ServerSample1.Network;

namespace Phoenix.ServerSample1
{
    class SampleService
    {
        public SampleNetService NetService { get; private set; }

        public bool Create(IPEndPoint endPoint)
        {
            this.NetService = new SampleNetService();
            this.NetService.Create(endPoint);

            var apiMsgHandler = new SecurityApiMsgHandler();
            var frameworkMsgHandler = new FrameworkMsgHandler();

            this.NetService.MsgManager.RegisterHandler(new NetMsgID(0x5000), apiMsgHandler);
            this.NetService.MsgManager.RegisterHandler(new NetMsgID(0x9000), apiMsgHandler);

            this.NetService.MsgManager.RegisterHandler(
                new NetMsgID(
                    NetMsgDirection.NoDir, NetMsgAppID.Framework, 0x01),
                frameworkMsgHandler);
            
            return true;
        }

        public bool Run()
        {
            this.NetService.Run();
            this.NetService.SocketListener.DispatchAcceptedSockets = true;

            return true;
        }
    }
}
