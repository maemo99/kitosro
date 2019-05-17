using Phoenix.Framework.Network;
using Phoenix.ServerSample1.Network;
using System;

namespace Phoenix.ServerSample1.MsgHandlers
{
    /// <summary>
    /// Some framework msg handling tests/samples.
    /// </summary>
    class FrameworkMsgHandler : SampleNetMsgHandlerProxy
    {
        public override bool Execute(SampleNetService service, SampleSession session, INetMsg msg)
        {
            Console.WriteLine("Executing framework msg handler... Session id {0} 0x{1:X} Dir {2} AppID {3} Op {4}",
                session.UniqueId,
                msg.MsgID.Value,
                msg.MsgID.Direction, msg.MsgID.AppID, msg.MsgID.Operation);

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
                    Console.WriteLine("FrameworkMsgHandler - module identity sent.");
                }
            }
            return true;
        }
    }
}
