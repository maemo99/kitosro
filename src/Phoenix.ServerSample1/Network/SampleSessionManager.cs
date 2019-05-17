using Phoenix.Framework.Network;
using Phoenix.Framework.Network.SecurityAPI;
using System.Net.Sockets;

namespace Phoenix.ServerSample1.Network
{
    class SampleSessionManager : NetSessionManager
    {
        #region Private properties & statics

        private volatile uint _lastSessionId;

        #endregion

        #region Constructors

        public SampleSessionManager()
        {
            _lastSessionId = 0;
        }

        #endregion

        public override INetSession CreateSession(INetService service, Socket socket)
        {
            var security = new LegacySecurity();
            security.GenerateSecurity(true, true, true);

            var msgDecoder = new LegacyNetMsgDecoder(security);
            var msgEncoder = new LegacyNetMsgEncoder(security);

            //NOTE: This should be fine, don't think we want to randomize this.
            uint sessionId = ++_lastSessionId;

            var session = new SampleSession(
                service,
                msgDecoder,
                msgEncoder,
                sessionId,
                socket);

            return session;
        }
    }
}
