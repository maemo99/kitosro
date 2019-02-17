using System;

namespace Phoenix.Framework.Database
{
    /// <summary>
    /// The database connection interface.
    /// </summary>
    public interface IDatabaseConnection : IDisposable
    {
        /// <summary>
        /// Gets the flag indicating the connection is established.
        /// </summary>
        bool IsConnected { get; }
    }
}
