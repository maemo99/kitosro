using Phoenix.Framework.Network.SecurityAPI;
using System;
using System.Collections.Concurrent;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Network msg decoder dispatching calls to old
    /// SSA methods.
    /// </summary>
    public class LegacyNetMsgDecoder : INetMsgDecoder
    {
        private readonly LegacySecurity _security;

        /// <inheritdoc />
        public LegacyNetMsgDecoder(LegacySecurity security) =>
            _security = security;


        /// <inheritdoc />
        public void Decode(ReadOnlyMemory<byte> data)
        {
            byte[] bytes = data.ToArray();
            _security.Recv(bytes, 0, bytes.Length);
        }

        /// <inheritdoc />
        public ConcurrentQueue<INetMsg> GetMsgs()
        {
            var result = new ConcurrentQueue<INetMsg>();
            var msgs = _security.TransferIncoming();

            if (msgs != null)
            {
                foreach (INetMsg msg in msgs)
                    result.Enqueue(msg);
            }

            return result;
        }
    }
}
