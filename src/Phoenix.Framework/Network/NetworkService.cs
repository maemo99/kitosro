using NLog;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Network service class.
    /// </summary>
    public class NetworkService : INetworkService
    {
        #region Private & static

        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        #endregion


        /// <inheritdoc />
        public void Configure(
            INetworkSessionManager sessionManager,
            IPacketManager packetManager,
            IPacketProcessor packetProcessor)
        {
            this.SessionManager = sessionManager;
            this.PacketManager = packetManager;
            this.PacketProcessor = packetProcessor;
        }


        #region INetworkService

        /// <inheritdoc />
        public INetworkSessionManager SessionManager { get; private set; }

        /// <inheritdoc />
        public IPacketManager PacketManager { get; private set; }

        /// <inheritdoc />
        public IPacketProcessor PacketProcessor { get; private set; }

        /// <summary>
        /// Starts the network service.
        /// </summary>
        /// <returns>The service startup result.</returns>
        public bool Run()
        {
            this.PacketProcessor.CreateProcessingTasks(4);
            /*
            SocketListenerStartupResult socketListenerStartupResult = 
                this.SocketListener.Start();

            if (socketListenerStartupResult != SocketListenerStartupResult.Success)
            {
                Logger.Fatal(
                    $"Could not start the socket listener (startup result code: {socketListenerStartupResult.ToString()}");
                return false;
            }

            Logger.Info("Socket listener startup succeeded.");
            this.SocketListener.DispatchAcceptedSockets = true;
            Logger.Info("Socket listener is now dispatching clients to session manager.");
            */
            //SessionManager
            //PacketManager
            //PacketProcessor
            // throw new InvalidOperationException("INetworkService.Run must be overriden by the actual service impl.");
            return true;
        }

        #endregion
    }
}
