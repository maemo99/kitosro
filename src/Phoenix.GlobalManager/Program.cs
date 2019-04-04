using System;
using Phoenix.Framework.Threading;
using System.Threading;
using Phoenix.Framework.Network;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Phoenix.GlobalManager
{
    class Program
    {
        static TcpListener listener;

        static async void worker()
        {
            int count = 0;
            while(true)
            {
                var client = listener.AcceptSocket();
               // Console.WriteLine("accepted {0}", ++count);
                Thread.Sleep(10);

                
                var conn = new NetworkConnection(client);

     
                _ = conn.StartReceivingData();
                conn.StartDecodingPackets();


                var packets = await conn.PacketReader.GetPacketsAsync();

                Console.WriteLine("packet count {0}", packets.Count);


                foreach (var packet in packets)
                {
                    conn.PacketWriter.EnqueuePacket(packet);
                }


                await conn.FlushOutgoingBuffers();

                Thread.Sleep(10);
                 conn.Dispose();
                // conn.Dispose();


            }
        }
        static void Main(string[] args)
        {
            listener = new TcpListener(5000);
            listener.Start();

            Task.Factory.StartNew(worker);

            int complete = 0;
            for(int i = 0; i < 150; i++)
            {
                //Console.WriteLine("i = {0}", i);
                byte[] data = new byte[]
                {
                        0x06, 0x00, //size 
                        0x02, 0xA1, //opcode
                        0x00, 0x00,
                        0xEE, 0xFF,
                };

                //create tcp client
                Task.Factory.StartNew(() =>
                {
                    while (true)
                    {
                        Thread.Sleep(100);
                        try
                        {
                            var tcpClient1 = new TcpClient();
                            tcpClient1.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000));

                            tcpClient1.GetStream().Write(data);


                            tcpClient1.GetStream().Flush();

                            for (int j = 0; j < 8; j++)
                            {
                                //tcpClient1.GetStream().ReadByte();
                                Console.Write("{0} -> {1:X} - ", i, tcpClient1.GetStream().ReadByte());

                            }

                            //Console.WriteLine();


                            complete++;
                            Console.Title = complete.ToString();
                            tcpClient1.Close();
                            tcpClient1.Dispose();

                        }
                        catch { Console.WriteLine("err..."); }
                    }

                });
            }

            Console.ReadLine();
            return;
        }
    }
}
