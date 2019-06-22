using System;

namespace Phoenix.Framework.Network.Messaging
{
    public interface IMessage : IMessageReader, IMessageWriter, IDisposable, ICloneable
    {
        MessageID ID { get; set; }

        Message Clone();
    }
}