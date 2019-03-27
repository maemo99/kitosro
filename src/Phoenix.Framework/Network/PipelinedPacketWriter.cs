using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO.Pipelines;
using System.Buffers;
using System.Collections.Concurrent;
using Phoenix.Framework.Collections;

namespace Phoenix.Framework.Network
{
    public class PipelinedPacketWriter
    {
        private CancellationTokenSource _cancellationTokenSource;
        private ConcurrentQueue<BinaryStream> _outgoingBuffers;
        private ConcurrentQueue<PacketStream> _packetQueue;

        public PipelinedPacketWriter()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            _packetQueue = new ConcurrentQueue<PacketStream>();
            _outgoingBuffers = new ConcurrentQueue<BinaryStream>();
        }

        public void EnqueuePacket(PacketStream packet) => 
            _packetQueue.Enqueue(packet);

        private void EncodePackets()
        {
            while(_packetQueue.TryDequeue(out PacketStream packet))
            {
                using (packet)
                {
                    var rawStream = new BinaryStream();
                    //+ header size (without the length prefix itself).
                    UInt16 packetDataLength = (UInt16)(packet.Length + 4);

                    rawStream.Write<UInt16>(packetDataLength);
                    rawStream.Write<UInt16>(packet.Opcode);
                    rawStream.Write<UInt16>(0x00, 0x00);

                    ICollection<byte> body = packet.Read<byte>((int)packet.Length);
                    rawStream.Write<byte>(body as List<byte>, 0, body.Count);
                    rawStream.PrepareForReading();

                    _outgoingBuffers.Enqueue(rawStream);
                }
            }
        }

        public async Task FillOutgoingDataPipe(Pipe sendPipe)
        {
            //Calculate total size of all packets
            this.EncodePackets();

            while(_outgoingBuffers.TryDequeue(out BinaryStream buffer))
            {
                Memory<byte> memory = sendPipe.Writer.GetMemory((int)buffer.Length);
                var data = buffer.Read<byte>((int)buffer.Length) as List<byte>;

                for (int i = 0; i < data.Count; i++)
                    memory.Span[i] = data[i];

                using (buffer)
                {
                    FlushResult result = await sendPipe.Writer.WriteAsync(memory, _cancellationTokenSource.Token).
                        ConfigureAwait(false);

                    Console.WriteLine("filled the outgoing pipe with buffer of {0} bytes", buffer.Length);
                    if (result.IsCompleted)
                        break;
                }
            }
        }
    }
}
