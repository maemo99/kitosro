using System;
using System.Buffers;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The data received event handler delegate.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="data">The data.</param>
    public delegate void DataReceivedEventHandler(INetworkConnection sender, ReadOnlySequence<byte> data);

    /// <summary>
    /// The network connection state changed event handler delegate.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args instance.</param>
    public delegate void ConnectionStateChangedEventHandler(INetworkConnection sender, EventArgs e);

    /// <summary>
    /// The network connection interface.
    /// </summary>
    public interface INetworkConnection : IDisposable
    {
        /// <summary>
        /// Gets the flag indicating if the connection is established.
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Fired once the connection is created.
        /// </summary>
        event ConnectionStateChangedEventHandler Connected;

        /// <summary>
        /// Fired once the connection is dropped.
        /// </summary>
        event ConnectionStateChangedEventHandler Disconnected;

        /// <summary>
        /// Fired once data chunk is received from the connection.
        /// </summary>
        event DataReceivedEventHandler DataReceived;

        /// <summary>
        /// Starts receiving data from the client.
        /// </summary>
        Task StartReceivingData();

        /// <summary>
        /// Disconnects the network connection socket.
        /// </summary>
        void Disconnect();
    }
}
