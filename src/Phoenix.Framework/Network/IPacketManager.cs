namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for packet manager.
    /// </summary>
    public interface IPacketManager
    {
        /// <summary>
        /// Gets the packet handler.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        /// <returns>The packet handler.</returns>
        IPacketHandler GetHandler(ushort opcode);

        /// <summary>
        /// Registers a packet handler.
        /// </summary>
        /// <param name="opcode">The opcode.</param>
        /// <param name="handler">The handler.</param>
        void RegisterHandler(ushort opcode, IPacketHandler handler);
    }
}
