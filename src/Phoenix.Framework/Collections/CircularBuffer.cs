using System;
using System.Collections.Concurrent;

namespace Phoenix.Framework.Collections
{
    /// <summary>
    /// Simple circular buffer implementation.
    /// If the capacity is reached oldest element gets removed.
    /// </summary>
    public class CircularBuffer<T> : ICircularBuffer<T>
    {
        #region Buffer actions queued for execution during snapshot operation

        /// <summary>
        /// The circular buffer action type.
        /// </summary>
        private enum BufferActionType
        {
            /// <summary>
            /// Push object to the buffer.
            /// </summary>
            PushObject,

            /// <summary>
            /// Reset the buffer.
            /// </summary>
            Reset,
        }

        /// <summary>
        /// The buffer action class, used for scheduling during taking snapshot.
        /// </summary>
        private class BufferAction
        {
            /// <summary>
            /// The buffer action type.
            /// </summary>
            public BufferActionType ActionType { get; private set; }

            /// <summary>
            /// The object.
            /// </summary>
            public T Obj { get; private set; }

            /// <summary>
            /// Initializes a new instance of <see cref="BufferAction"/>.
            /// </summary>
            /// <param name="actionType">The action type.</param>
            public BufferAction(BufferActionType actionType)
            {
                if (actionType == BufferActionType.PushObject)
                    throw new ArgumentException("You must use overloaded constructor which accepts object as argument.");

                this.ActionType = actionType;
            }

            /// <summary>
            /// Initializes a new instance of <see cref="BufferAction"/>.
            /// </summary>
            /// <param name="actionType">The action type.</param>
            /// <param name="obj">The object.</param>
            public BufferAction(BufferActionType actionType, T obj)
            {
                if (actionType == BufferActionType.Reset)
                    throw new ArgumentException("You must use overloaded constructor which does not accept object as argument.");

                this.ActionType = actionType;
                this.Obj = obj;
            }

            /// <summary>
            /// Prevents initialization of <see cref="BufferAction"/> instance.
            /// </summary>
            private BufferAction()
            {
            }
        }

        #endregion Buffer actions queued for execution during snapshot operation

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="CircularBuffer{T}"/>.
        /// </summary>
        /// <param name="capacity">The maximum buffer capacity.</param>
        public CircularBuffer(int capacity)
        {
            _queue = new ConcurrentQueue<T>();
            _capacity = capacity;
            _actionQueue = new ConcurrentQueue<BufferAction>();
        }

        /// <summary>
        /// Prevents initialization of a new instance of <see cref="CircularBuffer{T}"/>.
        /// </summary>
        private CircularBuffer()
        {
        }

        #endregion Constructors

        #region ICircularBuffer

        private int _capacity;
        private ConcurrentQueue<T> _queue;
        private ConcurrentQueue<BufferAction> _actionQueue;
        private bool _isDisposed;
        private volatile bool _isTakingSnapshot;

        /// <summary>
        /// Gets the flag indicating if the buffer is fully populated.
        /// </summary>
        public bool IsPopulated => _queue.Count == _capacity;

        /// <summary>
        /// Gets count of items in circular buffer (can obviously be lower than capacity).
        /// </summary>
        public int Count => _queue.Count;

        /// <summary>
        /// Adds value to the buffer, oldest element gets removed of capacity is reached.
        /// </summary>
        /// <param name="item"></param>
        public void Push(T item)
        {
            if (_isTakingSnapshot)
            {
                _actionQueue.Enqueue(
                    new BufferAction(BufferActionType.PushObject, item)
                    );
                return;
            }

            if (this.IsPopulated)
                _queue.TryDequeue(out _);
            _queue.Enqueue(item);
        }

        /// <summary>
        /// Resets the buffer.
        /// </summary>
        public void Reset()
        {
            if (_isTakingSnapshot)
            {
                _actionQueue.Enqueue(
                    new BufferAction(BufferActionType.Reset)
                    );
                return;
            }

            while (_queue.TryDequeue(out _)) ;
        }

        /// <summary>
        /// Gets the snapshot of the buffer.
        /// </summary>
        /// <returns>The array of items.</returns>
        public T[] GetSnapshot()
        {
            _isTakingSnapshot = true;

            T[] result = new T[this.Count];

            int index = 0;
            foreach (var item in _queue)
                result[index++] = item;

            _isTakingSnapshot = false;

            foreach (var action in _actionQueue)
            {
                switch (action.ActionType)
                {
                    case BufferActionType.PushObject:
                        this.Push(action.Obj);
                        break;

                    case BufferActionType.Reset:
                        this.Reset();
                        break;
                }
            }

            while (_actionQueue.TryDequeue(out _)) ;

            return result;
        }

        #endregion ICircularBuffer

        #region IDisposable

        /// <summary>
        /// The <see cref="IDisposable.Dispose"/> implementation.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// The <see cref="IDisposable.Dispose"/> implementation. This is here because we may want to have
        /// a unmanaged implementation of circular buffer in future.
        /// </summary>
        /// <param name="disposing">The disposal flag.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed)
                return;

            if (disposing)
            {
            }

            _isDisposed = true;
        }

        #endregion IDisposable
    }
}