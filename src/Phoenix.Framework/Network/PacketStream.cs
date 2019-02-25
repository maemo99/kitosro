using Phoenix.Framework.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The packet stream.
    /// </summary>
    public class PacketStream : BinaryStream, IPacketStream
    {
        #region Constructors & destructors

        /// <summary>
        /// Initializes a new instance of <see cref="PacketStream"/> for writing.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        public PacketStream(ushort opcode) : 
            base()
        {
            this.Opcode = opcode;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="PacketStream"/> for reading.
        /// </summary>
        /// <param name="opcode">The packet opcode.</param>
        /// <param name="data">The packet content (no header). All that stuff should be
        /// managed by the network serialization related code.</param>
        public PacketStream(ushort opcode, ReadOnlyMemory<Byte> data) :
            base(data)
        {
            this.Opcode = opcode;
        }

        #endregion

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
            var binStream = (this as IBinaryStream);

            if (binStream.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("Cannot read from stream which is not in read mode.");

            UInt16 strLength = binStream.Read<UInt16>();

            if (strLength > Int16.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than Int16.MaxValue are not supported.");

            if (strLength > (binStream.Length - binStream.Offset))
                throw new IndexOutOfRangeException("String byte length out of binary stream bounds.");

            var encoding = ASCIIEncoding.GetEncoding(codepage);
            ICollection<Byte> strBytes = binStream.Read<Byte>(strLength);
            return encoding.GetString(strBytes.ToArray());
        }

        /// <summary>
        /// Writes an ASCII string to the stream.
        /// </summary>
        /// <param name="str">The string.</param>
        /// <param name="codepage">The codepage.</param>
        public void WriteStringASCII(string str, int codepage = 1251)
        {
            var binStream = (this as IBinaryStream);

            if (binStream.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("Cannot write to stream which is not in write mode.");

            if (str.Length > Int16.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than Int16.MaxValue are not supported.");

            var encoding = ASCIIEncoding.GetEncoding(codepage);
            ICollection<byte> strBytes = encoding.GetBytes(str);

            binStream.Write<UInt16>((UInt16) str.Length);
            binStream.Write<Byte>(encoding.GetBytes(str));
        }

        /// <summary>
        /// Reads an unicode string from the stream.
        /// </summary>
        /// <returns>The string.</returns>
        public string ReadStringUnicode()
        {
            var binStream = (this as IBinaryStream);

            if (binStream.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("Cannot read from stream which is not in read mode.");

            UInt16 strLength = binStream.Read<UInt16>();

            if (strLength > Int16.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than Int16.MaxValue are not supported.");

            if ((strLength * 2) > (binStream.Length - binStream.Offset))
                throw new IndexOutOfRangeException("String byte length out of binary stream bounds.");

            var encoding = UnicodeEncoding.Default;

            //Real str length (bytes) is actually two times as big because unicode uses 2 bytes per symbol.
            ICollection<Byte> strBytes = binStream.Read<Byte>(strLength * 2);
            return encoding.GetString(strBytes.ToArray());
        }

        /// <summary>
        /// Writes an unicode string to the stream.
        /// </summary>
        /// <param name="str">The string.</param>
        public void WriteStringUnicode(string str)
        {
            var binStream = (this as IBinaryStream);

            if (binStream.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("Cannot write to stream which is not in write mode.");

            if (str.Length > Int16.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than Int16.MaxValue are not supported.");

            var encoding = UnicodeEncoding.Default;
            ICollection<byte> strBytes = encoding.GetBytes(str);

            //Real str length (bytes) is actually two times as big because unicode uses 2 bytes per symbol,
            //but in this case we have to write the symbol count, not the byte count.
            binStream.Write<UInt16>((UInt16)str.Length);
            binStream.Write<Byte>(encoding.GetBytes(str));
        }

        #endregion
    }
}
