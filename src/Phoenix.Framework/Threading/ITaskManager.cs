using System;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// The task manager interface.
    /// </summary>
    public interface ITaskManager<TManageableTask> where 
        TManageableTask: IManageableTask
    {
        /// <summary>
        /// Registers a task.
        /// </summary>
        /// <param name="task">The task.</param>
        void Register(TManageableTask task);

        /// <summary>
        /// Unregisters a task.
        /// </summary>
        /// <param name="task">The task.</param>
        void Unregister(TManageableTask task);

        /// <summary>
        /// Starts execution of given task.
        /// </summary>
        /// <param name="task">The task.</param>
        /// <param name="waitForStart">Determines whether we block until the underlying task is actally started.</param>
        void Run(TManageableTask task, bool waitForStart);

        /// <summary>
        /// Terminates the given task.
        /// </summary>
        /// <param name="task">The task.</param>
        /// <param name="reason">The task termination reason.</param>
        /// <param name="ex">The exception if any.</param>
        void Terminate(TManageableTask task, ManageableTaskTerminationReason reason, Exception ex = null);

        /// <summary>
        /// Terminates all tasks.
        /// </summary>
        void TerminateAll();
    }
}
