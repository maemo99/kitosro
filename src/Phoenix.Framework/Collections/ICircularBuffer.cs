using System;
using System.Collections.Generic;

namespace Phoenix.Framework.Collections
{
    /// <summary>
    /// The circular buffer interface.
    /// </summary>
    public interface ICircularBuffer<T> : IEnumerable<T>, IDisposable
    {
        /// <summary>
        /// Gets the flag indicating if the buffer is fully populated.
        /// </summary>
        bool IsPopulated { get; }

        /// <summary>
        /// Adds value to the buffer, oldest element gets removed of capacity is reached.
        /// </summary>
        /// <param name="item"></param>
        void Push(T item);

        /// <summary>
        /// Resets the buffer.
        /// </summary>
        void Reset();
    }
}
