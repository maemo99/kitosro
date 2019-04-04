using Phoenix.Framework.Collections;
using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;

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
        private Pipe _pipe;

        //Temporal data stream (also contains the data size prefix).
        private BinaryStream _tmpDataStream;

        #endregion


        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="PipelinedPacketReader"/>.
        /// </summary>
        /// <param name="pipe">The pipe.</param>
        /// <param name="cancellationTokenSource">The cancellation token.</param>
        public PipelinedPacketReader(Pipe pipe, CancellationTokenSource cancellationTokenSource)
        {
            _pipe = pipe;
            _cancellationTokenSource = cancellationTokenSource;

            _dataStreams = new ConcurrentQueue<BinaryStream>();
            _packetDataSize = 0;
            _isPacketDataSizeReceived = false;
            _tmpDataStream = new BinaryStream();
        }

        #endregion

        #region PacketPipeReader

        private async Task DecodeRawStreamsAsync(ReadOnlySequence<byte> buffer)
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

            _pipe.Reader.AdvanceTo(bufferEnd);
        }

        /// <summary>
        /// Gets the packets from temporal streams.
        /// </summary>
        /// <returns>Task, collection of packets.</returns>
        public async Task<ICollection<PacketStream>> GetPacketsAsync()
        {
            ICollection<PacketStream> packets = new List<PacketStream>();
            const int MinimumPacketDataSize = 4;

            while (_dataStreams.TryDequeue(out BinaryStream rawStream))
            {
                //Dispose once consumed.
                using (rawStream)
                {
                    UInt16 dataLength = rawStream.Read<UInt16>();

                    if(dataLength < MinimumPacketDataSize)
                        throw new InvalidOperationException("Minimum packet data size is 4 bytes (opcode/security).");

                    if (dataLength != (rawStream.Length - sizeof(UInt16)))
                        throw new InvalidOperationException("Invalid packet data length");

                    UInt16 opcode = rawStream.Read<UInt16>();
                    UInt16 securityBytes = rawStream.Read<UInt16>();

                    var packetStream = new PacketStream(opcode);

                    ICollection<byte> packetBody =
                        rawStream.Read<byte>(rawStream.Length - rawStream.Offset);

                    //The actual packet body.
                    packetStream.Write<byte>(packetBody as List<byte>, 0, packetBody.Count);
                    packetStream.PrepareForReading();

                    packets.Add(packetStream);
                }
            }

            return packets;
        }

        public async Task StartDecodingPacketsAsync()
        {
            while(!_cancellationTokenSource.IsCancellationRequested)
            {
                ReadResult result = await _pipe.Reader.ReadAsync().
                    ConfigureAwait(continueOnCapturedContext: false);

                ReadOnlySequence<byte> buffer = result.Buffer;
                //Console.WriteLine($"[PacketPipeReader] - reading {result.Buffer.Length} bytes from the pipe");

                //Has data...
                if (buffer.Length > 0)
                {
                    await DecodeRawStreamsAsync(buffer).
                        ConfigureAwait(continueOnCapturedContext: false);
                }

                if (result.IsCompleted)
                    break;
            }
            _pipe.Reader.Complete();
        }

        #endregion
    }
}
