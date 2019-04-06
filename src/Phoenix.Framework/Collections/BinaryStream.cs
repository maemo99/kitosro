using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Phoenix.Framework.Collections
{
    /// <summary>
    /// The simple binary stream implementation.
    /// Thanks Daxter for the idea for this :).
    /// </summary>
    public class BinaryStream : IBinaryStream
    {
        #region BinaryStream private & static

        private MemoryStream _memoryStream;
        private BinaryReader _reader;
        private BinaryWriter _writer;
        private bool _isDisposed;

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
        public BinaryStream(ReadOnlyMemory<byte> memory)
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

        #region IBinaryStream

        /// <inheritdoc />
        public BinaryStreamMode Mode { get; private set; }

        /// <inheritdoc />
        public int Length => (int)_memoryStream.Length;

        /// <inheritdoc />
        public int Offset => (int)_memoryStream.Position;

        /// <inheritdoc />
        public int Remaining => (int)(_memoryStream.Length - _memoryStream.Position);

        /// <inheritdoc />
        public void Seek(int offset, SeekOrigin seekOrigin = SeekOrigin.Begin)
        {
            if (offset > this.Length)
                throw new IndexOutOfRangeException("Trying to seek outside stream bounds.");

            _memoryStream.Seek(offset, seekOrigin);
        }

        /// <inheritdoc />
        public void SwitchMode(BinaryStreamMode newMode)
        {
            if (this.Mode == newMode)
                return;

            //Must be set before seek call, otherwise Seek will fail
            this.Mode = newMode;

            if (newMode == BinaryStreamMode.Read)
            {
                if (_reader == null)
                    _reader = new BinaryReader(_memoryStream);

                this.Seek(0, SeekOrigin.Begin);
            }

            if (newMode == BinaryStreamMode.Write)
            {
                if (_writer == null)
                    _writer = new BinaryWriter(_memoryStream);

                this.Seek(0, SeekOrigin.End);
            }


        }


        /// <inheritdoc />
        public T Read<T>()
            where T : unmanaged
        {
            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("The stream is not in read mode.");

            var value = default(T);
            var span = MemoryMarshal.CreateSpan(ref value, 1); // dunno about this
            _memoryStream.Read(MemoryMarshal.Cast<T, byte>(span));
            return value;
        }

        /// <inheritdoc />
        public void ReadArray<T>(in Memory<T> memory)
            where T : unmanaged
        {
            this.ReadArray(memory.Span);
        }

        /// <inheritdoc />
        public void ReadArray<T>(in Span<T> destination)
            where T : unmanaged
        {
            if (destination.Length <= 0)
                throw new IndexOutOfRangeException("Count of items must be positive.");

            if (this.Mode != BinaryStreamMode.Read)
                throw new InvalidOperationException("The stream is not in read mode.");

            _memoryStream.Read(MemoryMarshal.Cast<T, byte>(destination));
        }

        /// <inheritdoc />
        public T[] ReadArray<T>(int count)
            where T : unmanaged
        {
            var values = new T[count];
            this.ReadArray(values.AsSpan());
            return values;
        }

        /// <inheritdoc />
        public void Write<T>(T value)
            where T : unmanaged
        {
            this.Write(ref value);
        }

        /// <inheritdoc />
        public void Write<T>(ref T value)
            where T : unmanaged
        {
            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("The stream is not in write mode.");

            var span = MemoryMarshal.CreateReadOnlySpan(ref value, 1); // dunno about this
            _memoryStream.Write(MemoryMarshal.Cast<T, byte>(span));
        }

        /// <inheritdoc />
        public void WriteArray<T>(in T[] values)
            where T : unmanaged
        {
            this.WriteArray<T>(values.AsSpan());
        }

        /// <inheritdoc />
        public void WriteArray<T>(in T[] values, int offset, int count)
            where T : unmanaged
        {
            this.WriteArray<T>(values.AsSpan(offset, count));
        }

        /// <inheritdoc />
        public void WriteArray<T>(in ReadOnlyMemory<T> source)
            where T : unmanaged
        {
            this.WriteArray(source.Span);
        }

        /// <inheritdoc />
        public void WriteArray<T>(in ReadOnlySpan<T> source)
            where T : unmanaged
        {
            if (this.Mode != BinaryStreamMode.Write)
                throw new InvalidOperationException("The stream is not in write mode.");

            _memoryStream.Write(MemoryMarshal.Cast<T, byte>(source));
        }

        #endregion IBinaryStream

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

        #endregion IDisposable
    }
}