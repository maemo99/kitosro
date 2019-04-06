using Phoenix.Framework.Collections;

using System.Collections.Concurrent;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Pipelined packet writer.
    /// </summary>
    public class PipelinedPacketWriter
    {
        private ConcurrentQueue<PacketStream> _packetQueue;
        private Pipe _pipe;
        private CancellationTokenSource _cancellationTokenSource;

        /// <summary>
        /// Initializes a new instance of <see cref="PipelinedPacketWriter"/>.
        /// </summary>
        /// <param name="pipe">The send pipe.</param>
        /// <param name="cancellationTokenSource">The cancellation token source.</param>
        public PipelinedPacketWriter(Pipe pipe, CancellationTokenSource cancellationTokenSource)
        {
            _pipe = pipe;
            _cancellationTokenSource = cancellationTokenSource;
            _packetQueue = new ConcurrentQueue<PacketStream>();
        }

        /// <summary>
        /// Enqueues packet for encoding.
        /// </summary>
        /// <param name="packet">The packet instance.</param>
        public void EnqueuePacket(PacketStream packet)
        {
            packet.SwitchMode(BinaryStreamMode.Read);
            _packetQueue.Enqueue(packet);
        }

        /// <summary>
        /// Serializes queued packets into raw buffers.
        /// </summary>
        /// <returns></returns>
        private ConcurrentQueue<BinaryStream> SerializePackets(CancellationTokenSource cancellationToken = default)
        {
            const int HeaderSizeWithoutLengthPrefix = 4;
            ConcurrentQueue<BinaryStream> result = new ConcurrentQueue<BinaryStream>();

            while (_packetQueue.TryDequeue(out PacketStream packet))
            {
                using (packet)
                {
                    var rawStream = new BinaryStream();
                    //+ header size (without the length prefix itself).
                    ushort packetDataLength = (ushort)(packet.Length + HeaderSizeWithoutLengthPrefix);

                    rawStream.Write(packetDataLength);
                    rawStream.Write(packet.Opcode);
                    rawStream.Write(default(ushort));

                    var packetData = packet.ReadArray<byte>(packet.Length);
                    rawStream.WriteArray(packetData);
                    rawStream.SwitchMode(BinaryStreamMode.Read);

                    result.Enqueue(rawStream);
                }
            }
            return result;
        }

        /// <summary>
        /// Serializes enqueued packets into raw buffers & writes them to the sender pipe.
        /// </summary>
        /// <returns></returns>
        public async Task FillOutgoingDataPipeAsync()
        {
            ConcurrentQueue<BinaryStream> buffers =
                await Task.Run(() => this.SerializePackets(), _cancellationTokenSource.Token).
                ConfigureAwait(false);

            while (buffers.TryDequeue(out BinaryStream buffer))
            {
                using (buffer)
                {
                    var memory = _pipe.Writer.GetMemory(buffer.Length);
                    var memorySlice = memory.Slice(0, buffer.Length);

                    buffer.ReadArray(memorySlice);

                    FlushResult result = await _pipe.Writer.WriteAsync(memorySlice, _cancellationTokenSource.Token)
                        .ConfigureAwait(false);

                    if (result.IsCompleted)
                        break;
                }
            }

            await _pipe.Writer.FlushAsync(_cancellationTokenSource.Token)
                .ConfigureAwait(false);
        }
    }
}