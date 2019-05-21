using Phoenix.Framework.Network;
using Phoenix.Framework.Network.SecurityAPI;
using System.Net.Sockets;
using System.Threading;

namespace Phoenix.ServerSample1.Network
{
    /// <summary>
    /// Sample session manager implementation.
    /// </summary>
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

            int sessionId = Interlocked.Increment(ref _lastSessionId);

            if (sessionId == int.MaxValue)
                sessionId = 0;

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
