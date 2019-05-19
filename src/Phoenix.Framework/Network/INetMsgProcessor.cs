namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for net msg processor.
    /// </summary>
    public interface INetMsgProcessor
    {
        /// <summary>
        /// Gets the count of items pending for processing in the work queue.
        /// </summary>
        int ProcessingQueueSize { get; }

        /// <summary>
        /// Creates the msg processing workers.
        /// </summary>
        /// <param name="count">The count of workers.</param>
        void CreateProcessingTasks(int count);

        /// <summary>
        /// Queues a network msg for processing.
        /// </summary>
        /// <param name="session">The session.</param>
        /// <param name="packet">The packet.</param>
        void EnqueueForProcessing(INetSession session, INetMsg packet);

        /// <summary>
        /// Clears the processing queue.
        /// </summary>
        void ClearProcessingQueue();

        /// <summary>
        /// Aborts all pending work and terminates the msg processor.
        /// </summary>
        void Terminate();
    }
}
