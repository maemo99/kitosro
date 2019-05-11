using System.Net;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for network service factory.
    /// </summary>
    public interface INetworkServiceFactory<out TNetworkService>
        where TNetworkService : INetworkService
    {
        /// <summary>
        /// Creates an network service.
        /// </summary>
        /// <returns>The network service.</returns>
        TNetworkService CreateService();
    }
}
