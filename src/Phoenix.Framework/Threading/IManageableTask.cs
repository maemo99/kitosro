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

    public delegate void ManageableTaskEventHandler(object sender, EventArgs e);

    /// <summary>
    /// The interface for manageable task.
    /// </summary>
    public interface IManageableTask
    {
        /// <summary>
        /// Starts the task execution.
        /// </summary>
        void Run();

        /// <summary>
        /// Terminates the task execution.
        /// </summary>
        void Terminate();
    }
}
