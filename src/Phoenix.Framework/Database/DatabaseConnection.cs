using NLog;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace Phoenix.Framework.Database
{
    /// <summary>
    /// Database connection.
    /// </summary>
    public class DatabaseConnection : IDatabaseConnection
    {
        private readonly string _connectionString;
        private SqlConnection _connection;
        private CancellationTokenSource _cancellationTokenSource;

        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="DatabaseConnection"/>.
        /// <param name="connectionString">The connection string.</param>
        /// </summary>
        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString;
            _connection = null;
            _cancellationTokenSource = null;
        }

        #endregion

        #region IDatabaseConnection

        /// <inheritdoc />
        public bool Connected => _connection?.State.HasFlag(ConnectionState.Open) ?? false;

        /// <inheritdoc />
        public bool Reconnect { get; set; }

        /// <inheritdoc />
        public async Task<bool> Connect()
        {
            if (this.Connected)
                throw new InvalidOperationException("Database connection already established.");

            _cancellationTokenSource = new CancellationTokenSource();
            _connection = new SqlConnection(_connectionString);
            bool result = false;

            try
            {
                await _connection.OpenAsync(_cancellationTokenSource.Token)
                     .ConfigureAwait(continueOnCapturedContext: false);

                result = true;
            }
            catch (InvalidOperationException invalidOpEx)
            {
                Logger.Error(invalidOpEx, "Database connection failed.");
            }
            catch (SqlException sqlEx)
            {
                Logger.Error(sqlEx, "Database connection failed.");
            }

            return result;
        }

        /// <inheritdoc />
        public void Disconnect()
        {
            if (!this.Connected)
                return;

            _connection.Close();
        }

        #endregion
    }
}
