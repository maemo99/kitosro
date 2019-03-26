using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Pipelines;
using System.Buffers;
using Phoenix.Framework.Threading;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Collections.Concurrent;
using Phoenix.Framework.Collections;


namespace Phoenix.Framework.Network
{
    public class PacketPipeReader
    {
        private ConcurrentQueue<BinaryStream> _pendingStreams;

        public PacketPipeReader()
        {
            _pendingStreams = new ConcurrentQueue<BinaryStream>();
        }
        public async Task ReadPacketPipeAsync(Pipe recvPipe)
        {
            BinaryStream stream = new BinaryStream();
            byte[] headerBuffer = new byte[2];

            while(true)
            {
                ReadResult result = await recvPipe.Reader.ReadAsync();
                ReadOnlySequence<byte> buffer = result.Buffer;
                Console.WriteLine($"[PacketPipeReader] - reading {result.Buffer.Length} bytes from the pipe");

                if(buffer.Length >= 2)
                {

                }
                recvPipe.Reader.AdvanceTo(buffer.End);

                if (result.IsCompleted)
                    break;
            }
            recvPipe.Reader.Complete();
        }
    }
}
