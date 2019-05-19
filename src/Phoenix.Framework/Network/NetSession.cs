using Phoenix.Framework.Collections;
using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using NLog;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Base class for network sessions.
    /// </summary>
    public abstract class NetSession : INetSession
    {
        #region Private properties & static

        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetSession"/>.
        /// </summary>
        /// <param name="service">The service.</param>
        /// <param name="msgDecoder">The msg decoder.</param>
        /// <param name="msgEncoder">The msg encoder.</param>
        /// <param name="id">The session id.</param>
        /// <param name="socket">The socket.</param>
        protected NetSession(
            INetService service,
            INetMsgDecoder msgDecoder,
            INetMsgEncoder msgEncoder,
            int id,
            Socket socket)
        {
            this.Service = service;
            this.UniqueId = id;
            this.Connection = new NetConnection(socket);
            this.MsgDecoder = msgDecoder;
            this.MsgEncoder = msgEncoder;
        }

        #endregion

        #region INetSession

        /// <inheritdoc />
        public INetService Service { get; private set; }

        /// <inheritdoc />
        public INetMsgDecoder MsgDecoder { get; private set; }

        /// <inheritdoc />
        public INetMsgEncoder MsgEncoder { get; private set; }

        /// <inheritdoc />
        public int UniqueId { get; private set; }

        /// <inheritdoc />
        public INetConnection Connection { get; private set; }

        /// <inheritdoc />
        public abstract Task<bool> Run();

        /// <inheritdoc />
        public virtual void Terminate(NetSessionTerminateCaller caller)
        {
            switch (caller)
            {
                case NetSessionTerminateCaller.SessionManager:
                {
                    Logger.Debug("Called by session mgr.");
                    this.Connection.Terminate();

                    //NOTE: This is the only valid case where we need to do all the cleanup. 
                    //This is coz other cases of this switch simply make session manager
                    //to call the Terminate method with NetworkSessionTerminateCaller.SessionManager arg.
                }
                    break;

                case NetSessionTerminateCaller.NetworkConnection:
                {
                    Logger.Debug("Called by NetworkConnection, making call from SessionManager.");
                    this.Service.SessionManager.TerminateSession(this);
                }
                    break;

                case NetSessionTerminateCaller.NetworkSession:
                {
                    Logger.Debug("Called by session itself, making call from SessionManager.");
                    this.Service.SessionManager.TerminateSession(this);
                }
                    break;

                default:
                    throw new InvalidOperationException("Terminate called by unknown caller.");

            }
        }

        /// <summary>
        /// Queues / sends msg to the network (after encoding with <see cref="INetMsgEncoder"/>).
        /// </summary>
        /// <param name="msg">The msg.</param>
        /// <param name="flush">The flush flag.</param>
        public void SendMsg(NetMsg msg, bool flush = false)
        {
            this.MsgEncoder.Encode(msg);
            if(flush)
                this.FlushOutgoingMsgs();
        }

        /// <summary>
        /// Flushes all data pending at <see cref="INetMsgEncoder"/>.
        /// </summary>
        public void FlushOutgoingMsgs()
        {
            IBinaryStream buffer = this.MsgEncoder.GetOutgoingBuffer();
            Memory<byte> memory = buffer.ReadArray<byte>(buffer.Length);

            this.Connection.SendData(memory, true);

        }

        #endregion
    }
}
