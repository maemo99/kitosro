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

        #region Constructors

        public SampleSessionManager()
        {
            
        }

        #endregion

        public override INetSession CreateSession(INetService service, Socket socket)
        {
            var security = new LegacySecurity();
            security.GenerateSecurity(true, true, true);

            var msgDecoder = new LegacyNetMsgDecoder(security);
            var msgEncoder = new LegacyNetMsgEncoder(security);

            int sessionId = this.IDGenerator.Generate();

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
