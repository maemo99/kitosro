using Phoenix.Framework.Threading;
using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Work item for packet processor.
    /// </summary>
    public class NetMsgProcessorWorkItem : WorkItem
    {
        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgProcessorWorkItem"/>.
        /// </summary>
        /// <param name="executionTimeout">The execution timeout, after which TimedOut is fired.</param>
        /// <param name="workMethod">The worker method.</param>
        public NetMsgProcessorWorkItem(TimeSpan executionTimeout, Action workMethod) :
            base(executionTimeout, workMethod)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgProcessorWorkItem"/>.
        /// </summary>
        /// <param name="workMethod">The worker method.</param>
        public NetMsgProcessorWorkItem(Action workMethod) :
            base(workMethod)
        {
        }
    }
}
