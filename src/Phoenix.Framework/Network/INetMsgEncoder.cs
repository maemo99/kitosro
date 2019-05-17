using Phoenix.Framework.Collections;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for net msg encoder.
    /// </summary>
    public interface INetMsgEncoder
    {
        /// <summary>
        /// Prepares given packets for sending.
        /// </summary>
        /// <param name="msg"></param>
        void Encode(INetMsg msg);

        /// <summary>
        /// Gets the encoded packets ready for raw net IO output.
        /// </summary>
        /// <returns></returns>
        IBinaryStream GetOutgoingBuffer();
    }
}
