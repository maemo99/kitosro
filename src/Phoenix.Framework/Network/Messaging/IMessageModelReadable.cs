namespace Phoenix.Framework.Network.Messaging
{
    public interface IMessageModelReadable
    {
        bool TryRead(IMessageReader reader);
    }
}