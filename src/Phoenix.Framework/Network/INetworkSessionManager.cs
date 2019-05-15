using System.Threading.Tasks;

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
