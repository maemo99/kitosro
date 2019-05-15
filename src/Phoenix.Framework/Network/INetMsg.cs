using Phoenix.Framework.Collections;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for a packet stream.
    /// </summary>
    public interface INetMsg : IBinaryStream
    {
#if SSA_LEGACY

        /// <summary>
        /// Legacy SSA Lock method.
        /// </summary>
        void Lock();

        /// <summary>
        /// Legacy SSA GetBytes method.
        /// </summary>
        /// <returns></returns>
        byte[] GetBytes();

#endif

        /// <summary>
        /// Gets the message identifier.
        /// </summary>
        NetMsgID MsgID { get; }

        #region SSA legacy properties

        /// <summary>
        /// Gets the flag indicating whether the packet is massive.
        /// </summary>
        bool Massive { get; }

        /// <summary>
        /// Gets the flag indicating whether the packet is encrypted.
        /// </summary>
        bool Encrypted { get; }

        #endregion

        /// <summary>
        /// Reads an ASCII string from the stream.
        /// </summary>
        /// <param name="codepage">The codepage.</param>
        /// <returns>The string.</returns>
        string ReadStringASCII(int codepage = 1251);

        /// <summary>
        /// Writes an ASCII string to the stream.
        /// </summary>
        /// <param name="str">The string.</param>
        /// <param name="codepage">The codepage.</param>
        void WriteStringASCII(string str, int codepage = 1251);

        /// <summary>
        /// Reads an unicode string from the stream.
        /// </summary>
        /// <returns>The string.</returns>
        string ReadStringUnicode();

        /// <summary>
        /// Writes an unicode string to the stream.
        /// </summary>
        /// <param name="str"></param>
        void WriteStringUnicode(string str);
    }
}
