namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for network service.
    /// </summary>
    public interface INetworkService
    {
        /// <summary>
        /// Configures the network service. Not done through constructor
        /// because some interfaces/class like <see cref="IPacketProcessor"/> require
        /// INetworkService being passed as constructor argument.
        /// </summary>
        /// <param name="sessionManager">The session manager.</param>
        /// <param name="packetManager">The packet manager.</param>
        /// <param name="packetProcessor">The packet processor.</param>
        void Configure(
            INetworkSessionManager sessionManager,
            IPacketManager packetManager,
            IPacketProcessor packetProcessor);


        /// <summary>
        /// Gets the session manager instance.
        /// </summary> 
        INetworkSessionManager SessionManager { get; }

        /// <summary>
        /// Gets the packet manager instance.
        /// </summary>
        IPacketManager PacketManager { get; }

        /// <summary>
        /// Gets the packet processor instance.
        /// </summary>
        IPacketProcessor PacketProcessor { get; }

        /// <summary>
        /// Starts the network service.
        /// </summary>
        /// <returns>The service startup result.</returns>
        bool Run();
    }
}
