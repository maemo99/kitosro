using System;
using System.Collections.Generic;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// The task manager base.
    /// </summary>
    /// <typeparam name="TManageableTask">The type of manageable task.</typeparam>
    public abstract class TaskManager<TManageableTask> : ITaskManager<TManageableTask> 
        where TManageableTask : IManageableTask
    {
        #region Private & static

        private ICollection<TManageableTask> _tasks;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="TaskManager{TManageableTask}"/>.
        /// </summary>
        public TaskManager()
        {
            _tasks = new List<TManageableTask>();
        }

        #endregion

        #region TaskManager

        protected ICollection<TManageableTask> GetTasks() => _tasks;

        #endregion

        #region ITaskManager

        /// <summary>
        /// Registers a task.
        /// </summary>
        /// <param name="task">The task.</param>
        public void Register(TManageableTask task) => _tasks.Add(task);

        /// <summary>
        /// Unregisters a task.
        /// </summary>
        /// <param name="task">The task.</param>
        public void Unregister(TManageableTask task) => _tasks.Remove(task);

        /// <summary>
        /// Starts execution of given task.
        /// </summary>
        /// <param name="task">The task.</param>
        /// <param name="waitForStart">Determines whether we block until the underlying task is actally started.</param>
        public void Run(TManageableTask task, bool waitForStart)
        {
            if (!_tasks.Contains(task))
                throw new ArgumentException("Trying to run unregistered task.");

            task.Run(waitForStart);
        }

        /// <summary>
        /// Terminates the given task.
        /// </summary>
        /// <param name="task">The task.</param>
        /// <param name="reason">The task termination reason.</param>
        /// <param name="ex">The exception if any.</param>
        public void Terminate(TManageableTask task, ManageableTaskTerminationReason reason, Exception ex = null)
        {
            if (!_tasks.Contains(task))
                throw new ArgumentException("Trying to terminate unregistered task.");

            task.Terminate(reason, ex);
        }

        /// <summary>
        /// Terminates all tasks.
        /// </summary>
        public void TerminateAll()
        {
            foreach (var task in _tasks)
                task.Terminate(ManageableTaskTerminationReason.ByUser);
        }

        #endregion
    }
}
