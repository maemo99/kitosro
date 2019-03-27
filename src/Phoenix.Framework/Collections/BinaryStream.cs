using System;
using System.Collections.Generic;
using System.IO;

namespace Phoenix.Framework.Collections
{
    /// <summary>
    /// The simple binary stream implementation.
    /// Thanks Daxter for the idea for this :).
    /// </summary>
    public class BinaryStream : IBinaryStream
    {
        #region BinaryStream private & static

        private delegate dynamic StreamReadHandler(BinaryReader reader);
        private delegate void StreamWriteHandler(BinaryWriter writer, dynamic value);

        private MemoryStream _memoryStream;
        private BinaryReader _reader;
        private BinaryWriter _writer;
        private bool _isDisposed;

        private static readonly Dictionary<Type, StreamReadHandler> ValueTypeReaders =
            new Dictionary<Type, StreamReadHandler>()
            {
                { typeof(SByte), reader => reader.ReadSByte() },
                { typeof(Byte), reader => reader.ReadByte() },
                { typeof(Int16), reader => reader.ReadInt16() },
                { typeof(UInt16), reader => reader.ReadUInt16() },
                { typeof(Int32), reader => reader.ReadInt32() },
                { typeof(UInt32), reader => reader.ReadUInt32() },
                { typeof(Int64), reader => reader.ReadInt64() },
                { typeof(UInt64), reader => reader.ReadUInt64() },
                { typeof(Single), reader => reader.ReadSingle() }, //32-bit single precision
                { typeof(Double), reader => reader.ReadDouble() }, //64-bit double precision

            };

        private static readonly Dictionary<Type, StreamWriteHandler> ValueTypeWriters =
            new Dictionary<Type, StreamWriteHandler>()
            {
                { typeof(SByte), (writer, value) => writer.Write(value) },
                { typeof(Byte), (writer, value) => writer.Write(value) },
                { typeof(Int16), (writer, value) => writer.Write(value) },
                { typeof(UInt16), (writer, value) => writer.Write(value) },
                { typeof(Int32), (writer, value) => writer.Write(value) },
                { typeof(UInt32), (writer, value) => writer.Write(value) },
                { typeof(Int64), (writer, value) => writer.Write(value) },
                { typeof(UInt64), (writer, value) => writer.Write(value) },
                { typeof(Single), (writer, value) => writer.Write(value) }, //32-bit single precision
                { typeof(Double), (writer, value) => writer.Write(value) }, //64-bit double precision
            };

        #endregion

        #region Constructors / destructors

        /// <summary>
        /// Initializes a new instance of <see cref="BinaryStream"/>.
        /// </summary>
        public BinaryStream()
        {
            _memoryStream = new MemoryStream();
            _reader = null;
            _writer = new BinaryWriter(_memoryStream);

            this.Mode = BinaryStreamMode.Write;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="BinaryStream"/>.
        /// </summary>
        /// <param name="memory">The memory.</param>
        public BinaryStream(ReadOnlyMemory<Byte> memory)
        {
            _memoryStream = new MemoryStream(memory.ToArray());
            _reader = new BinaryReader(_memoryStream);
            _writer = null;

            this.Mode = BinaryStreamMode.Read;
        }

        /// <summary>
        /// Destructs an instance of <see cref="BinaryStream"/>.
        /// </summary>
        ~BinaryStream()
        {
            this.Dispose(false);
        }

        #endregion

        public void Seek(int offset, SeekOrigin seekOrigin = SeekOrigin.Begin)
        {
            if (this.Mode == BinaryStreamMode.Write)
                throw new InvalidOperationException("Cannot seek stream while in read mode.");
            _memoryStream.Seek(offset, seekOrigin);
        }


        public void PrepareForReading()
        {
            this.Mode = BinaryStreamMode.Read;
            this.Seek(0, SeekOrigin.Begin);

            _reader = new BinaryReader(_memoryStream);
        }

        #region IBinaryStream

        /// <summary>
        /// Gets or sets the stream mode.
        /// </summary>
        public BinaryStreamMode Mode { get; private set; }

        /// <summary>
        /// Gets the current stream length.
        /// </summary>
        public int Length => (int)_memoryStream.Length;

        /// <summary>
        /// Gets the current stream offset (position).
        /// </summary>
        public int Offset => (int)_memoryStream.Position;

        /// <summary>
        /// Reads an value from the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <returns>The value.</returns>
        public T Read<T>()
        {
            if (!ValueTypeReaders.TryGetValue(typeof(T), out StreamReadHandler reader))
                throw new ArgumentException($"Type [{typeof(T).Name}] is not readable.");

            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("The stream is not in read mode.");

            return reader.Invoke(_reader);
        }

        /// <summary>
        /// Reads an collection if items of given type.
        /// </summary>
        /// <typeparam name="T">The type of items.</typeparam>
        /// <param name="count">The count of items.</param>
        /// <returns>The collection.</returns>
        public ICollection<T> Read<T>(int count)
        {
            if (!ValueTypeReaders.TryGetValue(typeof(T), out StreamReadHandler reader))
                throw new ArgumentException($"Type [{typeof(T).Name}] is not readable.");

            if (count <= 0)
                throw new IndexOutOfRangeException("Count of items must be positive.");

            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("The stream is not in read mode.");

            ICollection<T> result = new List<T>(count);
            for (int i = 0; i < count; i++)
                result.Add(reader.Invoke(_reader));

            return result;
        }

        /// <summary>
        /// Writes values to the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <param name="items">The items.</param>
        public void Write<T>(params T[] items)
        {
            if (!ValueTypeWriters.TryGetValue(typeof(T), out StreamWriteHandler writer))
                throw new ArgumentException($"Type [{typeof(T).Name}] is not writable.");

            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("The stream is not in write mode.");

            foreach (var item in items)
                writer.Invoke(_writer, item);
        }

        /// <summary>
        /// Writes items to the stream.
        /// </summary>
        /// <typeparam name="T">The type of items.</typeparam>
        /// <param name="offset">The starting offset.</param>
        /// <param name="count">The count of items.</param>
        /// <param name="items">The items.</param>
        public void Write<T>(int offset, int count, params T[] items)
        {
            if (!ValueTypeWriters.TryGetValue(typeof(T), out StreamWriteHandler writer))
                throw new ArgumentException($"Type [{typeof(T).Name}] is not writable.");

            if ((offset + count) > items.Length)
                throw new IndexOutOfRangeException("Invalid source offset / count.");

            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("The stream is not in write mode.");

            for (int i = offset; i < (offset + count); i++)
                writer.Invoke(_writer, items[i]);
        }

        /// <summary>
        /// Writes an collection (list) of items to the stream. 
        /// </summary>
        /// <typeparam name="T">The type of items.</typeparam>
        /// <param name="items">The list of items.</param>
        /// <param name="offset">The starting offset.</param>
        /// <param name="count">The count of items.</param>
        public void Write<T>(List<T> items, int offset, int count)
        {
            if (!ValueTypeWriters.TryGetValue(typeof(T), out StreamWriteHandler writer))
                throw new ArgumentException($"Type [{typeof(T).Name}] is not writable.");

            if ((offset + count) > items.Count)
                throw new IndexOutOfRangeException("Invalid source offset / count.");

            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("The stream is not in write mode.");

            for (int i = offset; i < (offset + count); i++)
                writer.Invoke(_writer, items[i]);
        }

        /// <summary>
        /// Reads an enumeration from the stream.
        /// </summary>
        /// <typeparam name="TEnum">The type of enum.</typeparam>
        /// <returns>The enum.</returns>
        public TEnum ReadEnum<TEnum>() where
            TEnum : IComparable, IFormattable, IConvertible
        {
            //Filter out value types that are not supported by the enum impl itself.
            if (!typeof(TEnum).IsEnum)
                throw new ArgumentException($"Type [{typeof(TEnum).Name}] is not enum.");

            var underlyingType = Enum.GetUnderlyingType(typeof(TEnum));
            if (!ValueTypeReaders.TryGetValue(underlyingType, out StreamReadHandler reader))
                throw new ArgumentException($"Type [{underlyingType}] is not readable.");

            return (TEnum)reader.Invoke(_reader);
        }

        /// <summary>
        /// Writes an enumeration to the stream.
        /// </summary>
        /// <typeparam name="TEnum">The type of enum.</typeparam>
        /// <param name="enum">The enum.</param>
        public void WriteEnum<TEnum>(TEnum @enum) where
            TEnum : IComparable, IFormattable, IConvertible
        {
            //Filter out value types that are not supported by the enum impl itself.
            if (!typeof(TEnum).IsEnum)
                throw new ArgumentException($"Type [{typeof(TEnum).Name} is not enum.");

            var underlyingType = Enum.GetUnderlyingType(typeof(TEnum));
            if (!ValueTypeWriters.TryGetValue(underlyingType, out StreamWriteHandler writer))
                throw new ArgumentException($"Type [{underlyingType}] is not readable.");

            writer.Invoke(_writer, @enum);
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// The <see cref="IDisposable.Dispose"/> implementation.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// The <see cref="IDisposable.Dispose"/> implementation.
        /// </summary>
        /// <param name="disposing">The disposal flag.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed)
                return;

            if (disposing)
            {
                _reader?.Dispose();
                _writer?.Dispose();
                _memoryStream?.Dispose();

                _reader = null;
                _writer = null;
                _memoryStream = null;
            }

            _isDisposed = true;
        }

        #endregion
    }
}
