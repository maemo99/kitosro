using System;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// The manageable task factory.
    /// </summary>
    public class ManageableTaskFactory
    {
        /// <summary>
        /// Creates an instance of <see cref="OverlappedJob"/>.
        /// </summary>
        /// <returns></returns>
        public OverlappedJob CreateOverlappedJob()
        {
            var job = new OverlappedJob();
            return job;
        }

        /*

        /// <summary>
        /// Creates an instance of <see cref="ScheduledJob"/>.
        /// </summary>
        /// <returns></returns>
        public ScheduledJob CreateScheduledJob()
        {
            throw new NotImplementedException();
        }

        */
    }
}
