using System;
using System.Net.Sockets;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for a network session factory.
    /// </summary>
    public interface INetworkSessionFactory<TNetworkSession>
        where TNetworkSession : INetworkSession
    {
        /// <summary>
        /// Creates a new instance of <see cref="INetworkSession"/>.
        /// </summary>
        /// <param name="service">The service.</param>
        /// <param name="id">The guid.</param>
        /// <param name="socket">The socket.</param>
        /// <returns>The session.</returns>
        TNetworkSession CreateSession(INetworkService service, Guid id, Socket socket);
    }
}
