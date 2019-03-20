using System;

namespace Phoenix.Framework.Threading
{

    /// <summary>
    /// The scheduled job manager.
    /// </summary>
    public class ScheduledJobManager : TaskManager<ScheduledJob>
    {
        #region Private & static

        private OverlappedJobManager _overlappedJobMgr;
        private OverlappedJob _firstStartEnforcer;

        #endregion

        
        /// <summary>
        /// Initializes a new instance of <see cref="ScheduledJobManager"/>.
        /// </summary>
        /// <param name="overlappedJobMgr">The overlapped job manager.</param>
        /// <param name="startupPollInterval">The scheduled startup (first run enforcement) interval.</param>
        public ScheduledJobManager(OverlappedJobManager overlappedJobMgr, TimeSpan startupPollInterval)
        {
            _overlappedJobMgr = overlappedJobMgr;

            //Create & register the startup enforcer job, but dont start it yet.
            _firstStartEnforcer = _overlappedJobMgr.CreateJob(false, startupPollInterval);
        }

        /// <summary>
        /// Configures the schedule manager & starts the schedule first startup enforcer.
        /// </summary>
        public void Configure()
        {
            _firstStartEnforcer.OnTick += this.OnScheduledJobFirstStartEnforceTick;
            _overlappedJobMgr.Run(_firstStartEnforcer, false);
        }

        private void OnScheduledJobFirstStartEnforceTick(OverlappedJob sender, OverlappedJobTickEventArgs e)
        {
            foreach(var scheduledJob in this.GetTasks())
            {
                if (!scheduledJob.IsRunning && DateTime.Now > scheduledJob.FirstStartTime)
                {
                    this.Run(scheduledJob, false);
                    Console.WriteLine("Scheduled job started...");
                }
            }
        }

        public ScheduledJob CreateJob(DateTime firstStartTime, TimeSpan duration)
        {
            var job = new ScheduledJob();
            job.Configure(_overlappedJobMgr, firstStartTime, duration);
            base.Register(job);
            return job;
        }
    }
}
