using System.Collections.Concurrent;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// Work queue implementation using ConcurrentQueue.
    /// </summary>
    /// <typeparam name="TWorkItem">The type of work items.</typeparam>
    public class WorkQueue<TWorkItem> : IWorkQueue<TWorkItem>
        where TWorkItem : IWorkItem
    { 
        #region Private & static

        private readonly ConcurrentQueue<TWorkItem> _queue;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="WorkQueue{TWorkItem}"/>.
        /// </summary>
        public WorkQueue()
        {
            _queue = new ConcurrentQueue<TWorkItem>();
        }

        #endregion

        #region IWorkQueue

        /// <inheritdoc />
        public int Count => _queue.Count;

        /// <inheritdoc />
        public void AddWork(TWorkItem workItem) => _queue.Enqueue(workItem);

        /// <inheritdoc />
        public ConcurrentQueue<TWorkItem> GetWork(int maxWorkItemCount)
        {
            var result = new ConcurrentQueue<TWorkItem>();
            int takenWorkCount = 0;
            while (_queue.TryDequeue(out TWorkItem workItem) && takenWorkCount < maxWorkItemCount)
            {
                result.Enqueue(workItem);
                ++takenWorkCount;
            }

            return result;
        }

        /// <inheritdoc />
        public void Clear() => _queue.Clear();


        #endregion
    }
}
