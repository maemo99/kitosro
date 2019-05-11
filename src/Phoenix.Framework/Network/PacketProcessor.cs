using Phoenix.Framework.Threading;
using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Phoenix.Framework.Collections;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Packet processor.
    /// </summary>
    public class PacketProcessor : IPacketProcessor
    {
        private readonly ICollection<PacketProcessorWorkItem> _workers;
        private readonly WorkQueue<PacketHandlerWorkItem> _processingQueue;
        private readonly INetworkService _service;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly TimeSpan _handlerExecutionTimeout;
        private readonly int _workItemCountPerTask;
        private readonly bool _autoFlushOutgoing;
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        #region IPacketProcessor

        /// <inheritdoc />
        public IPacketDecoder PacketDecoder { get; private set; }

        /// <inheritdoc />
        public IPacketEncoder PacketEncoder { get; private set; }

        /// <inheritdoc />
        public int ProcessingQueueSize => _processingQueue.Count;


        #endregion

        /// <summary>
        /// Initializes a new instance of <see cref="PacketProcessor"/>.
        /// </summary>
        /// <param name="service">The network service.</param>
        /// <param name="handlerExecutionTimeout">The handler execution timeout.</param>
        /// <param name="workItemCountPerTask">The work item count to obtain per worker task iteration.</param>
        public PacketProcessor(
            INetworkService service,
            int handlerExecutionTimeout,
            int workItemCountPerTask,
            bool autoFlushOutgoing)
        {
            _service = service;
            _workers = new List<PacketProcessorWorkItem>();
            _processingQueue = new WorkQueue<PacketHandlerWorkItem>();
            _cancellationTokenSource = new CancellationTokenSource();
            _handlerExecutionTimeout = new TimeSpan(
                0, 0, 0, 0, handlerExecutionTimeout);

            _workItemCountPerTask = workItemCountPerTask;
            _autoFlushOutgoing = autoFlushOutgoing;
        }

        /// <inheritdoc />
        public void CreateProcessingTasks(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var workItem = new PacketProcessorWorkItem(async () =>
                {
                    while (!_cancellationTokenSource.IsCancellationRequested)
                    {
                        //Get work
                        ConcurrentQueue<PacketHandlerWorkItem> packetWorkItems =
                            _processingQueue.GetWork(_workItemCountPerTask);

                        //Run work.
                        while (packetWorkItems.TryDequeue(out PacketHandlerWorkItem item))
                            await item.Run();

                        await Task.Delay(10);
                    }
                });

                _workers.Add(workItem);
                workItem.Run();
            }
        }

        /// <inheritdoc />
        public void EnqueueForProcessing(INetworkSession session, IPacketStream packet)
        {
            IPacketHandler handler = _service.PacketManager.GetHandler(packet.Opcode);

            //TODO: Async or not, should be configurable.
            var workItem = new PacketHandlerWorkItem(_handlerExecutionTimeout,
                () =>
                {
                    //TODO: Log handler execution failure.
                    bool success = handler.Execute(_service, session, packet);
                    if (!success)
                    {
                        Console.WriteLine(
                            "Failed to execute handler for opcode 0x{0:X}, massive {1}, encrypted {2}, len {3}, remain {4}",
                            packet.Opcode, packet.Massive, packet.Encrypted,
                            packet.Length, (packet.Length - packet.Offset));

                        //Drop connection
                        _service.SessionManager.TerminateSession(session);
                    }
                    else
                    {
                        Console.WriteLine(
                            "Executed handler for opcode 0x{0:X}, massive {1}, encrypted {2}, len {3}, remain {4}",
                            packet.Opcode, packet.Massive, packet.Encrypted,
                            packet.Length, (packet.Length - packet.Offset));
                    }

                    //Flush enforcement if you are not willing to flush data manually @ each packet handler.
                    //Enabling this is good for debugging, but may be not so good performance wise.
                    if(_autoFlushOutgoing)
                        session.FlushOutgoingPackets();
            });

            _processingQueue.AddWork(workItem);
        }

        /// <inheritdoc />
        public void ClearProcessingQueue() => _processingQueue.Clear();

        /// <inheritdoc />
        public void Terminate()
        {
            this.ClearProcessingQueue();
            _cancellationTokenSource.Cancel();
        }
    }
}
