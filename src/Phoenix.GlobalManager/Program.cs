using System;
using Phoenix.Framework.Threading;
using System.Threading;

namespace Phoenix.GlobalManager
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
            Console.WriteLine("Hello World!");

            var overlappedJobManager = new OverlappedJobManager();

            OverlappedJob testOverlappedJob1 = overlappedJobManager.CreateJob(false, new TimeSpan(0, 0, 5));



            testOverlappedJob1.OnTick += TestOverlappedJob1_OnTick;
            testOverlappedJob1.OnTerminated += TestOverlappedJob1_OnTerminated;


            testOverlappedJob1.Run(true);

            //testOverlappedJob1.Run(true);


            */


            OverlappedJobManager overlappedJobMgr = new OverlappedJobManager();
            
            ScheduledJobManager scheduledJobMgr = new ScheduledJobManager(
                overlappedJobMgr, new TimeSpan(0, 0, 5));
            scheduledJobMgr.Configure();

            var scheduledJob = scheduledJobMgr.CreateJob(DateTime.Now.AddSeconds(15), new TimeSpan(0, 0, 15));
            scheduledJob.OnStateChanged += ScheduledJob_OnStateChanged;
           // scheduledJobMgr.Run(scheduledJob, false);
            Console.ReadLine();
        }

        private static void ScheduledJob_OnStateChanged(ScheduledJob sender, ScheduledJobEventArgs e)
        {
            Console.WriteLine($"Scheduled job state changed -> {e.Kind}");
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
           // throw new InvalidOperationException("SYKA BLE WTF SOMETHING BAD HAPPENED OMG FUCK");
        }
    }
}
