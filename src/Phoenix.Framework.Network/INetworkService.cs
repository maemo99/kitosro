using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The network service interface.
    /// </summary>
    public interface INetworkService : IDisposable
    {
        /// <summary>
        /// Gets the socket listener instance.
        /// </summary>
        ISocketListener SocketListener { get; }

        /// <summary>
        /// Gets the session manager instance.
        /// </summary>
        INetworkSessionManager SessionManager { get; }
    }
}
