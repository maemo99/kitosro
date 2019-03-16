using System;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// The kind of manageable task.
    /// </summary>
    public enum ManageableTaskKind
    {
        /// <summary>
        /// The callback event handlers are fired as soon as possible.
        /// </summary>
        InstantExecution,

        /// <summary>
        /// The callback event handlers are fired as soon as the elapsed time since startup passed.
        /// </summary>
        DelayedExecution,

        /// <summary>
        /// The callback event handlers are called continously with given interval, unless task terminated or paused
        /// by user.
        /// </summary>
        Overlapped,
    }

    /// <summary>
    /// The reason for task termination.
    /// </summary>
    public enum ManageableTaskTerminationReason
    {
        /// <summary>
        /// The task was terminated by the user.
        /// </summary>
        ByUser,

        /// <summary>
        /// Tick event handler threw an exception.
        /// </summary>
        HandlerThrewException,
    }

    /// <summary>
    /// The handler delegate for task termination events.
    /// </summary>
    /// <param name="sender">The sender task instance.</param>
    /// <param name="e">The event args <see cref="ManageableTaskTerminationEventArgs"/>.</param>
    public delegate void ManageableTaskTerminationEventHandler(IManageableTask sender, ManageableTaskTerminationEventArgs e);

    /// <summary>
    /// The interface for manageable task.
    /// </summary>
    public interface IManageableTask : IDisposable
    {
        /// <summary>
        /// The event that gets fired when the task is terminated.
        /// </summary>
        event ManageableTaskTerminationEventHandler OnTerminated;

        /// <summary>
        /// Gets the flag indicating whether the task is currently running.
        /// </summary>
        bool IsRunning { get; }

        /// <summary>
        /// Starts the task execution.
        /// </summary>
        /// <param name="waitForStart">Indicates if the method will block until task is actually started.</param>
        void Run(bool waitForStart);

        /// <summary>
        /// Terminates the task execution.
        /// </summary>
        /// <param name="reason">The termination reason.</param>
        /// <param name="ex">Exception (if any).</param>
        void Terminate(ManageableTaskTerminationReason reason, Exception ex = null);
    }
}
