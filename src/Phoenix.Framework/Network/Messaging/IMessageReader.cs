using System;
using System.Collections.Generic;

namespace Phoenix.Framework.Network.Messaging
{
    public interface IMessageReader
    {
        bool TryRead<T>(out T value) where T : unmanaged;

        bool TryRead<T>(in Span<T> values) where T : unmanaged;

        bool TryRead(out DateTime value);

        bool TryRead(out string value);

        bool TryRead(out string value, System.Text.Encoding encoding);

        bool TryRead(out string value, ushort length);

        bool TryRead(out string value, ushort length, System.Text.Encoding encoding);

        bool TryReadModel<T>(out T model)
            where T : IMessageModelReadable, new();

        bool TryReadModelCollection<T>(ICollection<T> collection, MessageModelCountType countType = MessageModelCountType.Byte)
            where T : IMessageModelReadable, new();

        bool TryReadModelEnumeration<T>(ICollection<T> collection)
            where T : IMessageModelReadable, new();
    }
}