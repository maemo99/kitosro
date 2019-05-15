using Phoenix.Framework.Collections;
using System;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Base class for network sessions.
    /// </summary>
    public abstract class NetSession : INetSession
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetSession"/>.
        /// </summary>
        /// <param name="service">The service.</param>
        /// <param name="msgDecoder">The msg decoder.</param>
        /// <param name="msgEncoder">The msg encoder.</param>
        /// <param name="id">The guid.</param>
        /// <param name="socket">The socket.</param>
        protected NetSession(
            INetService service,
            INetMsgDecoder msgDecoder,
            INetMsgEncoder msgEncoder,
            Guid id,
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
        public Guid UniqueId { get; private set; }

        /// <inheritdoc />
        public INetConnection Connection { get; private set; }

        /// <inheritdoc />
        public abstract Task<bool> Start();

        /// <inheritdoc />
        public virtual void Terminate(NetSessionTerminateCaller caller)
        {
            switch (caller)
            {
                case NetSessionTerminateCaller.SessionManager:
                {
                    Console.WriteLine("NetworkSession - terminate called by session mgr.");
                    this.Connection.Terminate();

                    //NOTE: This is the only valid case where we need to do all the cleanup. 
                    //This is coz other cases of this switch simply make session manager
                    //to call the Terminate method with NetworkSessionTerminateCaller.SessionManager arg.
                }
                    break;

                case NetSessionTerminateCaller.NetworkConnection:
                {
                    Console.WriteLine("NetworkSession - terminate called by NetworkConnection, making call from SessionManager.");
                    this.Service.SessionManager.TerminateSession(this);
                }
                    break;

                case NetSessionTerminateCaller.NetworkSession:
                {
                    Console.WriteLine("NetworkSession - terminate called by session itself, making call from SessionManager.");
                    this.Service.SessionManager.TerminateSession(this);
                }
                    break;

                default:
                    throw new InvalidOperationException("NetworkSession - terminate called by unknown caller.");

            }
        }

        /// <summary>
        /// Queues / sends packet to the network (after encoding with <see cref="INetMsgEncoder"/>).
        /// </summary>
        /// <param name="packet">The packet.</param>
        /// <param name="flush">The flush flag.</param>
        public void SendPacket(NetMsg packet, bool flush = false)
        {
            this.MsgEncoder.Encode(packet);
            if(flush)
                this.FlushOutgoingPackets();
        }

        /// <summary>
        /// Flushes all data pending at <see cref="INetMsgEncoder"/>.
        /// </summary>
        public void FlushOutgoingPackets()
        {
            IBinaryStream buffer = this.MsgEncoder.GetOutgoingBuffer();
            Memory<byte> memory = buffer.ReadArray<byte>(buffer.Length);

            this.Connection.SendData(memory, true);

        }

        #endregion
    }
}
