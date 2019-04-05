using Phoenix.Framework.Collections;

using System;
using System.Text;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The packet stream.
    /// </summary>
    public class PacketStream : BinaryStream, IPacketStream
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="PacketStream"/> for writing.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        public PacketStream(ushort opcode)
        {
            this.Opcode = opcode;
        }

        #endregion Constructors

        #region IPacketStream

        /// <summary>
        /// Gets the packet opcode.
        /// </summary>
        public ushort Opcode { get; private set; }

        /// <summary>
        /// Reads an ASCII string from the stream.
        /// </summary>
        /// <param name="codepage">The codepage.</param>
        /// <returns>The string.</returns>
        public string ReadStringASCII(int codepage = 1251)
        {
            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("Cannot read from stream which is not in read mode.");

            var length = this.Read<ushort>();
            if (length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than short.MaxValue are not supported.");

            if (this.Remaining < length)
                throw new IndexOutOfRangeException("String byte length out of binary stream bounds.");

            var encoding = Encoding.GetEncoding(codepage);

            var buffer = this.ReadArray<byte>(length);
            return encoding.GetString(buffer);
        }

        /// <summary>
        /// Writes an ASCII string to the stream.
        /// </summary>
        /// <param name="value">The string.</param>
        /// <param name="codepage">The codepage.</param>
        public void WriteStringASCII(string value, int codepage = 1251)
        {
            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("Cannot write to stream which is not in write mode.");

            if (value.Length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than Int16.MaxValue are not supported.");

            var encoding = Encoding.GetEncoding(codepage);

            this.Write((ushort)value.Length);
            this.WriteArray(encoding.GetBytes(value));
        }

        /// <summary>
        /// Reads an unicode string from the stream.
        /// </summary>
        /// <returns>The string.</returns>
        public string ReadStringUnicode()
        {
            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("Cannot read from stream which is not in read mode.");

            var length = this.Read<ushort>();
            if (length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than short.MaxValue are not supported.");

            if (this.Remaining < length * 2)
                throw new IndexOutOfRangeException("String byte length out of binary stream bounds.");

            //Real str length (bytes) is actually two times as big because unicode uses 2 bytes per symbol.
            var buffer = this.ReadArray<byte>(length * 2);
            return Encoding.Unicode.GetString(buffer);
        }

        /// <summary>
        /// Writes an unicode string to the stream.
        /// </summary>
        /// <param name="value">The string.</param>
        public void WriteStringUnicode(string value)
        {
            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("Cannot write to stream which is not in write mode.");

            if (value.Length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than short.MaxValue are not supported.");

            //Real str length (bytes) is actually two times as big because unicode uses 2 bytes per symbol,
            //but in this case we have to write the symbol count, not the byte count.
            this.Write((ushort)value.Length);
            this.WriteArray(Encoding.Unicode.GetBytes(value));
        }

        #endregion IPacketStream
    }
}