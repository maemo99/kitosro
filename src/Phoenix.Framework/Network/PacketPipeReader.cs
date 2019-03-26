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
        private ConcurrentQueue<BinaryStream> _dataStreams;
        private byte[] _sizeBuffer;
        private UInt16 _packetDataSize;
        private bool _packetDataSizeReceived;
        private BinaryStream _tmpDataStream;
        

        

        public PacketPipeReader()
        {
            _dataStreams = new ConcurrentQueue<BinaryStream>();
            _sizeBuffer = new byte[2];
            _packetDataSize = 0;
            _packetDataSizeReceived = false;
            _tmpDataStream = new BinaryStream();
        }

        private async Task DecodePackets(ReadOnlySequence<byte> buffer)
        {
            if(!_packetDataSizeReceived)
            {
                buffer.Slice(buffer.Start, 2).CopyTo(_sizeBuffer);
                _packetDataSize = BitConverter.ToUInt16(_sizeBuffer, 0);
                _packetDataSizeReceived = true;
            }

            if(_tmpDataStream.Length != _packetDataSize)
            {
                byte[] tmp = new byte[buffer.Length - 2];
                buffer.Slice(2, buffer.Length - 2).CopyTo(tmp);
                _tmpDataStream.Write<byte>(tmp);
            }

            //Packet is completely received...
            if(_tmpDataStream.Length == _packetDataSize)
            {
                _dataStreams.Enqueue(_tmpDataStream);

                //Prepare to decode next packet
                _tmpDataStream = new BinaryStream();
                _packetDataSizeReceived = false;
            }
        }

        public async Task ReadPacketPipeAsync(Pipe recvPipe)
        {
            while(true)
            {
                ReadResult result = await recvPipe.Reader.ReadAsync();
                ReadOnlySequence<byte> buffer = result.Buffer;
                Console.WriteLine($"[PacketPipeReader] - reading {result.Buffer.Length} bytes from the pipe");

                await DecodePackets(buffer);
                Console.WriteLine("Pending: {0}", _dataStreams.Count);

                recvPipe.Reader.AdvanceTo(buffer.End);

                if (result.IsCompleted)
                    break;
            }
            recvPipe.Reader.Complete();
        }
    }
}
