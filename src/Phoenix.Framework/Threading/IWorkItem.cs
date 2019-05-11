using System;
using System.Threading.Tasks;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// Delegate for work item execution timeout.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    public delegate void WorkItemExecutionTimedOutEventHandler(IWorkItem sender, EventArgs e);

    /// <summary>
    /// Delegate for work completion event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    public delegate void WorkItemExecutionCompletedEventHandler(IWorkItem sender, EventArgs e);

    /// <summary>
    /// Interface for work items.
    /// </summary>
    public interface IWorkItem
    {
        /// <summary>
        /// Gets the time when work item execution started.
        /// </summary>
        DateTime ExecutionStartTime { get; }

        /// <summary>
        /// Gets the time when work item execution finished.
        /// </summary>
        DateTime ExecutionEndTime { get; }

        /// <summary>
        /// Gets the time after which the work execution is aborted and <see cref="TimedOut"/> event is fired.
        /// </summary>
        TimeSpan ExecutionTimeout { get; }

        /// <summary>
        /// Fired if the work execution is taking more than specified by <see cref="ExecutionTimeout"/>.
        /// </summary>
        event WorkItemExecutionTimedOutEventHandler TimedOut;

        /// <summary>
        /// Fired once the work execution is completed.
        /// </summary>
        event WorkItemExecutionCompletedEventHandler Completed;

        /// <summary>
        /// Starts the work execution.
        /// Non-blocking. Await *can* be done by the work manager... or not.
        /// </summary>
        /// <returns>The task.</returns>
        Task Run();

        /// <summary>
        /// Aborts the work execution.
        /// </summary>
        void Abort();
    }
}