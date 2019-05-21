using NLog;
using Phoenix.Framework.Network;
using Phoenix.ServerSample1.Network;

namespace Phoenix.ServerSample1.MsgHandlers
{
    /// <summary>
    /// Some framework msg handling tests/samples.
    /// </summary>
    class FrameworkMsgHandler : SampleNetMsgHandlerProxy
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public override bool Execute(SampleNetService service, SampleSession session, INetMsg msg)
        {
            //We already know that we are handling framework msg so only direction and 
            //operation id matters here.
            if (msg.MsgID.Direction == NetMsgDirection.NoDir)
            {
                //Module identify.
                if (msg.MsgID.Operation == 0x01)
                {
                    var reply = new NetMsg(NetMsgDirection.NoDir, NetMsgAppID.Framework, 0x01);
                    reply.WriteStringASCII("GatewayServer");
                    reply.Write<byte>(0x00);
                    session.SendMsg(reply, true);

                    Logger.Debug("[FrameworkMsgHandler] Module identity sent.");
                }
            }
            return true;
        }
    }
}
