using System.Net.Sockets;
using System.Threading.Tasks;
using Phoenix.Framework.Threading;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for network session manager.
    /// </summary>
    public interface INetSessionManager
    {
        /// <summary>
        /// Gets the count of currently active sessions.
        /// </summary>
        int SessionCount { get; }

        /// <summary>
        /// Gets the session ID generator.
        /// </summary>
        ThreadSafeIDGenerator IDGenerator { get; }

        /// <summary>
        /// Creates a network session.
        /// </summary>
        /// <param name="service">The associated network service.</param>
        /// <param name="socket">The socket.</param>
        /// <returns></returns>
        INetSession CreateSession(INetService service, Socket socket);

        /// <summary>
        /// Starts the session.
        /// </summary>
        /// <param name="session">The session.</param>
        /// <returns></returns>
        Task<bool> StartSession(INetSession session);

        /// <summary>
        /// Terminates the session.
        /// </summary>
        /// <param name="session">The session.</param>
        void TerminateSession(INetSession session);

        /// <summary>
        /// Terminates all currently active sessions.
        /// </summary>
        void TerminateAll();
    }
}
