namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for network msg manager.
    /// </summary>
    public interface INetMsgManager
    {
        /// <summary>
        /// Gets the packet handler.
        /// </summary>
        /// <param name="msgID">The message identifier.</param>
        /// <returns>The msg handler.</returns>
        INetMsgHandler GetHandler(NetMsgID msgID);

        /// <summary>
        /// Registers a packet handler.
        /// </summary>
        /// <param name="msgID">The message identifier.</param>
        /// <param name="handler">The handler.</param>
        void RegisterHandler(NetMsgID msgID, INetMsgHandler handler);
    }
}
