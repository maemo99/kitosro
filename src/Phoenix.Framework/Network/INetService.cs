namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for network service.
    /// </summary>
    public interface INetService
    {
        /// <summary>
        /// Configures the network service. Not done through constructor
        /// because some interfaces/class like <see cref="INetMsgProcessor"/> require
        /// INetService being passed as constructor argument.
        /// </summary>
        /// <param name="sessionManager">The session manager.</param>
        /// <param name="msgManager">The net msg manager.</param>
        /// <param name="msgProcessor">The msg processor.</param>
        void Configure(
            INetSessionManager sessionManager,
            INetMsgManager msgManager,
            INetMsgProcessor msgProcessor);


        /// <summary>
        /// Gets the session manager instance.
        /// </summary> 
        INetSessionManager SessionManager { get; }

        /// <summary>
        /// Gets the packet manager instance.
        /// </summary>
        INetMsgManager MsgManager { get; }

        /// <summary>
        /// Gets the packet processor instance.
        /// </summary>
        INetMsgProcessor MsgProcessor { get; }

        /// <summary>
        /// Starts the network service.
        /// </summary>
        /// <returns>The service startup result.</returns>
        bool Run();
    }
}
