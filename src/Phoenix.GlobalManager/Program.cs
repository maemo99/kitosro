using System;
using Phoenix.Framework.Threading;
using System.Threading;

namespace Phoenix.GlobalManager
{
    class Program
    {
        static void Main(string[] args)
        {
            OverlappedJobManager overlappedJobMgr = new OverlappedJobManager();
            
            ScheduledJobManager scheduledJobMgr = new ScheduledJobManager();
            scheduledJobMgr.Configure(overlappedJobMgr, new TimeSpan(0, 0, 5));

            var scheduledJob = scheduledJobMgr.CreateJob(DateTime.Now.AddSeconds(15), new TimeSpan(0, 0, 15), true);
            scheduledJob.OnStateChanged += ScheduledJob_OnStateChanged;
            scheduledJob.OnTerminated += ScheduledJob_OnTerminated;
           // scheduledJobMgr.Run(scheduledJob, false);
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
