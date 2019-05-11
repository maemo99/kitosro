using System.Collections.Generic;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Base for network session managers.
    /// </summary>
    public abstract class NetworkSessionManager : INetworkSessionManager
    {
        #region Private & static

        private readonly ICollection<INetworkSession> _sessions;
        private readonly object _sessionStorageLock;

        #endregion

        /// <summary>
        /// Gets the object for session storage locking.
        /// </summary>
        protected object SessionStorageLock => _sessionStorageLock;
        
        /// <summary>
        /// Gets the session storage.
        /// </summary>
        // ReSharper disable once InconsistentlySynchronizedField
        protected ICollection<INetworkSession> Sessions => _sessions;

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetworkSessionManager"/>.
        /// </summary>
        protected NetworkSessionManager()
        {
            _sessions = new List<INetworkSession>();
            _sessionStorageLock = new object();
        }

        #endregion

        #region INetworkSessionManager

        /// <inheritdoc />
        // ReSharper disable once InconsistentlySynchronizedField
        public int SessionCount => _sessions.Count;

        /// <inheritdoc />
        public async Task<bool> StartSession(INetworkSession session)
        {
            bool started = await session.Start().
                ConfigureAwait(continueOnCapturedContext: false);

            if (started)
            {
                lock (_sessionStorageLock)
                    _sessions.Add(session);
            }

            return started;
        }

        /// <inheritdoc />
        public void TerminateSession(INetworkSession session)
        {
            session.Terminate(NetworkSessionTerminateCaller.SessionManager);

            lock (_sessionStorageLock)
                _sessions.Remove(session);
        }

        /// <inheritdoc />
        public void TerminateAll()
        {
            lock (_sessionStorageLock)
            {
                foreach (var session in _sessions)
                    session.Terminate(NetworkSessionTerminateCaller.SessionManager);
            }

            lock (_sessionStorageLock)
                _sessions.Clear();
        }

        #endregion
    }
}
