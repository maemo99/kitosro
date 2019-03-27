using Phoenix.Framework.Collections;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    public class PipelinedPacketWriter
    {
        private CancellationTokenSource _cancellationTokenSource;
        private ConcurrentQueue<BinaryStream> _outgoingBuffers;
        private ConcurrentQueue<PacketStream> _packetQueue;
        private Pipe _pipe;

        public PipelinedPacketWriter(Pipe pipe, CancellationTokenSource cancellationTokenSource)
        {
            _pipe = pipe;
            _cancellationTokenSource = cancellationTokenSource;

            _packetQueue = new ConcurrentQueue<PacketStream>();
            _outgoingBuffers = new ConcurrentQueue<BinaryStream>();
        }


        /// <summary>
        /// Enqueues packet for encoding.
        /// </summary>
        /// <param name="packet">The packet instance.</param>
        public void EnqueuePacket(PacketStream packet) => 
            _packetQueue.Enqueue(packet);

        /// <summary>
        /// Convert packets to raw binary streams.
        /// </summary>
        private Task EncodePacketsAsync()
        {
            const int HeaderSizeWithoutLengthPrefix = 4;

            while(_packetQueue.TryDequeue(out PacketStream packet))
            {
                using (packet)
                {
                    var rawStream = new BinaryStream();
                    //+ header size (without the length prefix itself).
                    UInt16 packetDataLength = (UInt16)(packet.Length + HeaderSizeWithoutLengthPrefix);

                    rawStream.Write<UInt16>(packetDataLength);
                    rawStream.Write<UInt16>(packet.Opcode);
                    rawStream.Write<UInt16>(0x0000);

                    ICollection<byte> body = packet.Read<byte>(packet.Length);
                    rawStream.Write<byte>(body as List<byte>, 0, body.Count);
                    rawStream.PrepareForReading();

                    _outgoingBuffers.Enqueue(rawStream);
                }
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// Encodes the packets and fills the send pipe.
        /// </summary>
        /// <returns></returns>
        public async Task FillOutgoingDataPipeAsync()
        {
            await Task.Run(() => this.EncodePacketsAsync(), _cancellationTokenSource.Token).
                ConfigureAwait(false);

            while(_outgoingBuffers.TryDequeue(out BinaryStream buffer))
            {
                Memory<byte> memory = _pipe.Writer.GetMemory(buffer.Length);
                var data = (buffer.Read<byte>(buffer.Length) as List<byte>);

                for (int i = 0; i < data.Count; i++)
                    memory.Span[i] = data[i];

                using (buffer)
                {
                    Memory<byte> slice = memory.Slice(0, buffer.Length);
                    FlushResult result = await _pipe.Writer.WriteAsync(slice, _cancellationTokenSource.Token).
                        ConfigureAwait(false);

                    Console.WriteLine("[PipelinedPacketWriter] Filled the outgoing pipe with buffer of {0} bytes",
                        buffer.Length);

                    if (result.IsCompleted)
                        break;
                }
            }

            await _pipe.Writer.FlushAsync(_cancellationTokenSource.Token).
                ConfigureAwait(false);
        }
    }
}
