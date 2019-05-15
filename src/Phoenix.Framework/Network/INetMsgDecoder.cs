using System;
using System.Collections.Concurrent;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for network msg decoder.
    /// </summary>
    public interface INetMsgDecoder
    {
        /// <summary>
        /// Decodes packets from raw network IO input.
        /// </summary>
        /// <param name="data">The network raw data.</param>
        void Decode(ReadOnlyMemory<byte> data);

        /// <summary>
        /// Gets the decoded packets ready for processing.
        /// </summary>
        /// <returns>The packet queue.</returns>
        ConcurrentQueue<INetMsg> GetPackets();
    }
}
