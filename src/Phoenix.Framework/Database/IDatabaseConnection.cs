using System;

namespace Phoenix.Framework.Database
{
    /// <summary>
    /// The result of database connection establishment attempt.
    /// </summary>
    public enum DatabaseConnectionResult
    {
        InvalidConnectionString,
        AuthenticationFailure,
        ConnectionTimeout,
        Success
    }

    /// <summary>
    /// The database connection state changed event handler delegate.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    public delegate void DatabaseConnectionStateChangedEventHandler(object sender, EventArgs e);

    /// <summary>
    /// The database connection interface.
    /// </summary>
    public interface IDatabaseConnection : IDisposable
    {
        /// <summary>
        /// Gets the flag indicating the connection is established.
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Gets the count of queries which are currently being executed.
        /// </summary>
        int ExecutingQueryCount { get; }

        /// <summary>
        /// Fired once the database connection is established.
        /// </summary>
        event DatabaseConnectionStateChangedEventHandler Connected;

        /// <summary>
        /// Fired once the database connection got dropped.
        /// </summary>
        event DatabaseConnectionStateChangedEventHandler Disconnected;

        /// <summary>
        /// Establishes connection to the database server.
        /// </summary>
        /// <returns>The connection establishment result.</returns>
        DatabaseConnectionResult Connect();

        /// <summary>
        /// Drops the database server connection.
        /// </summary>
        void Disconnect();


    }
}
