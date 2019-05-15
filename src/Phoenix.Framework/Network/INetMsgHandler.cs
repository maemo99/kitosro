namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for packet handler.
    /// </summary>
    public interface INetMsgHandler
    {
        /// <summary>
        /// Executes the handler.
        /// </summary>
        /// <param name="service">The network service.</param>
        /// <param name="session">The session.</param>
        /// <param name="msg">The net msg.</param>
        /// <returns></returns>
        bool Execute(INetService service, INetSession session, INetMsg msg);
    }
}
