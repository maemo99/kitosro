using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Phoenix.Framework.Network.Messaging
{
    public class Message : IMessage
    {
        #region Const

        public const ushort BufferSize = 4096;
        public const ushort HeaderSize = 6;
        public const ushort DataSize = BufferSize - HeaderSize;

        public const ushort HeaderOffset = 0;
        public const ushort SizeOffset = HeaderOffset + 0;
        public const ushort IDOffset = HeaderOffset + 2;
        public const ushort SequenceOffset = HeaderOffset + 4;
        public const ushort CRCOffset = HeaderOffset + 5;
        public const ushort DataOffset = HeaderOffset + HeaderSize;

        public const ushort EncryptOffset = HeaderOffset + 2;
        public const ushort EncryptSize = HeaderSize - HeaderOffset;
        public const ushort EncryptMask = 0x8000;

        private const int NS_IN_MS = 1000000;

        #endregion Const

        #region Fields

        private readonly IMemoryOwner<byte> _owner;
        private readonly Memory<byte> _memory;
        private readonly Memory<byte> _dataMemory;

        private int _readPosition = 0;
        private int _writePosition = 0;

        #endregion Fields

        #region Properties

        public ushort Size
        {
            get
            {
                return (ushort)(MemoryMarshal.Read<ushort>(_memory.Span.Slice(SizeOffset, Unsafe.SizeOf<ushort>())) & ~EncryptMask);
            }
            set
            {
                var span = _memory.Span.Slice(SizeOffset, Unsafe.SizeOf<ushort>());
                var size = (ushort)(value | MemoryMarshal.Read<ushort>(span) & EncryptMask);
                MemoryMarshal.Write(_memory.Span.Slice(SizeOffset, Unsafe.SizeOf<ushort>()), ref size);
            }
        }

        public bool Encrypted
        {
            get => (MemoryMarshal.Read<ushort>(_memory.Span.Slice(SizeOffset, Unsafe.SizeOf<ushort>())) & EncryptMask) != 0;
            set
            {
                var span = _memory.Span.Slice(SizeOffset, Unsafe.SizeOf<ushort>());
                var size = (ushort)(MemoryMarshal.Read<ushort>(span) & ~EncryptMask | (value ? EncryptMask : default));
                MemoryMarshal.Write(_memory.Span.Slice(SizeOffset, Unsafe.SizeOf<ushort>()), ref size);
            }
        }

        public MessageID ID
        {
            get => MemoryMarshal.Read<MessageID>(_memory.Span.Slice(IDOffset, Unsafe.SizeOf<MessageID>()));
            set => MemoryMarshal.Write(_memory.Span.Slice(IDOffset, Unsafe.SizeOf<MessageID>()), ref value);
        }

        internal byte Sequence
        {
            get => _memory.Span[SequenceOffset];
            set => _memory.Span[SequenceOffset] = value;
        }

        internal byte CRC
        {
            get => _memory.Span[CRCOffset];
            set => _memory.Span[CRCOffset] = value;
        }

        internal Memory<byte> Memory => _memory;

        #endregion Properties

        internal Message(IMemoryOwner<byte> owner)
        {
            _owner = owner;
            _memory = owner.Memory;
            _dataMemory = _memory.Slice(DataOffset, DataSize);
        }

        internal void CopyTo(Message message) => _memory.Span.Slice(0, HeaderSize + this.Size).CopyTo(message._memory.Span);

        public Message Clone()
        {
            var clone = MessagePool.Rent();
            this.CopyTo(clone);
            return clone;
        }

        object ICloneable.Clone() => this.Clone();

        internal Span<byte> GetBufferAt(int start) => _memory.Span.Slice(start);

        internal Span<byte> GetBufferAt(int start, int length) => _memory.Span.Slice(start, length);

        #region Read

        public bool TryRead<T>(out T value)
            where T : unmanaged
        {
            ushort size = (ushort)Unsafe.SizeOf<T>();
            if (_readPosition + size > this.Size)
            {
                value = default;
                return false;
            }

            if (MemoryMarshal.TryRead(_dataMemory.Span.Slice(_readPosition), out value))
            {
                _readPosition += size;
                return true;
            }
            return false;
        }

        public bool TryRead<T>(in Span<T> values) where T : unmanaged
        {
            var valueBytes = MemoryMarshal.AsBytes(values);

            ushort size = (ushort)valueBytes.Length;
            if (_readPosition + size > this.Size)
                return false;

            if (_dataMemory.Span.Slice(_readPosition, size).TryCopyTo(valueBytes))
            {
                _readPosition += size;
                return true;
            }
            return false;
        }

        public bool TryRead(out DateTime value)
        {
            value = default;

            if (!this.TryRead(out short year))
                return false;

            if (!this.TryRead(out short month))
                return false;

            if (!this.TryRead(out short day))
                return false;

            if (!this.TryRead(out short hour))
                return false;

            if (!this.TryRead(out short minute))
                return false;

            if (!this.TryRead(out short second))
                return false;

            if (!this.TryRead(out int nanosecond))
                return false;

            value = new DateTime(year, month, day, hour, minute, second, nanosecond / NS_IN_MS);
            return true;
        }

        public bool TryRead(out string value) => this.TryRead(out value, Encoding.ASCII);

        public bool TryRead(out string value, Encoding encoding)
        {
            if (!this.TryRead(out ushort length))
            {
                value = null;
                return false;
            }

            return this.TryRead(out value, length, encoding);
        }

        public bool TryRead(out string value, ushort length) => this.TryRead(out value, length, Encoding.ASCII);

        public bool TryRead(out string value, ushort length, Encoding encoding)
        {
            if (_readPosition + length > this.Size)
            {
                value = null;
                return false;
            }

            value = encoding.GetString(_dataMemory.Span.Slice(_readPosition, length));
            return true;
        }

        public bool TryReadModel<T>(out T model)
            where T : IMessageModelReadable, new()
        {
            model = new T();
            return model.TryRead(this);
        }

        public bool TryReadModelCollection<T>(ICollection<T> collection, MessageModelCountType counterType)
            where T : IMessageModelReadable, new()
        {
            if (collection.IsReadOnly)
                throw new MessageException("ReadOnly collections such as arrays are not supported.");

            var count = this.ReadCounterByType(counterType);
            for (int i = 0; i < count; i++)
            {
                if (!this.TryReadModel(out T obj))
                    return false;

                collection.Add(obj);
            }
            return true;
        }

        private int ReadCounterByType(MessageModelCountType modelCountType)
        {
            switch (modelCountType)
            {
                case MessageModelCountType.Byte:
                    if (this.TryRead(out byte byteCount))
                        return byteCount;
                    break;

                case MessageModelCountType.Short:
                    if (this.TryRead(out short shortCount))
                        return shortCount;
                    break;

                case MessageModelCountType.Int:
                    if (!this.TryRead(out int intCount))
                        return intCount;
                    break;
            }
            return -1;
        }

        public bool TryReadModelEnumeration<T>(ICollection<T> collection)
            where T : IMessageModelReadable, new()
        {
            //const byte ENUMERABLE_BEGIN = 0;
            const byte ENUMERABLE_NEXT = 1;
            //const byte ENUMERABLE_END = 2;

            if (!this.TryRead(out byte moveNext))
                return false;

            while (moveNext == ENUMERABLE_NEXT)
            {
                if (!this.TryReadModel(out T obj))
                    return false;

                collection.Add(obj);

                if (!this.TryRead(out moveNext))
                    return false;
            }
            return true;
        }

        #endregion Read

        #region Write

        public bool TryWrite<T>(T value) where T : unmanaged => this.TryWrite(ref value);

        public bool TryWrite<T>(ref T value)
            where T : unmanaged
        {
            if (MemoryMarshal.TryWrite(_dataMemory.Span.Slice(_writePosition), ref value))
            {
                _writePosition += (ushort)Unsafe.SizeOf<T>();
                this.Size = (ushort)_writePosition;
                return true;
            }
            return false;
        }

        public bool TryWrite(DateTime value)
        {
            if (!this.TryWrite((short)value.Year))
                return false;

            if (!this.TryWrite((short)value.Month))
                return false;

            if (!this.TryWrite((short)value.Day))
                return false;

            if (!this.TryWrite((short)value.Hour))
                return false;

            if (!this.TryWrite((short)value.Minute))
                return false;

            if (!this.TryWrite((short)value.Second))
                return false;

            if (!this.TryWrite(value.Millisecond * NS_IN_MS))
                return false;

            return true;
        }

        public bool TryWrite(string value) => this.TryWrite(value, Encoding.ASCII);

        public bool TryWrite(string value, Encoding encoding)
        {
            var byteCount = (ushort)encoding.GetByteCount(value);
            if (_writePosition + sizeof(ushort) + byteCount > BufferSize)
                return false;

            if (!this.TryWrite(byteCount))
                return false;

            var result = encoding.GetBytes(value, _dataMemory.Span.Slice(_writePosition));
            if (result > 0)
            {
                _writePosition += byteCount;
                this.Size = (ushort)_writePosition;
                return true;
            }

            return false;
        }

        public bool TryWrite<T>(in ReadOnlySpan<T> values)
            where T : unmanaged
        {
            var valueBytes = MemoryMarshal.AsBytes(values);
            if (valueBytes.TryCopyTo(_dataMemory.Span.Slice(_writePosition)))
            {
                _writePosition += (ushort)valueBytes.Length;
                this.Size = (ushort)_writePosition;
                return true;
            }
            return false;
        }

        public bool TryWriteModel<T>(T model)
            where T : IMessageModelWriteable
        {
            if (model == null)
                return false;

            return model.TryWrite(this);
        }

        public bool TryWriteModelCollection<T>(IReadOnlyCollection<T> collection, MessageModelCountType countType = MessageModelCountType.Byte)
           where T : IMessageModelWriteable
        {
            if (!this.TryWriteModelCount(collection.Count, countType))
                return false;

            foreach (var obj in collection)
            {
                if (!this.TryWriteModel(obj))
                    return false;
            }
            return true;
        }

        private bool TryWriteModelCount(int modelCount, MessageModelCountType countType)
        {
            switch (countType)
            {
                case MessageModelCountType.Byte:
                    return this.TryWrite((byte)modelCount);

                case MessageModelCountType.Short:
                    return this.TryWrite((short)modelCount);

                case MessageModelCountType.Int:
                    return this.TryWrite(modelCount);
            }
            return false;
        }

        public bool TryWriteModelEnumeration<T>(IEnumerable<T> enumerable)
            where T : IMessageModelWriteable
        {
            //const byte ENUMERABLE_BEGIN = 0;
            const byte ENUMERABLE_NEXT = 1;
            const byte ENUMERABLE_END = 2;

            //if (!this.TryWrite(ENUMERABLE_BEGIN))
            //    return false;

            foreach (var model in enumerable)
            {
                if (!this.TryWrite(ENUMERABLE_NEXT))
                    return false;

                if (!this.TryWriteModel(model))
                    return false;
            }
            if (!this.TryWrite(ENUMERABLE_END))
                return false;

            return true;
        }

        #endregion Write

        #region IDisposeable

        public bool Disposed { get; private set; }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this.Disposed)
            {
                if (disposing)
                {
                    // Free other state (managed objects).
                    _owner.Dispose();
                }
                // Free your own state (unmanaged objects).
                // Set large fields to null.

                this.Disposed = true;
            }
        }

        // Use C# destructor syntax for finalization code.
        ~Message()
        {
            Debug.Fail($"{nameof(Message)} {this.ID} was collected by GC. Make sure you properly dispose!");
            this.Dispose(false);
        }

        #endregion IDisposeable
    }
}