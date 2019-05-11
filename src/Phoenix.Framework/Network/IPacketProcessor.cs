namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Interface for packet processor.
    /// </summary>
    public interface IPacketProcessor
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
        /// Queues a packet for processing.
        /// </summary>
        /// <param name="session">The session.</param>
        /// <param name="packet">The packet.</param>
        void EnqueueForProcessing(INetworkSession session, IPacketStream packet);

        /// <summary>
        /// Clears the processing queue.
        /// </summary>
        void ClearProcessingQueue();

        /// <summary>
        /// Aborts all pending work & terminates the packet processor.
        /// </summary>
        void Terminate();
    }
}
