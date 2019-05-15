using System;
using System.Net.Sockets;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for a network session factory.
    /// </summary>
    public interface INetSessionFactory<TNetSession>
        where TNetSession : INetSession
    {
        /// <summary>
        /// Creates a new instance of <see cref="INetSession"/>.
        /// </summary>
        /// <param name="service">The service.</param>
        /// <param name="id">The guid.</param>
        /// <param name="socket">The socket.</param>
        /// <returns>The session.</returns>
        TNetSession CreateSession(INetService service, Guid id, Socket socket);
    }
}
