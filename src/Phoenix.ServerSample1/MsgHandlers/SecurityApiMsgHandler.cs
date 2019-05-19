using NLog;
using Phoenix.Framework.Network;
using Phoenix.ServerSample1.Network;

namespace Phoenix.ServerSample1.MsgHandlers
{
    class SecurityApiMsgHandler : SampleNetMsgHandlerProxy
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public override bool Execute(SampleNetService service, SampleSession session, INetMsg msg)
        {
            Logger.Debug("Executing security api msg handler... Session id {0} 0x{1:X} Dir {2} AppID {3} Op {4}",
                session.UniqueId,
                msg.MsgID.Value,
                msg.MsgID.Direction, msg.MsgID.AppID, msg.MsgID.Operation);

            //All the work is done by the security api, only need to flush outgoing msgs.
            session.FlushOutgoingMsgs();

            return true;
        }
    }
}
