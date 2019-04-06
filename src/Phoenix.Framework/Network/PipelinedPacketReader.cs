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
        private ushort _packetDataSize;
        private bool _isPacketDataSizeReceived;
        private Pipe _pipe;

        //Temporal data stream (also contains the data size prefix).
        private BinaryStream _tmpDataStream;

        #endregion Private & static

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

        #endregion Constructors

        #region PacketPipeReader

        private async Task DecodeRawStreamsAsync(ReadOnlySequence<byte> buffer)
        {
            long remainRead = buffer.Length;
            SequencePosition bufferEnd = buffer.End;

            do
            {
                if (!_isPacketDataSizeReceived)
                {
                    ReadOnlySequence<byte> sizeBuffer = buffer.Slice(buffer.Start, sizeof(ushort));

                    // TODO: Avoid allocation from ToArray()
                    //SetDataSizeFromSequence(sizeBuffer, ref _packetDataSize);
                    _packetDataSize = BitConverter.ToUInt16(sizeBuffer.ToArray(), 0);

                    _isPacketDataSizeReceived = true;
                }

                //2 bytes data length prefix
                //count of bytes that need to be still received from the pipe...
                //may be done in multiple IO ops.
                long expectedRemainStreamBytes = (_packetDataSize + sizeof(ushort)) - _tmpDataStream.Length;

                //Write the buffer content to our temporal stream if packet is not fully received yet.
                if (_tmpDataStream.Length != (_packetDataSize + sizeof(ushort)))
                {
                    // I hope I didn't break anything, but this is now allocation free.
                    ReadOnlySequence<byte> chunk = buffer;
                    if (buffer.Length >= expectedRemainStreamBytes)
                        chunk = buffer.Slice(buffer.Start, expectedRemainStreamBytes);

                    // write all segements in chunk to stream
                    var segmentPosition = chunk.Start;
                    while (chunk.TryGet(ref segmentPosition, out ReadOnlyMemory<byte> segmentMemory, true))
                        _tmpDataStream.WriteArray(segmentMemory);

                    remainRead -= chunk.Length;
                }

                //The temporal stream was completely received.
                //We need to check the full stream size, including the data prefix (2 bytes).
                if (_tmpDataStream.Length == (_packetDataSize + sizeof(ushort)))
                {
                    _tmpDataStream.PrepareForReading();
                    _dataStreams.Enqueue(_tmpDataStream);

                    if (remainRead != 0)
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
                    var dataLength = rawStream.Read<ushort>();
                    if (dataLength < MinimumPacketDataSize)
                        throw new InvalidOperationException("Minimum packet data size is 4 bytes (opcode/security).");

                    if (dataLength != (rawStream.Length - sizeof(ushort)))
                        throw new InvalidOperationException("Invalid packet data length");

                    var opcode = rawStream.Read<ushort>();
                    var securityBytes = rawStream.Read<ushort>();
                    var data = rawStream.ReadArray<byte>(dataLength);

                    var packetStream = new PacketStream(opcode);
                    packetStream.WriteArray(data);
                    packetStream.PrepareForReading();

                    packets.Add(packetStream);
                }
            }

            return packets;
        }

        public async Task StartDecodingPacketsAsync()
        {
            while (!_cancellationTokenSource.IsCancellationRequested)
            {
                ReadResult result = await _pipe.Reader.ReadAsync().
                    ConfigureAwait(false);

                ReadOnlySequence<byte> buffer = result.Buffer;
                //Console.WriteLine($"[PacketPipeReader] - reading {result.Buffer.Length} bytes from the pipe");

                //Has data...
                if (buffer.Length > 0)
                {
                    await DecodeRawStreamsAsync(buffer).
                        ConfigureAwait(false);
                }

                if (result.IsCompleted)
                    break;
            }
            _pipe.Reader.Complete();
        }

        #endregion PacketPipeReader
    }
}