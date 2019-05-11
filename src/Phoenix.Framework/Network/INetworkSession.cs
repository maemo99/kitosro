using System;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Source of Terminate() call.
    /// </summary>
    public enum NetworkSessionTerminateCaller
    {
        /// <summary>
        /// The terminate method was called from session manager.
        /// </summary>
        SessionManager,

        /// <summary>
        /// The terminate method was called from session instance itself.
        /// </summary>
        NetworkConnection,

        /// <summary>
        /// The terminate method was called by session itself.
        /// </summary>
        NetworkSession,
    }

    /// <summary>
    /// Interface for network session (context).
    /// </summary>
    public interface INetworkSession
    {
        /// <summary>
        /// Gets the network service.
        /// </summary>
        INetworkService Service { get; }

        /// <summary>
        /// Gets the packet decoder.
        /// </summary>
        IPacketDecoder PacketDecoder { get; }

        /// <summary>
        /// Gets the packet encoder.
        /// </summary>
        IPacketEncoder PacketEncoder { get; }

        /// <summary>
        /// Gets the unique session identifier.
        /// </summary>
        Guid UniqueId { get; }

        /// <summary>
        /// Gets the network connection.
        /// </summary>
        INetworkConnection Connection { get; }

        /// <summary>
        /// Starts the session.
        /// </summary>
        /// <returns>The task.</returns>
        Task<bool> Start();

        /// <summary>
        /// Terminates the session.
        /// </summary>
        /// <param name="caller">The caller.</param>
        void Terminate(NetworkSessionTerminateCaller caller);

        /// <summary>
        /// Queues / sends packet to the network (after encoding with <see cref="IPacketEncoder"/>).
        /// </summary>
        /// <param name="packet"></param>
        /// <param name="flush"></param>
        void SendPacket(PacketStream packet, bool flush = false);

        /// <summary>
        /// Flushes all data pending at <see cref="IPacketEncoder"/>.
        /// </summary>
        void FlushOutgoingPackets();
    }
}
