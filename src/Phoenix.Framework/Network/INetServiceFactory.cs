namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for network service factory.
    /// </summary>
    public interface INetServiceFactory<out TNetService>
        where TNetService : INetService
    {
        /// <summary>
        /// Creates an network service.
        /// </summary>
        /// <returns>The network service.</returns>
        TNetService CreateService();
    }
}
