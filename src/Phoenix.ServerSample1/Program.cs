using System;
using System.Net;
using System.Text;
using Phoenix.Framework.Network;

namespace Phoenix.ServerSample1
{
    class Program
    {
        static void Main(string[] args)
        {
            ushort[] opcodes = new ushort[]
            {
                0x7001
            };
            foreach (var op in opcodes)
            {
                var msgid = new NetMsgID(op);
                Console.WriteLine("MsgID 0x{0:X} -> Dir {1} App {2} Op {3}",
                    msgid.Value, msgid.Direction, msgid.AppID, msgid.Operation);
            }
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            bool serviceInitialized = Global.InitializeService(new IPEndPoint(IPAddress.Any, 15779));
            Console.WriteLine("Service init result: {0}", serviceInitialized);

            Global.Service.Run();

            Console.ReadLine();
        }
    }
}
