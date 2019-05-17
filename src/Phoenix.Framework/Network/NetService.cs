using NLog;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Network service class.
    /// </summary>
    public class NetService : INetService
    {
        #region Private & static

        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        #endregion


        /// <inheritdoc />
        public void Configure(
            INetSessionManager sessionManager,
            INetMsgManager msgManager,
            INetMsgProcessor msgProcessor)
        {
            this.SessionManager = sessionManager;
            this.MsgManager = msgManager;
            this.MsgProcessor = msgProcessor;
        }


        #region INetService

        /// <inheritdoc />
        public INetSessionManager SessionManager { get; private set; }

        /// <inheritdoc />
        public INetMsgManager MsgManager { get; private set; }

        /// <inheritdoc />
        public INetMsgProcessor MsgProcessor { get; private set; }

        /// <summary>
        /// Starts the network service.
        /// </summary>
        /// <returns>The service startup result.</returns>
        public virtual bool Run()
        {
            this.MsgProcessor.CreateProcessingTasks(4);
            return true;
        }

        #endregion
    }
}
