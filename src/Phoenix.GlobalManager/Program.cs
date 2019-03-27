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
                Console.WriteLine("accepted {0}", ++count);
                Thread.Sleep(10);

                
                var conn = new NetworkConnection(client);

     
                conn.StartReceivingData();
                conn.StartDecodingPackets();

                //Thread.Sleep(1000);
                


                var packets = await conn.PacketReader.GetPacketsAsync();

                Console.WriteLine("packet count {0}", packets.Count);

                
                foreach(var packet in packets)
                {
                    conn.PacketWriter.EnqueuePacket(packet);
                }

                await conn.FlushOutgoingBuffers();


               // Thread.Sleep(1000);
               // conn.Disconnect();
               // conn.ConsumeDataAsync().ConfigureAwait(false);
            }
        }
        static void Main(string[] args)
        {
            listener = new TcpListener(5000);
            listener.Start();

            Task.Factory.StartNew(worker);
            

            for(int i = 0; i < 100; i++)
            {
                //Console.WriteLine("i = {0}", i);

                //create tcp client
                new Thread(() =>
                {
                    var tcpClient1 = new TcpClient();
                    tcpClient1.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000));

                    tcpClient1.GetStream().Write(new byte[]
                    {
                        0x06, 0x00, //size 
                        0x02, 0xA1, //opcode
                        0x00, 0x00,
                        0xEE, 0xFF,
                    });

                    tcpClient1.GetStream().Flush();

                    // tcpClient.GetStream().WriteByte(0x33);
                    tcpClient1.GetStream().Flush();


                    for (int j = 0; j < 8; i++)
                    {
                        Console.Write("{0:X} - ", tcpClient1.GetStream().ReadByte());
                    }

                    tcpClient1.Close();

                }).Start();
            }

            Console.ReadLine();
            return;

            var tcpClient = new TcpClient();
            tcpClient.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000));

            /*
            tcpClient.GetStream().Write(new byte[] 
            {
                0x02, 0x00, 5, 6 }
            );
            */

            tcpClient.GetStream().Write(new byte[]
            {
                0x06, 0x00, //size 
                0x02, 0xA1, //opcode
                0x00, 0x00,
                0xEE, 0xFF,
            });

            tcpClient.GetStream().Flush();

           // tcpClient.GetStream().WriteByte(0x33);
            tcpClient.GetStream().Flush();


            for (int i = 0; i < 8; i++)
            {
                Console.Write("{0:X} - ", tcpClient.GetStream().ReadByte());
            }


            for(int i = 0; i < 8; i++)
            {
                Console.Write("{0:X} - ", tcpClient.GetStream().ReadByte());
            }
            Console.WriteLine();

            /*
            
            OverlappedJobManager overlappedJobMgr = new OverlappedJobManager();
            
            ScheduledJobManager scheduledJobMgr = new ScheduledJobManager();
            scheduledJobMgr.Configure(overlappedJobMgr, new TimeSpan(0, 0, 5));

            var scheduledJob = scheduledJobMgr.CreateJob(DateTime.Now.AddSeconds(15), new TimeSpan(0, 0, 15), true);
            scheduledJob.OnStateChanged += ScheduledJob_OnStateChanged;
            scheduledJob.OnTerminated += ScheduledJob_OnTerminated;
           // scheduledJobMgr.Run(scheduledJob, false);
           */
            Console.ReadLine();
        }

        private static void ScheduledJob_OnTerminated(IManageableTask sender, TaskTerminatedEventArgs e)
        {
            Console.WriteLine($"The scheduled job is terminated. Reason: {e.Reason}");
            if (e.Reason == TaskTerminationReason.HandlerThrewException)
                Console.WriteLine($"Exception: {e.Exception.ToString()}");
        }

        private static void ScheduledJob_OnStateChanged(ScheduledJob sender, ScheduledJobEventArgs e)
        {
            Console.WriteLine($"Scheduled job state changed -> {e.Kind}");
            throw new Exception();
        }

        private static void TestOverlappedJob1_OnTerminated(IManageableTask sender, TaskTerminatedEventArgs e)
        {
            Console.WriteLine($"The job is terminated. Reason: {e.Reason}");
            if (e.Reason == TaskTerminationReason.HandlerThrewException)
                Console.WriteLine($"Exception: {e.Exception.ToString()}");
        }

        private static void TestOverlappedJob1_OnTick(OverlappedJob sender, OverlappedJobTickEventArgs e)
        {
            Console.WriteLine($"The job is firing events... Delta = {e.DeltaTime.TotalMilliseconds}");
           // throw new InvalidOperationException("SYKA BLE WTF SOMETHING BAD HAPPENED OMG FUCK");
        }
    }
}
