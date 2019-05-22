using System;
using System.Threading;
using System.Threading.Tasks;

namespace Phoenix.Framework.Threading
{
    /// <summary>
    /// Work item base class.
    /// TODO: Maybe, make work item restartable.
    /// TODO: Add arg etc for the worker. Maybe Func{Task}
    /// NOTE: TimedOut being fired means that work was terminated
    /// by the work item itself.
    /// </summary>
    public abstract class WorkItem : IWorkItem
    {
        #region Private & static

        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly Action _workMethod;
        private readonly Task _task;
        private Task _timeoutPollTask;

        private const int TimeoutPollIntervalMs = 100;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of <see cref="WorkItem"/>.
        /// </summary>
        /// <param name="executionTimeout">The timeout after <see cref="TimedOut"/> will be
        /// fired if the execution took too long.</param>
        /// <param name="workMethod">The method that runs the actual work.</param>
        protected WorkItem(TimeSpan executionTimeout, Action workMethod)
        {
            _cancellationTokenSource = new CancellationTokenSource();
            _workMethod = workMethod;
            _task = null;
            _timeoutPollTask = null;
            this.ExecutionTimeout = executionTimeout;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="WorkItem"/>.
        /// </summary>
        protected WorkItem(Action workMethod)
        {
            _workMethod = workMethod;
            _cancellationTokenSource = new CancellationTokenSource();
            _task = null;
            _timeoutPollTask = null;

            //No timeout or managed by the work manager.
            this.ExecutionTimeout = TimeSpan.MaxValue;
        }

        #endregion

        #region IWorkItem

        /// <inheritdoc />
        public DateTime ExecutionStartTime { get; private set; }

        /// <inheritdoc />
        public DateTime ExecutionEndTime { get; private set; }

        /// <inheritdoc />
        public TimeSpan ExecutionTimeout { get; private set; }

        /// <inheritdoc />
        public event WorkItemExecutionTimedOutEventHandler TimedOut = (s, e) => { };

        /// <inheritdoc />
        public event WorkItemExecutionCompletedEventHandler Completed = (s, e) => { };

        /// <inheritdoc />
        public Task Run()
        {
            if(_task != null)
                throw new InvalidOperationException("Task for this work item was already created.");

            this.ExecutionStartTime = DateTime.UtcNow;

            //Prepare the timeout poller if necessary.
            if (this.ExecutionTimeout != TimeSpan.MaxValue)
            {
                _timeoutPollTask = Task.Run(async () =>
                {
                    while (!_cancellationTokenSource.IsCancellationRequested)
                    {
                        var elapsed = (DateTime.UtcNow - this.ExecutionStartTime);
                        if (elapsed > this.ExecutionTimeout)
                        {
                            this.Abort();
                            this.TimedOut?.Invoke(this, null);
                            break;
                        }

                        await Task.Delay(TimeoutPollIntervalMs, _cancellationTokenSource.Token).
                            ConfigureAwait(continueOnCapturedContext: false);
                    }
                }, _cancellationTokenSource.Token);
                _timeoutPollTask.ConfigureAwait(continueOnCapturedContext: false);
            }
            
            //Can be awaited by the caller.
            var task = Task.Run(() =>
            {
                //Perform work.
                _workMethod();
                this.ExecutionEndTime = DateTime.UtcNow;
                this.Completed?.Invoke(this, null);

            }, _cancellationTokenSource.Token);
            task.ConfigureAwait(continueOnCapturedContext: false);

            return task;
        }

        /// <inheritdoc />
        public void Abort()
        {
            _cancellationTokenSource.Cancel();
            this.ExecutionEndTime = DateTime.UtcNow;
        }

        #endregion
    }
}
