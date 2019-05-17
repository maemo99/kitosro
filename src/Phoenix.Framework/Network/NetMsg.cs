using Phoenix.Framework.Collections;
using System;
using System.IO;
using System.Text;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Net msg implementation based on binary stream.
    /// </summary>
    public class NetMsg : BinaryStream, INetMsg
    {
        #region SSA Legacy constructors

#if SSA_LEGACY

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsg"/>.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        /// <param name="encrypted">The encryption flag.</param>
        /// <param name="massive">The massive flag.</param>
        /// <param name="source">The source array.</param>
        public NetMsg(ushort opcode, bool encrypted, bool massive, byte[] source) :
            this(opcode, encrypted, massive)
        {
            this.SwitchMode(BinaryStreamMode.Write);
            this.WriteArray<byte>(source.AsSpan());
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsg"/>.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        /// <param name="encrypted">The encryption flag.</param>
        /// <param name="massive">The massive flag.</param>
        /// <param name="source">The source array.</param>
        /// <param name="offset">The offset.</param>
        /// <param name="count">The count of bytes.</param>
        public NetMsg(ushort opcode, bool encrypted, bool massive, byte[] source, int offset, int count) :
            this(opcode, encrypted, massive)
        {
            if ((offset + count) > source.Length)
                throw new IndexOutOfRangeException("Source byte array offset/length out of bounds.");

            this.SwitchMode(BinaryStreamMode.Write);
            this.WriteArray<byte>(source.AsSpan(offset, count));
        }

#endif

        #endregion

        #region SSA Legacy methods

#if SSA_LEGACY

        /// <summary>
        /// Switches the packet stream to read mode and seeks to its beginning.
        /// </summary>
        public void Lock()
        {
            this.SwitchMode(BinaryStreamMode.Read);
            this.Seek(0, SeekOrigin.Begin);
        }

        /// <summary>
        /// Legacy SSA GetBytes method.
        /// </summary>
        /// <returns></returns>
        public byte[] GetBytes()
        {
            int originalPos = this.Offset;

            this.Lock();
            this.Seek(0, SeekOrigin.Begin);

            byte[] bytes = new byte[this.Length];
            var memory = new Memory<byte>(bytes);
            this.ReadArray<byte>(memory);

            this.Seek(originalPos);

            return bytes;
        }

#endif

        #endregion

        #region Constructors & destructor

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsg"/>.
        /// </summary>
        /// <param name="msgID">The message id.</param>
        /// <param name="encrypted">The encryption flag.</param>
        /// <param name="massive">The massive flag.</param>
        public NetMsg(
            NetMsgID msgID,
            bool encrypted = false,
            bool massive = false)
        {
            if (encrypted && massive)
                throw new ArgumentException("Net msgs cannot be both encrypted and massive.");

            this.MsgID = msgID;
            this.Encrypted = encrypted;
            this.Massive = massive;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsg"/>.
        /// </summary>
        /// <param name="direction">The msg direction.</param>
        /// <param name="appID">The app id.</param>
        /// <param name="operation">The operation.</param>
        /// <param name="encrypted">The encryption flag.</param>
        /// <param name="massive">The massive flag.</param>
        public NetMsg(
            NetMsgDirection direction,
            NetMsgAppID appID,
            ushort operation,
            bool encrypted = false,
            bool massive = false)
        {
            if (encrypted && massive)
                throw new ArgumentException("Net msgs cannot be both encrypted and massive.");

            this.MsgID = new NetMsgID(direction, appID, operation);
            this.Encrypted = encrypted;
            this.Massive = massive;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsg"/>.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        public NetMsg(ushort opcode) :
            base()
        {
            this.MsgID = new NetMsgID(opcode);

            this.Encrypted = false;
            this.Massive = false;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsg"/>.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        /// <param name="encrypted">The encryption flag.</param>
        public NetMsg(ushort opcode, bool encrypted) :
            base()
        {
            this.MsgID = new NetMsgID(opcode);

            this.Encrypted = encrypted;
            this.Massive = false;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsg"/>.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        /// <param name="encrypted">The encryption flag.</param>
        /// <param name="massive">The massive flag.</param>
        public NetMsg(ushort opcode, bool encrypted, bool massive) :
            base()
        {
            this.MsgID = new NetMsgID(opcode);

            this.Encrypted = encrypted;
            this.Massive = massive;
        }

        #endregion

        #region INetMsg

        /// <inheritdoc />
        public NetMsgID MsgID { get; private set; }

        /// <inheritdoc />
        public bool Encrypted { get; private set; }

        /// <inheritdoc />
        public bool Massive { get; private set; }

        /// <inheritdoc />
        public string ReadStringASCII(int codepage = 1251)
        {
            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("The stream is not in read mode.");

            var length = this.Read<ushort>();
            if (length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than short.MaxValue are not supported.");

            if ((this.Length - this.Offset) < length)
                throw new IndexOutOfRangeException("Cannot read beyond the stream bounds.");

            var encoding = Encoding.GetEncoding(codepage);
            var buffer = this.ReadArray<byte>(length);

            return encoding.GetString(buffer);
        }

        /// <inheritdoc />
        public void WriteStringASCII(string str, int codepage = 1251)
        {
            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("The stream is not in write mode.");

            if (str.Length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than short.MaxValue are not supported.");

            var encoding = Encoding.GetEncoding(codepage);

            this.Write<ushort>((ushort)str.Length);
            this.WriteArray<byte>(encoding.GetBytes(str).AsSpan());
        }

        /// <inheritdoc />
        public string ReadStringUnicode()
        {
            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("The stream is not in read mode.");

            var length = this.Read<ushort>();
            if (length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than short.MaxValue are not supported.");


            //NOTE: Real string length (bytes) is actually two times bigger because unicode uses 2 bytes per
            //symbol, but SRO uses the symbol count, not the byte count.
            if ((this.Length - this.Offset) < (length * 2))
                throw new IndexOutOfRangeException("Cannot read beyond the stream bounds.");

            return Encoding.Unicode.GetString(this.ReadArray<byte>(length * 2));
        }

        /// <inheritdoc />
        public void WriteStringUnicode(string str)
        {
            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("The stream is not in write mode.");

            if (str.Length > short.MaxValue)
                throw new IndexOutOfRangeException("Strings longer than short.MaxValue are not supported.");

            //NOTE: Real string length (bytes) is actually two times bigger because unicode uses 2 bytes per
            //symbol, but SRO uses the symbol count, not the byte count.
            this.Write<ushort>((ushort)str.Length);
            this.WriteArray<byte>(Encoding.Unicode.GetBytes(str).AsSpan());
        }

        #endregion
    }
}
