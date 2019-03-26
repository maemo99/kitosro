using System;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Threading;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The socket listener.
    /// </summary>
    public class AsyncSocketListener : ISocketListener
    {
        #region Private & static

        private Socket _listener;
        private IPEndPoint _endPoint;
        private CancellationTokenSource _cancellationToken;
        private bool _isDisposed;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="AsyncSocketListener"/>.
        /// </summary>
        public AsyncSocketListener()
        {
            _cancellationToken = new CancellationTokenSource();
            _isDisposed = false;
        }

        /// <summary>
        /// Destructs a <see cref="AsyncSocketListener"/> instance.
        /// </summary>
        ~AsyncSocketListener()
        {
            this.Dispose(true);
        }

        public void Configure(IPEndPoint ipEndPoint)
        {
            _endPoint = ipEndPoint;
        }

        private async Task AcceptClientConnectionsAsync()
        {
            while (!_cancellationToken.IsCancellationRequested)
            {
                Socket client = null;

                try
                {
                    client = await _listener.AcceptAsync().
                        ConfigureAwait(continueOnCapturedContext: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("[AcceptClientConnectionsAsync] Exception in await, ex: {0}", ex);
                }

                try
                {
                    Console.WriteLine("Client accepted");
                    if (this.DispatchAcceptedSockets)
                        this.SocketAccepted?.Invoke(this, client);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("[AcceptClientConnectionsAsync] Exception in SocketAccepted event call, ex: {0}", ex);
                }
            }
        }

        #endregion

        #region ISocketListener

        /// <summary>
        /// Gets the flag indicating if the socket listener is running.
        /// </summary>
        public bool IsRunning { get; private set; }

        /// <summary>
        /// Gets the flag indicating if <see cref="SocketAccepted"/> event will
        /// be fired once client socket is accepted.
        /// </summary>
        public bool DispatchAcceptedSockets { get; private set; }

        /// <summary>
        /// Fired once a client socket is accepted.
        /// </summary>
        public event SocketAcceptedEventHandler SocketAccepted = (s, e) => { };

        /// <summary>
        /// Binds and starts listening for incoming client connections.
        /// </summary>
        /// <returns>The startup result.</returns>
        public SocketListenerStartupResult Start()
        {
            SocketListenerStartupResult? startupResult = null;
            _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try { _listener.Bind(_endPoint); }
            catch (SecurityException)
            { return SocketListenerStartupResult.InsufficentPrivileges; }
            catch (Exception)
            { return SocketListenerStartupResult.BindGeneralFailure; }

            try { _listener.Listen(5); }
            catch (SocketException)
            { return SocketListenerStartupResult.ListenGeneralFailure; }

            _ = AcceptClientConnectionsAsync();
            return SocketListenerStartupResult.Success;
        }

        /// <summary>
        /// Shuts down the server listener socket and stops accepting any incoming connections.
        /// </summary>
        public void Terminate()
        {
            _cancellationToken.Cancel();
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
                _listener?.Dispose();
                _cancellationToken.Dispose();

                _listener = null;
                _cancellationToken = null;
            }

            _isDisposed = true;
        }

        #endregion
    }
}