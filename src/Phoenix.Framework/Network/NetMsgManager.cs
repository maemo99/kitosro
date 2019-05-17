using System.Collections.Generic;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The net msg manager.
    /// </summary>
    public class NetMsgManager : INetMsgManager
    {
        #region Private & static

        private readonly IDictionary<NetMsgID, INetMsgHandler> _msgHandlerMap;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgManager"/>.
        /// </summary>
        public NetMsgManager()
        {
            _msgHandlerMap = new Dictionary<NetMsgID, INetMsgHandler>();
        }

        #endregion

        #region INetMsgManager


        /// <inheritdoc />
        public INetMsgHandler DefaultHandler { get; set; }

        /// <inheritdoc />
        public INetMsgHandler GetHandler(NetMsgID msgID)
        {
            bool gotHandler = _msgHandlerMap.TryGetValue(msgID, out INetMsgHandler handler);
            return (gotHandler) ? handler : this.DefaultHandler;
        }

        /// <inheritdoc />
        public void RegisterHandler(NetMsgID msgID, INetMsgHandler handler) =>
            _msgHandlerMap[msgID] = handler;

        #endregion
    }
}
