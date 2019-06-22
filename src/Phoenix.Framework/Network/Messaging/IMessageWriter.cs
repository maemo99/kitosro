using System;
using System.Collections.Generic;
using System.Text;

namespace Phoenix.Framework.Network.Messaging
{
    public interface IMessageWriter
    {
        bool TryWrite<T>(T value) where T : unmanaged;

        bool TryWrite<T>(ref T value) where T : unmanaged;

        bool TryWrite(DateTime value);

        bool TryWrite(string value);

        bool TryWrite(string value, Encoding encoding);

        bool TryWrite<T>(in ReadOnlySpan<T> values) where T : unmanaged;

        bool TryWriteModel<T>(T model) where T : IMessageModelWriteable;

        bool TryWriteModelCollection<T>(IReadOnlyCollection<T> collection, MessageModelCountType counterType = MessageModelCountType.Byte)
            where T : IMessageModelWriteable;

        bool TryWriteModelEnumeration<T>(IEnumerable<T> enumerable)
            where T : IMessageModelWriteable;
    }
}