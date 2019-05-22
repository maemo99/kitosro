using System;
using System.Net;
using System.Net.Sockets;
using NLog;
using Phoenix.Framework.Network;

namespace Phoenix.ServerSample1.Network
{
    /// <summary>
    /// Sample network service implementation.
    /// </summary>
    class SampleNetService : NetService
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Since this is a server service it has a socket listener.
        /// </summary>
        public AsyncSocketListener SocketListener { get; private set; }

        private class DefaultMsgHandler : SampleNetMsgHandlerProxy
        {
            public override bool Execute(SampleNetService service, SampleSession session, INetMsg msg)
            {
                return true;
            }
        }

        public bool Create(IPEndPoint endPoint)
        {
            //Create the session manager.
            INetSessionManager sessionManager = new SampleSessionManager();

            //Create the msg manager.
            INetMsgManager msgManager = new NetMsgManager();
            msgManager.DefaultHandler = new DefaultMsgHandler();

            //Create the msg processor.
            INetMsgProcessor msgProcessor = new NetMsgProcessor(
                this,
                handlerExecutionTimeout: 10000,
                workItemCountPerTask: 5,
                autoFlushOutgoing: false);


            this.Configure(sessionManager, msgManager, msgProcessor);

            //Create the socket listener.
            this.SocketListener = new AsyncSocketListener(endPoint);
            this.SocketListener.SocketAccepted += this.OnSocketListenerSocketAccepted;

            return true;
        }

        /// <summary>
        /// Fired once a client socket got accepted by the <see cref="AsyncSocketListener"/>.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="client">The client socket.</param>
        private void OnSocketListenerSocketAccepted(ISocketListener sender, Socket client)
        {
            INetSession session = this.SessionManager.CreateSession(this, client);
            this.SessionManager.StartSession(session);

            Logger.Debug("Session created & started. id {0}", session.UniqueId);
        }

        public new bool Run()
        {
            base.Run();

            this.SocketListener.DispatchAcceptedSockets = true;
            SocketListenerStartupResult listenerStartupResult = this.SocketListener.Run();

            if (listenerStartupResult != SocketListenerStartupResult.Success)
            {
                Logger.Fatal("Could not start the socket listener (Returned {0})",
                    listenerStartupResult);
                return false;
            }

            Logger.Info("Socket listener started.");

            return true;
        }
    }
}
