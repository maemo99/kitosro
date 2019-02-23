using Phoenix.Framework.Collections;
using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The packet stream interface.
    /// All SRO strings are prefixed by two bytes length.
    /// Length of unicode is count of bytes / 2.
    /// </summary>
    public interface IPacketStream : IBinaryStream, IDisposable
    {
        /// <summary>
        /// Gets the packet opcode.
        /// </summary>
        ushort Opcode { get; }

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
        /// <param name="str">The string.</param>
        void WriteStringUnicode(string str);
    }
}
