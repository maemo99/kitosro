using System.Collections.Concurrent;

namespace Phoenix.Framework.Threading
{
     /// <summary>
     /// Interface for work queue.
     /// </summary>
     /// <typeparam name="TWorkItem">The worker item type.</typeparam>
    public interface IWorkQueue<TWorkItem> 
        where TWorkItem : IWorkItem
    {
        /// <summary>
        /// Gets the count of items in queue.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Adds an work item to the queue.
        /// </summary>
        /// <param name="workItem">The work item.</param>
        void AddWork(TWorkItem workItem);

        /// <summary>
        /// Gets work from the queue.
        /// </summary>
        /// <param name="maxWorkItemCount">The maximum count of work items to obtain from the queue.</param>
        /// <returns>The workitem queue.</returns>
        ConcurrentQueue<TWorkItem> GetWork(int maxWorkItemCount);

        /// <summary>
        /// Clears the queue.
        /// </summary>
        void Clear();
    }
}
