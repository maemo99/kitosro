using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The network session manager interface.
    /// </summary>
    public interface INetworkSessionManager : IDisposable
    {
        /// <summary>
        /// Gets the value indicating how many sessions are currently running.
        /// </summary>
        int SessionCount { get; }
    }
}
