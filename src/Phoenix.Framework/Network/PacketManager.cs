using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The packet manager.
    /// </summary>
    public class PacketManager : IPacketManager
    {
        #region Private & static

        private readonly IPacketHandler _defaultHandler;
        private readonly IDictionary<ushort, IPacketHandler> _handlers;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="PacketManager"/>.
        /// </summary>
        public PacketManager(IPacketHandler defaultHandler)
        {
            _defaultHandler = defaultHandler;
            _handlers = new Dictionary<ushort, IPacketHandler>();
        }

        #endregion

        #region IPacketManager

        /// <inheritdoc />
        public IPacketHandler GetHandler(ushort opcode)
        {
            var handler = _handlers.FirstOrDefault(item => item.Key == opcode).Value;
            if (handler != null)
                return handler;
            return _defaultHandler;
        }

        /// <inheritdoc />
        public void RegisterHandler(ushort opcode, IPacketHandler handler) =>
            _handlers.Add(opcode, handler);

        #endregion
    }
}
