using System;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Source of Terminate() call.
    /// </summary>
    public enum NetSessionTerminateCaller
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
    public interface INetSession
    {
        /// <summary>
        /// Gets the network service.
        /// </summary>
        INetService Service { get; }

        /// <summary>
        /// Gets the msg decoder.
        /// </summary>
        INetMsgDecoder MsgDecoder { get; }

        /// <summary>
        /// Gets the packet encoder.
        /// </summary>
        INetMsgEncoder MsgEncoder { get; }

        /// <summary>
        /// Gets the unique session identifier.
        /// </summary>
        Guid UniqueId { get; }

        /// <summary>
        /// Gets the network connection.
        /// </summary>
        INetConnection Connection { get; }

        /// <summary>
        /// Starts the session.
        /// </summary>
        /// <returns>The task.</returns>
        Task<bool> Start();

        /// <summary>
        /// Terminates the session.
        /// </summary>
        /// <param name="caller">The caller.</param>
        void Terminate(NetSessionTerminateCaller caller);

        /// <summary>
        /// Queues / sends packet to the network (after encoding with <see cref="INetMsgEncoder"/>).
        /// </summary>
        /// <param name="packet"></param>
        /// <param name="flush"></param>
        void SendPacket(NetMsg packet, bool flush = false);

        /// <summary>
        /// Flushes all data pending at <see cref="INetMsgEncoder"/>.
        /// </summary>
        void FlushOutgoingPackets();
    }
}
