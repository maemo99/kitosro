using Phoenix.Framework.Threading;
using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Net msg handler work item.
    /// </summary>
    public class NetMsgHandlerWorkItem : WorkItem
    {
        #region WorkItem constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgHandlerWorkItem"/>.
        /// </summary>
        /// <param name="executionTimeout">The execution timeout, after which TimedOut is fired.</param>
        /// <param name="workMethod">The worker method.</param>
        public NetMsgHandlerWorkItem(TimeSpan executionTimeout, Action workMethod) :
            base(executionTimeout, workMethod)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgHandlerWorkItem"/>.
        /// </summary>
        /// <param name="workMethod">The worker method.</param>
        public NetMsgHandlerWorkItem(Action workMethod) :
            base(workMethod)
        {
        }

        #endregion
    }
}
