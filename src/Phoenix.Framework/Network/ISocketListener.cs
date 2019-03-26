using System;
using System.Net.Sockets;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The socket listener startup result.
    /// </summary>
    public enum SocketListenerStartupResult
    {
        /// <summary>
        /// Failed to bind the server socket.
        /// </summary>
        BindGeneralFailure,


        /// <summary>
        /// Failed to start because access denied (not running as admin?).
        /// </summary>
        InsufficentPrivileges,

        /// <summary>
        /// Failed to start listening the client socket.
        /// </summary>
        ListenGeneralFailure,

        /// <summary>
        /// Listener socket started successfully.
        /// </summary>
        Success
    }

    /// <summary>
    /// The socket accepted event handler delegate.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="client">The client socket.</param>
    public delegate void SocketAcceptedEventHandler(ISocketListener sender, Socket client);
    
    /// <summary>
    /// The socket listener interface.
    /// </summary>
    public interface ISocketListener : IDisposable
    {
        /// <summary>
        /// Gets the flag indicating if the socket listener is running.
        /// </summary>
        bool IsRunning { get; }

        /// <summary>
        /// Gets the flag indicating if <see cref="SocketAccepted"/> event will
        /// be fired once client socket is accepted.
        /// </summary>
        bool DispatchAcceptedSockets { get; }

        /// <summary>
        /// Fired once a client socket is accepted.
        /// </summary>
        event SocketAcceptedEventHandler SocketAccepted;

        /// <summary>
        /// Binds and starts listening for incoming client connections.
        /// </summary>
        /// <returns>The startup result.</returns>
        SocketListenerStartupResult Start();

        /// <summary>
        /// Shuts down the server listener socket and stops accepting any incoming connections.
        /// </summary>
        void Terminate();
    }
}
