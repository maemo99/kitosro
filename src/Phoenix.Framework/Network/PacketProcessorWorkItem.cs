using Phoenix.Framework.Threading;
using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Work item for packet processor.
    /// </summary>
    public class PacketProcessorWorkItem : WorkItem
    {
        /// <summary>
        /// Initializes a new instance of <see cref="PacketProcessorWorkItem"/>.
        /// </summary>
        /// <param name="executionTimeout">The execution timeout, after which TimedOut is fired.</param>
        /// <param name="workMethod">The worker method.</param>
        public PacketProcessorWorkItem(TimeSpan executionTimeout, Action workMethod) :
            base(executionTimeout, workMethod)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="PacketProcessorWorkItem"/>.
        /// </summary>
        /// <param name="workMethod">The worker method.</param>
        public PacketProcessorWorkItem(Action workMethod) :
            base(workMethod)
        {
        }
    }
}
