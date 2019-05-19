using Phoenix.Framework.Network;
using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Threading.Tasks;
using NLog;

namespace Phoenix.ServerSample1.Network
{
    class SampleSession : NetSession
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public SampleSession(
            INetService service,
            INetMsgDecoder msgDecoder,
            INetMsgEncoder msgEncoder,
            int id,
            Socket socket) : 
            base(service, msgDecoder, msgEncoder, id, socket)
        {
            //Assign the event handlers.
            base.Connection.DataReceived += this.OnNetworkConnectionDataReceived;
            this.Connection.Terminated += this.OnNetworkConnectionTerminated;
        }

        public override Task<bool> Run()
        {
            //Initiate the handshake seq.
            var handshake = this.MsgEncoder.GetOutgoingBuffer();
            var handshakeBytes = handshake.ReadArray<byte>(handshake.Length);

            this.Connection.SendData(handshakeBytes, false);
            this.Connection.FlushOutgoing();

            //Start receiving data from the client socket.
            base.Connection.StartReceivingData();

            return Task.FromResult<bool>(true);
        }


        /// <inheritdoc />
        public override void Terminate(NetSessionTerminateCaller caller)
        {
            base.Terminate(caller);
            if (caller == NetSessionTerminateCaller.SessionManager)
            {
                //Cleanup etc
                Logger.Debug("Terminated (session mgr).");
            }
        }


        /// <summary>
        /// Fired once there is data received from the network connection.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="data">The data.</param>
        private void OnNetworkConnectionDataReceived(INetConnection sender, ReadOnlyMemory<byte> data)
        {
            this.MsgDecoder.Decode(data);

            ConcurrentQueue<INetMsg> incoming = this.MsgDecoder.GetMsgs();
            //Console.WriteLine("SampleSession queued {0} msgs for handling.", incoming.Count);

            while (incoming.TryDequeue(out INetMsg msg))
                this.Service.MsgProcessor.EnqueueForProcessing(this, msg);
        }

        /// <summary>
        /// Fired once the network connection was forcibly terminated by the
        /// <see cref="INetConnection"/>.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private void OnNetworkConnectionTerminated(INetConnection sender, ConnectionTerminatedEventArgs e) =>
            this.Terminate(NetSessionTerminateCaller.NetworkConnection);
    }
}
