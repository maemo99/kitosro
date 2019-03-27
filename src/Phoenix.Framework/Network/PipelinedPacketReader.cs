using Phoenix.Framework.Collections;
using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.IO.Pipelines;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The packet pipe reader.
    /// </summary>
    public class PipelinedPacketReader
    {
        #region Private & static

        private ConcurrentQueue<BinaryStream> _dataStreams;
        private CancellationTokenSource _cancellationTokenSource;
        private UInt16 _packetDataSize;
        private bool _isPacketDataSizeReceived;

        //Temporal data stream (also contains the data size prefix).
        private BinaryStream _tmpDataStream;

        #endregion

        /// <summary>
        /// Gets the packets from temporal streams.
        /// </summary>
        /// <returns>A collection of packets.</returns>
        public ICollection<PacketStream> GetPackets()
        {
            ICollection<PacketStream> packets = new List<PacketStream>();

            while(_dataStreams.TryDequeue(out BinaryStream rawStream))
            {
                //Dispose once consumed.
                using (rawStream)
                {
                    UInt16 dataLength = rawStream.Read<UInt16>();
                    if (dataLength != (rawStream.Length - sizeof(UInt16)))
                    {
                        //WTF? Size mismatch.
                        break;
                    }

                    UInt16 opcode = rawStream.Read<UInt16>();
                    UInt16 securityBytes = rawStream.Read<UInt16>();

                    var packetStream = new PacketStream(opcode);
                    ICollection<byte> packetBody = rawStream.Read<byte>(
                        (int)(rawStream.Length - rawStream.Offset)
                        );

                    //The actual packet body.
                    packetStream.Write<byte>(packetBody as List<byte>, 0, packetBody.Count);
                    packetStream.PrepareForReading();

                    packets.Add(packetStream);
                }
            }

            return packets;
        }

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="PipelinedPacketReader"/>.
        /// </summary>
        public PipelinedPacketReader()
        {
            _dataStreams = new ConcurrentQueue<BinaryStream>();
            _packetDataSize = 0;
            _isPacketDataSizeReceived = false;
            _tmpDataStream = new BinaryStream();
            _cancellationTokenSource = new CancellationTokenSource();
        }

        #endregion

        #region PacketPipeReader

        private async Task DecodeRawStreams(ReadOnlySequence<byte> buffer, PipeReader pipeReader)
        {
            long remainRead = buffer.Length;
            SequencePosition bufferEnd = buffer.End;

            do
            {
                if (!_isPacketDataSizeReceived)
                {
                    ReadOnlySequence<byte> sizeBuffer = buffer.Slice(buffer.Start, sizeof(UInt16));
                    _packetDataSize = BitConverter.ToUInt16(sizeBuffer.ToArray(), 0);
                    _isPacketDataSizeReceived = true;
                }

                //2 bytes data length prefix
                //count of bytes that need to be still received from the pipe... 
                //may be done in multiple IO ops.
                long expectedRemainStreamBytes = (_packetDataSize + sizeof(UInt16)) - _tmpDataStream.Length;

                //Write the buffer content to our temporal stream if packet is not fully received yet.
                if (_tmpDataStream.Length != (_packetDataSize + sizeof(UInt16)))
                {
                    if (buffer.Length >= expectedRemainStreamBytes)
                    {
                        ReadOnlySequence<byte> chunk = 
                            buffer.Slice(buffer.Start, expectedRemainStreamBytes);

                        _tmpDataStream.Write<byte>(chunk.ToArray());
                        remainRead -= expectedRemainStreamBytes;
                    }
                    else
                    {
                        _tmpDataStream.Write<byte>(buffer.ToArray());
                        remainRead -= buffer.Length;
                    }
                }

                //The temporal stream was completely received.
                //We need to check the full stream size, including the data prefix (2 bytes).
                if (_tmpDataStream.Length == (_packetDataSize + sizeof(UInt16)))
                {
                    _tmpDataStream.PrepareForReading();
                    _dataStreams.Enqueue(_tmpDataStream);

                    if(remainRead != 0)
                        buffer = buffer.Slice(expectedRemainStreamBytes, remainRead);

                    //Prepare to decode next packet
                    _tmpDataStream = new BinaryStream();
                    _isPacketDataSizeReceived = false;
                }

            } while (remainRead > 0 && !_cancellationTokenSource.IsCancellationRequested);

            pipeReader.AdvanceTo(bufferEnd);
        }

        public async Task ReadPipeAsync(Pipe recvPipe)
        {
            while(!_cancellationTokenSource.IsCancellationRequested)
            {
                ReadResult result = await recvPipe.Reader.ReadAsync().
                    ConfigureAwait(continueOnCapturedContext: false);

                ReadOnlySequence<byte> buffer = result.Buffer;
                Console.WriteLine($"[PacketPipeReader] - reading {result.Buffer.Length} bytes from the pipe");

                await DecodeRawStreams(buffer, recvPipe.Reader).
                    ConfigureAwait(continueOnCapturedContext: false);

                var packets = this.GetPackets();

                foreach(var packet in packets)
                {
                    Console.WriteLine("Opcode: {0:X}", packet.Opcode);
                }

                if (result.IsCompleted)
                    break;
            }
            recvPipe.Reader.Complete();
        }

        public void Terminate() => _cancellationTokenSource.Cancel();

        #endregion
    }
}
