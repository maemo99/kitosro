using System;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// The event args for manageable task termination callback.
    /// </summary>
    public sealed class ManageableTaskTerminationEventArgs : EventArgs
    {
        /// <summary>
        /// The reason for task termination.
        /// </summary>
        public ManageableTaskTerminationReason Reason { get; private set; }

        /// <summary>
        /// The <see cref="System.Exception"/> instance.
        /// </summary>
        public Exception Exception { get; private set; }

        /// <summary>
        /// Initializes a new instance of <see cref="ManageableTaskTerminationEventArgs"/>.
        /// </summary>
        /// <param name="reason">The reason for task termination.</param>
        public ManageableTaskTerminationEventArgs(ManageableTaskTerminationReason reason)
        {
            this.Reason = reason;
            this.Exception = null;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ManageableTaskTerminationEventArgs"/>.
        /// </summary>
        /// <param name="ex">The <see cref="System.Exception"/> instance.</param>
        public ManageableTaskTerminationEventArgs(Exception ex)
        {
            this.Reason = ManageableTaskTerminationReason.HandlerThrewException;
            this.Exception = ex;
        }

        /// <summary>
        /// Prevents initialization of a new instance of <see cref="ManageableTaskTerminationEventArgs"/> if 
        /// no valid constructor argument supplied.
        /// </summary>
        private ManageableTaskTerminationEventArgs()
        {

        }
    }
}
