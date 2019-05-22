using System.Threading;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Network session id generator using interlocked.
    /// </summary>
    public class NetSessionIDGenerator
    {
        private int _lastSessionId;

        /// <summary>
        /// Initializes a new instance of <see cref="NetSessionIDGenerator"/>.
        /// </summary>
        public NetSessionIDGenerator()
        {
            _lastSessionId = 0;
        }

        /// <summary>
        /// Gets the next session id.
        /// </summary>
        /// <returns>The session id.</returns>
        public int Generate()
        {
            Interlocked.CompareExchange(ref _lastSessionId, 0, int.MaxValue);
            int sessionId = Interlocked.Increment(ref _lastSessionId);
            return sessionId;
        }

        /// <summary>
        /// Resets the generator state.
        /// </summary>
        public void Reset() => Interlocked.Exchange(ref _lastSessionId, 0);
    }
}
