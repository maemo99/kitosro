using Phoenix.Framework.Network;
using Phoenix.Framework.Network.SecurityAPI;
using System.Net.Sockets;
using System.Threading;

namespace Phoenix.ServerSample1.Network
{
    class SampleSessionManager : NetSessionManager
    {
        #region Private properties & statics

        private int _lastSessionId;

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
            Interlocked.Increment(ref _lastSessionId);

            var session = new SampleSession(
                service,
                msgDecoder,
                msgEncoder,
                _lastSessionId,
                socket);

            return session;
        }
    }
}
