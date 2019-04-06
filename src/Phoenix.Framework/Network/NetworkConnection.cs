using System;
using System.Buffers;
using System.IO.Pipelines;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    public class NetworkConnection : INetworkConnection
    {
        #region Private & static

        private CancellationTokenSource _cancellationTokenSource;
        private Socket _socket;

        //Pipe & reader for the client -> server
        private Pipe _recvPipe;

        private Pipe _sendPipe;
        private bool _isDisposed;

        #endregion Private & static

        public PipelinedPacketReader PacketReader { get; private set; }
        public PipelinedPacketWriter PacketWriter { get; private set; }

        #region Constructors

        public NetworkConnection(Socket socket)
        {
            _socket = socket;
            _recvPipe = new Pipe(new PipeOptions(MemoryPool<byte>.Shared));
            _sendPipe = new Pipe(new PipeOptions(MemoryPool<byte>.Shared));
            _cancellationTokenSource = new CancellationTokenSource();

            this.PacketReader = new PipelinedPacketReader(_recvPipe, _cancellationTokenSource);
            this.PacketWriter = new PipelinedPacketWriter(_sendPipe, _cancellationTokenSource);
        }

        public void StartDecodingPackets() => this.PacketReader.StartDecodingPacketsAsync();

        #endregion Constructors

        #region INetworkConnection

        /// <summary>
        /// Gets the flag indicating if the connection is established.
        /// </summary>
        public bool IsConnected { get; private set; }

        /// <summary>
        /// Fired once the connection is created.
        /// </summary>
        public event ConnectionStateChangedEventHandler Connected = (s, e) => { };

        /// <summary>
        /// Fired once the connection is dropped.
        /// </summary>
        public event ConnectionStateChangedEventHandler Disconnected = (s, e) => { };

        /// <summary>
        /// Fired once data chunk is received from the connection.
        /// </summary>
        public event DataReceivedEventHandler DataReceived = (s, e) => { };

        /// <summary>
        /// Starts receiving data from the client.
        /// </summary>
        /// <returns></returns>
        public async Task StartReceivingData()
        {
            //Start filling the recv pipe.
            while (true)
            {
                Memory<byte> buffer = _recvPipe.Writer.GetMemory(512);

                try
                {
                    int bytesRead = await _socket.ReceiveAsync(buffer, SocketFlags.None);
                    if (bytesRead == 0)
                        break;

                    //Dispatch to serializer...
                    _recvPipe.Writer.Advance(bytesRead);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    break;
                }

                FlushResult result =
                    await _recvPipe.Writer.FlushAsync().ConfigureAwait(false);

                if (result.IsCompleted)
                    break;
            }

            _recvPipe.Writer.Complete();
        }

        public async Task FlushOutgoingBuffers()
        {
            await this.PacketWriter.FillOutgoingDataPipeAsync().
                ConfigureAwait(false);

            ReadResult result = await _sendPipe.Reader.ReadAsync(_cancellationTokenSource.Token).
                ConfigureAwait(false);

            var sequencePosition = result.Buffer.Start;
            while (result.Buffer.TryGet(ref sequencePosition, out ReadOnlyMemory<byte> memory, true))
                await _socket.SendAsync(memory, SocketFlags.None).ConfigureAwait(false);

            //await _socket.SendAsync(readResult.Buffer.ToArray(), SocketFlags.None).
            //    ConfigureAwait(false);

            //test

            _sendPipe.Reader.AdvanceTo(result.Buffer.End);
        }

        /// <summary>
        /// Disconnects the network connection socket.
        /// </summary>
        public void Disconnect()
        {
            _cancellationTokenSource.Cancel();
            try
            {
                _socket.Close();
            }
            catch { }
        }

        #endregion INetworkConnection

        #region IDisposable

        /// <summary>
        /// The <see cref="IDisposable.Dispose"/> implementation.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// The <see cref="IDisposable.Dispose"/> implementation.
        /// </summary>
        /// <param name="disposing">The disposal flag.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed)
                return;

            if (disposing)
            {
                _socket?.Dispose();
                _socket = null;
            }

            _isDisposed = true;
        }

        #endregion IDisposable
    }
}