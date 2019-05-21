using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Phoenix.Framework.Collections;
using Phoenix.Framework.Network.SecurityAPI;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Network msg encoder dispatching calls to old
    /// SSA methods.
    /// </summary>
    public class LegacyNetMsgEncoder : INetMsgEncoder
    {
        private readonly LegacySecurity _security;


        /// <inheritdoc />
        public LegacyNetMsgEncoder(LegacySecurity security) =>
            _security = security;

        /// <inheritdoc />
        public void Encode(INetMsg msg) =>
            _security.Send(msg as NetMsg);

        /// <inheritdoc />
        public IBinaryStream GetOutgoingBuffer()
        {
            IBinaryStream stream = new BinaryStream();
            List<KeyValuePair<TransferBuffer, NetMsg>> msgBufferPairs = _security.TransferOutgoing();
            if (msgBufferPairs != null)
            {
                foreach (var msgBufferPair in msgBufferPairs)
                {
                    var memory = new ReadOnlyMemory<byte>(
                        msgBufferPair.Key.Buffer,
                        msgBufferPair.Key.Offset,
                        msgBufferPair.Key.Size);
                    stream.WriteArray<byte>(memory);
                }
            }


            //We may want to move this to msg processor, because seeking to 0 offset makes
            //it impossible to meter remain bytes that were not read (msg incompletely used thing).
            stream.SwitchMode(BinaryStreamMode.Read);
            stream.Seek(0, SeekOrigin.Begin);

            return stream;
        }
    }
}
