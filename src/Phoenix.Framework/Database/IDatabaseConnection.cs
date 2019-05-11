using System;
using System.Threading.Tasks;

namespace Phoenix.Framework.Database
{
    /// <summary>
    /// Delegate for database connection loss event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    public delegate void DatabaseConnectionLostEventHandler(IDatabaseConnection sender, EventArgs e);

    /// <summary>
    /// Interface for SQL DB connection.
    /// </summary>
    public interface IDatabaseConnection
    {
        /// <summary>
        /// Gets the value indicating whether the database connection is established.
        /// </summary>
        bool Connected { get; }

        /// <summary>
        /// Gets the value indicating whether reconnection is enabled.
        /// </summary>
        bool Reconnect { get; set; }

        /// <summary>
        /// Attempts to establish a database connection.
        /// </summary>
        /// <returns>True if successful, otherwise false.</returns>
        Task<bool> Connect();

        /// <summary>
        /// Drops the database connection.
        /// </summary>
        void Disconnect();
    }
}
