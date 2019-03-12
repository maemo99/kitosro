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
        void RegisterTask(TManageableTask task);

        /// <summary>
        /// Unregisters a task.
        /// </summary>
        /// <param name="task">The task.</param>
        void UnregisterTask(TManageableTask task);

        /// <summary>
        /// Starts execution of given task.
        /// </summary>
        /// <param name="task">The task.</param>
        void RunTask(TManageableTask task);

        /// <summary>
        /// Terminates the given task.
        /// </summary>
        /// <param name="task">The task.</param>
        void TerminateTask(IManageableTask task);

        /// <summary>
        /// Terminates all tasks.
        /// </summary>
        void TerminateAllTasks();
    }
}
