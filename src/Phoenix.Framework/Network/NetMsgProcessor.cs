using NLog;
using Phoenix.Framework.Threading;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Packet processor.
    /// </summary>
    public class NetMsgProcessor : INetMsgProcessor
    {
        private readonly ICollection<NetMsgProcessorWorkItem> _workers;
        private readonly WorkQueue<NetMsgHandlerWorkItem> _processingQueue;
        private readonly INetService _service;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly TimeSpan _handlerExecutionTimeout;
        private readonly int _workItemCountPerTask;
        private readonly bool _autoFlushOutgoing;
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        #region IPacketProcessor

        /// <inheritdoc />
        public int ProcessingQueueSize => _processingQueue.Count;


        #endregion

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgProcessor"/>.
        /// </summary>
        /// <param name="service">The network service.</param>
        /// <param name="handlerExecutionTimeout">The handler execution timeout.</param>
        /// <param name="workItemCountPerTask">The work item count to obtain per worker task iteration.</param>
        /// <param name="autoFlushOutgoing">The flag indicating whether outgoing data will be forcebly
        /// flushed right away.</param>
        public NetMsgProcessor(
            INetService service,
            int handlerExecutionTimeout,
            int workItemCountPerTask,
            bool autoFlushOutgoing)
        {
            _service = service;
            _workers = new List<NetMsgProcessorWorkItem>();
            _processingQueue = new WorkQueue<NetMsgHandlerWorkItem>();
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
                var workItem = new NetMsgProcessorWorkItem(async () =>
                {
                    while (!_cancellationTokenSource.IsCancellationRequested)
                    {
                        //Should improve performance a bit since we wont call GetWork if
                        //there are no work items in queue.
                        if (_processingQueue.Count > 0)
                        {
                            //Get work
                            ConcurrentQueue<NetMsgHandlerWorkItem> packetWorkItems =
                                _processingQueue.GetWork(_workItemCountPerTask);

                            //Run work.
                            while (packetWorkItems.TryDequeue(out NetMsgHandlerWorkItem item))
                                await item.Run().ConfigureAwait(continueOnCapturedContext: false);
                        }

                        await Task.Delay(10, _cancellationTokenSource.Token).
                            ConfigureAwait(continueOnCapturedContext: false);
                    }
                });

                _workers.Add(workItem);
                workItem.Run();
            }
        }

        /// <inheritdoc />
        public void EnqueueForProcessing(INetSession session, INetMsg msg)
        {
            INetMsgHandler handler = _service.MsgManager.GetHandler(msg.MsgID);

            //TODO: Async or not, should be configurable.
            var workItem = new NetMsgHandlerWorkItem(_handlerExecutionTimeout,
                () =>
                {
                    //TODO: Log handler execution failure.
                    bool success = handler.Execute(_service, session, msg);
                    if (!success)
                    {
                        Logger.Error(
                            "Exec fail [Dir {0}] [AppID {1}] [Op {2}] [Encrypted {3}] [Massive {4}] [Len {5}]",
                            msg.MsgID.Direction, msg.MsgID.AppID, msg.MsgID.Operation,
                            msg.Encrypted, msg.Massive,
                            msg.Length);

                        //Drop connection
                        _service.SessionManager.TerminateSession(session);
                    }
                    else
                    {
                        Logger.Debug(
                            "Exec [Dir {0}] [AppID {1}] [Op {2}] [Encrypted {3}] [Massive {4}] [Len {5}]",
                            msg.MsgID.Direction, msg.MsgID.AppID, msg.MsgID.Operation,
                            msg.Encrypted, msg.Massive,
                            msg.Length);
                    }

                    //Flush enforcement if you are not willing to flush data manually @ each packet handler.
                    //Enabling this is good for debugging, but may be not so good performance wise.
                    if(_autoFlushOutgoing)
                        session.FlushOutgoingMsgs();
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
