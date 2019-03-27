using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO.Pipelines;
using System.Buffers;
using System.Collections.Concurrent;

namespace Phoenix.Framework.Network
{
    public class PipelinedPacketWriter
    {
        private CancellationTokenSource _cancellationTokenSource;
        private ConcurrentQueue<PacketStream> _packetQueue;

        public PipelinedPacketWriter()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            _packetQueue = new ConcurrentQueue<PacketStream>();
        }

        public void EnqueuePacket(PacketStream packet) => 
            _packetQueue.Enqueue(packet);

        public async Task WritePipeAsync(Pipe sendPipe)
        {
            Memory<byte> memory = sendPipe.Writer.GetMemory(512);
            while(_packetQueue.TryDequeue(out PacketStream packet))
            {
                using (packet)
                {   

                }
            }

            /*
            while (!_cancellationTokenSource.IsCancellationRequested)
            {
                //sendPipe.Writer.WriteAsync()
                //await sendPipe.Writer.WriteAsync
                /*
                ReadResult result = await sendPipe.Reader.ReadAsync().
                    ConfigureAwait(continueOnCapturedContext: false);

                ReadOnlySequence<byte> buffer = result.Buffer;
                Console.WriteLine($"[PacketPipeReader] - reading {result.Buffer.Length} bytes from the pipe");

                await DecodeRawStreams(buffer, recvPipe.Reader).
                    ConfigureAwait(continueOnCapturedContext: false);

                var packets = this.GetPackets();

                foreach (var packet in packets)
                {
                    Console.WriteLine("Opcode: {0:X}", packet.Opcode);
                }

                if (result.IsCompleted)
                    break;

            }
            sendPipe.Writer.Complete();
            */
        }
    }
}
