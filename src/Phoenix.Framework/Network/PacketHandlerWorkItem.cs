using Phoenix.Framework.Threading;
using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Packet handler work item.
    /// </summary>
    public class PacketHandlerWorkItem : WorkItem
    {
        #region WorkItem constructors

        /// <summary>
        /// Initializes a new instance of <see cref="PacketHandlerWorkItem"/>.
        /// </summary>
        /// <param name="executionTimeout">The execution timeout, after which TimedOut is fired.</param>
        /// <param name="workMethod">The worker method.</param>
        public PacketHandlerWorkItem(TimeSpan executionTimeout, Action workMethod) :
            base(executionTimeout, workMethod)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="PacketHandlerWorkItem"/>.
        /// </summary>
        /// <param name="workMethod">The worker method.</param>
        public PacketHandlerWorkItem(Action workMethod) :
            base(workMethod)
        {
        }

        #endregion
    }
}
