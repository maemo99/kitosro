using System.Collections.Generic;
using System.Linq;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The message handler definition.
    /// </summary>
    public struct NetMsgHandlerDefinition
    {
        /// <summary>
        /// Gets the message identifier.
        /// </summary>
        public NetMsgID MsgID { get; private set; }

        /// <summary>
        /// Gets the message handler.
        /// </summary>
        public INetMsgHandler MsgHandler { get; private set; }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgHandlerDefinition"/>.
        /// </summary>
        /// <param name="msgID">The message identifier.</param>
        /// <param name="msgHandler">The message handler.</param>
        public NetMsgHandlerDefinition(NetMsgID msgID, INetMsgHandler msgHandler)
        {
            this.MsgID = msgID;
            this.MsgHandler = msgHandler;
        }

    }
    /// <summary>
    /// The net msg manager.
    /// </summary>
    public class NetMsgManager : INetMsgManager
    {
        #region Private & static

        private readonly INetMsgHandler _defaultHandler;
        private readonly List<NetMsgHandlerDefinition> _handlers;
        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgManager"/>.
        /// </summary>
        public NetMsgManager(INetMsgHandler defaultHandler)
        {
            _defaultHandler = defaultHandler;
            _handlers = new List<NetMsgHandlerDefinition>();
        }

        #endregion

        #region INetMsgManager

        /// <inheritdoc />
        public INetMsgHandler GetHandler(NetMsgID msgID)
        {
            INetMsgHandler handler = _handlers.FirstOrDefault(item =>
                item.MsgID == msgID).MsgHandler;

            return handler ?? _defaultHandler;
        }

        /// <inheritdoc />
        public void RegisterHandler(NetMsgID msgID, INetMsgHandler handler) =>
            _handlers.Add(
                new NetMsgHandlerDefinition(msgID, handler)
                );

        #endregion
    }
}
