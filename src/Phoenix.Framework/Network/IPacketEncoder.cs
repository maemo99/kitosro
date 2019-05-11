using System.Buffers;
using System.Collections.Concurrent;
using Phoenix.Framework.Collections;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for packet encoder.
    /// </summary>
    public interface IPacketEncoder
    {
        /// <summary>
        /// Prepares given packets for sending.
        /// </summary>
        /// <param name="packet"></param>
        void Encode(IPacketStream packet);

        /// <summary>
        /// Gets the encoded packets ready for raw net IO output.
        /// </summary>
        /// <returns></returns>
        IBinaryStream GetOutgoingBuffer();
    }
}
