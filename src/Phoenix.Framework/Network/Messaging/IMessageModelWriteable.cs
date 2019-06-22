namespace Phoenix.Framework.Network.Messaging
{
    public interface IMessageModelWriteable
    {
        bool TryWrite(IMessageWriter writer);
    }
}