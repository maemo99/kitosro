using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Buffers;

namespace Phoenix.Framework.Collections
{
    /// <summary>
    /// The circular buffer interface.
    /// </summary>
    public interface ICircularBuffer<T> : IDisposable
    {
        /// <summary>
        /// Gets the flag indicating if the buffer is fully populated.
        /// </summary>
        bool IsPopulated { get; }

        /// <summary>
        /// Gets count of items in circular buffer (can obviously be lower than capacity).
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Adds value to the buffer, oldest element gets removed of capacity is reached.
        /// </summary>
        /// <param name="item"></param>
        void Push(T item);

        /// <summary>
        /// Resets the buffer.
        /// </summary>
        void Reset();

        /// <summary>
        /// Gets the snapshot of 
        /// </summary>
        /// <returns>Array of elements.</returns>
        T[] GetSnapshot();
    }
}
