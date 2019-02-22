using System;

namespace Phoenix.Framework.Database
{
    /// <summary>
    /// The event args for <see cref="AsyncQueryCompletedEventHandler"/> delegate.
    /// </summary>
    public class AsyncQueryCompletedEventArgs : EventArgs
    {
        /// <summary>
        /// Gets or sets the value indicating how long it took to execute the query.
        /// </summary>
        public TimeSpan ExecutionTime { get; private set; }

        /// <summary>
        /// Initializes a new instance of <see cref="AsyncQueryCompletedEventArgs"/>.
        /// </summary>
        /// <param name="executionTime"></param>
        public AsyncQueryCompletedEventArgs(TimeSpan executionTime)
        {
            this.ExecutionTime = executionTime;
        }

        /// <summary>
        /// Prevents initialization of a new instance of <see cref="AsyncQueryCompletedEventArgs"/> without
        /// proper arguments supplied in constructor.
        /// </summary>
        private AsyncQueryCompletedEventArgs()
        {

        }
    }

    /// <summary>
    /// The async db query completion event handler.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args. See <see cref="AsyncQueryCompletedEventArgs"/>.</param>
    public delegate void AsyncQueryCompletedEventHandler(IAsyncQuery sender, AsyncQueryCompletedEventArgs e);

    /// <summary>
    /// The asynchronous database query interface.
    /// </summary>
    public interface IAsyncQuery : IDisposable
    {
        /// <summary>
        /// Gets the value indicating if the query is completed.
        /// </summary>
        bool IsCompleted { get; }

        /// <summary>
        /// Fired once the query execution is completed.
        /// </summary>
        event AsyncQueryCompletedEventHandler Completed;
    }
}
