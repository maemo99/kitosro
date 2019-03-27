using System;
using System.Buffers;
using System.IO.Pipelines;
using System.Threading.Tasks;
using Phoenix.Framework.Threading;
using System.Net.Sockets;
using System.Threading;

namespace Phoenix.Framework.Network
{
    public class NetworkConnection : INetworkConnection
    {
        #region Private & static
        private CancellationTokenSource _pipeReaderTaskCancellationTokenSource;
        private Task _pipeReaderTask;
        private Socket _socket;

        //Pipe & reader for the client -> server
        private Pipe _recvPipe;
        private PipelinedPacketReader _pipeReader;

        private Pipe _sendPipe;
        private PipelinedPacketWriter _pipeWriter;

        private bool _isDisposed;
    

        #endregion

        #region Constructors

        public NetworkConnection(Socket socket, PipelinedPacketReader pipeReader, PipelinedPacketWriter pipeWriter)
        {
            _socket = socket;
            _pipeReader = pipeReader;
            _pipeWriter = pipeWriter;
            _pipeReaderTaskCancellationTokenSource = new CancellationTokenSource();
            _recvPipe = new Pipe(new PipeOptions(MemoryPool<byte>.Shared));
            _sendPipe = new Pipe(new PipeOptions(MemoryPool<byte>.Shared));
        }

        #endregion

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
            _pipeReader.ReadPipeAsync(_recvPipe);

            //Start filling the recv pipe.
            while(true)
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
                catch(Exception ex)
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

        public async Task StartSendingData()
        {
            await _pipeWriter.FillOutgoingDataPipe(_sendPipe);
            Memory<byte> buffer = _sendPipe.Writer.GetMemory(512);
            int sentBytes = await _socket.SendAsync(buffer, SocketFlags.None);
            Console.WriteLine("Sending data complete. count {0}", sentBytes);
        }

        /// <summary>
        /// Disconnects the network connection socket.
        /// </summary>
        public void Disconnect()
        {
            _pipeReaderTaskCancellationTokenSource.Cancel();
        }

        #endregion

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
            }

            _isDisposed = true;
        }


        #endregion
    }
}
