namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for packet handler.
    /// </summary>
    public interface IPacketHandler
    {
        /// <summary>
        /// Executes the handler.
        /// </summary>
        /// <param name="service">The network service.</param>
        /// <param name="session">The session.</param>
        /// <param name="packet">The packet.</param>
        /// <returns></returns>
        bool Execute(INetworkService service, INetworkSession session, IPacketStream packet);
    }
}
