using System;
using System.Net;
using System.Text;
using NLog;
using Phoenix.Framework.Network;

namespace Phoenix.ServerSample1
{
    class Program
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            ushort[] opcodes = new ushort[]
            {
                0x7001
            };
            foreach (var op in opcodes)
            {
                var msgid = new NetMsgID(op);
                Logger.Info("MsgID 0x{0:X} -> Dir {1} App {2} Op {3}",
                    msgid.Value, msgid.Direction, msgid.AppID, msgid.Operation);
            }

            bool serviceInitialized = Global.InitializeService(new IPEndPoint(IPAddress.Any, 15779));
            Logger.Info("Service init result: {0}", serviceInitialized);

            Global.Service.Run();

            Console.ReadLine();
        }
    }
}
