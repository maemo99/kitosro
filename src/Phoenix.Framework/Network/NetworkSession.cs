using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using Phoenix.Framework.Collections;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Base class for network sessions.
    /// </summary>
    public abstract class NetworkSession : INetworkSession
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetworkSession"/>.
        /// </summary>
        /// <param name="service">The service.</param>
        /// <param name="packetDecoder">The packet decoder.</param>
        /// <param name="packetEncoder">The packet encoder.</param>
        /// <param name="id">The guid.</param>
        /// <param name="socket">The socket.</param>
        protected NetworkSession(
            INetworkService service,
            IPacketDecoder packetDecoder,
            IPacketEncoder packetEncoder,
            Guid id,
            Socket socket)
        {
            this.Service = service;
            this.UniqueId = id;
            this.Connection = new NetworkConnection(socket);
            this.PacketDecoder = packetDecoder;
            this.PacketEncoder = packetEncoder;
        }

        #endregion

        #region INetworkSession

        /// <inheritdoc />
        public INetworkService Service { get; private set; }

        /// <inheritdoc />
        public IPacketDecoder PacketDecoder { get; private set; }

        /// <inheritdoc />
        public IPacketEncoder PacketEncoder { get; private set; }

        /// <inheritdoc />
        public Guid UniqueId { get; private set; }

        /// <inheritdoc />
        public INetworkConnection Connection { get; private set; }

        /// <inheritdoc />
        public abstract Task<bool> Start();

        /// <inheritdoc />
        public virtual void Terminate(NetworkSessionTerminateCaller caller)
        {
            switch (caller)
            {
                case NetworkSessionTerminateCaller.SessionManager:
                {
                    Console.WriteLine("NetworkSession - terminate called by session mgr.");
                    this.Connection.Terminate();

                    //NOTE: This is the only valid case where we need to do all the cleanup. 
                    //This is coz other cases of this switch simply make session manager
                    //to call the Terminate method with NetworkSessionTerminateCaller.SessionManager arg.
                }
                    break;

                case NetworkSessionTerminateCaller.NetworkConnection:
                {
                    Console.WriteLine("NetworkSession - terminate called by NetworkConnection, making call from SessionManager.");
                    this.Service.SessionManager.TerminateSession(this);
                }
                    break;

                case NetworkSessionTerminateCaller.NetworkSession:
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
        /// Queues / sends packet to the network (after encoding with <see cref="IPacketEncoder"/>).
        /// </summary>
        /// <param name="packet">The packet.</param>
        /// <param name="flush">The flush flag.</param>
        public void SendPacket(PacketStream packet, bool flush = false)
        {
            this.PacketEncoder.Encode(packet);
            if(flush)
                this.FlushOutgoingPackets();
        }

        /// <summary>
        /// Flushes all data pending at <see cref="IPacketEncoder"/>.
        /// </summary>
        public void FlushOutgoingPackets()
        {
            IBinaryStream buffer = this.PacketEncoder.GetOutgoingBuffer();
            Memory<byte> memory = buffer.ReadArray<byte>(buffer.Length);

            this.Connection.SendData(memory, true);

        }

        #endregion
    }
}
