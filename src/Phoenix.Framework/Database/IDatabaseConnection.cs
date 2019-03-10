using System;

namespace Phoenix.Framework.Database
{
    /// <summary>
    /// The result of database connection establishment attempt.
    /// </summary>
    public enum DatabaseConnectionResult
    {
        /// <summary>
        /// The connection string is invalid.
        /// </summary>
        InvalidConnectionString,

        /// <summary>
        /// Could not authenticate. Invalid credentials or the connection is not trusted (MSSQL).
        /// </summary>
        AuthenticationFailure,

        /// <summary>
        /// Failed due to connection timeout.
        /// </summary>
        ConnectionTimeout,

        /// <summary>
        /// Connection successfully established.
        /// </summary>
        Success,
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
        /// Gets the flag indicating the database connection is established.
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Gets the count of queries which are currently being executed.
        /// </summary>
        int ExecutingQueryCount { get; }

        /// <summary>
        /// Gets the database connection string.
        /// </summary>
        string ConnectionString { get; }

        /// <summary>
        /// Fired once the database connection is established.
        /// </summary>
        event DatabaseConnectionStateChangedEventHandler Connected;

        /// <summary>
        /// Fired once the database connection got dropped (for ex due to network conn drop).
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