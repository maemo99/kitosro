using System;
using Phoenix.Framework.Threading;
using System.Threading;

namespace Phoenix.GlobalManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            var taskFactory = new ManageableTaskFactory();
            OverlappedJob testOverlappedJob1 = taskFactory.CreateOverlappedJob();

            testOverlappedJob1.Configure(new TimeSpan(0, 0, 5), true);

            testOverlappedJob1.OnTick += TestOverlappedJob1_OnTick;
            testOverlappedJob1.OnTerminated += TestOverlappedJob1_OnTerminated;


            testOverlappedJob1.Run(true);

            Thread.Sleep(6000);

            testOverlappedJob1.Terminate(ManageableTaskTerminationReason.ByUser);


            testOverlappedJob1.Run(true);


            Console.ReadLine();
        }

        private static void TestOverlappedJob1_OnTerminated(IManageableTask sender, ManageableTaskTerminationEventArgs e)
        {
            Console.WriteLine($"The job is terminated. Reason: {e.Reason}");
            if (e.Reason == ManageableTaskTerminationReason.HandlerThrewException)
                Console.WriteLine($"Exception: {e.Exception.ToString()}");
        }

        private static void TestOverlappedJob1_OnTick(OverlappedJob sender, OverlappedJobTickEventArgs e)
        {
            Console.WriteLine($"The job is firing events... Delta = {e.DeltaTime.TotalMilliseconds}");
        }
    }
}
