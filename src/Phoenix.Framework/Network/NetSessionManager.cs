using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;
using Phoenix.Framework.Threading;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Base for network session managers.
    /// </summary>
    public abstract class NetSessionManager : INetSessionManager
    {
        #region Private & static

        private readonly ICollection<INetSession> _sessions;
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
        protected ICollection<INetSession> Sessions => _sessions;

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetSessionManager"/>.
        /// </summary>
        protected NetSessionManager()
        {
            _sessions = new List<INetSession>();
            _sessionStorageLock = new object();

            this.IDGenerator = new ThreadSafeIDGenerator();
        }

        #endregion

        #region INetSessionManager

        /// <inheritdoc />
        // ReSharper disable once InconsistentlySynchronizedField
        public int SessionCount => _sessions.Count;

        /// <inheritdoc />
        public ThreadSafeIDGenerator IDGenerator { get; private set; }

        /// <inheritdoc />
        public abstract INetSession CreateSession(INetService service, Socket socket);

        /// <inheritdoc />
        public async Task<bool> StartSession(INetSession session)
        {
            bool started = await session.Run().
                ConfigureAwait(continueOnCapturedContext: false);

            if (started)
            {
                lock (_sessionStorageLock)
                    _sessions.Add(session);
            }

            return started;
        }

        /// <inheritdoc />
        public void TerminateSession(INetSession session)
        {
            session.Terminate(NetSessionTerminateCaller.SessionManager);

            lock (_sessionStorageLock)
                _sessions.Remove(session);
        }

        /// <inheritdoc />
        public void TerminateAll()
        {
            lock (_sessionStorageLock)
            {
                foreach (var session in _sessions)
                    session.Terminate(NetSessionTerminateCaller.SessionManager);
            }

            lock (_sessionStorageLock)
                _sessions.Clear();

            //Reset the session ID generator.
            this.IDGenerator.Reset();
        }

        #endregion
    }
}
