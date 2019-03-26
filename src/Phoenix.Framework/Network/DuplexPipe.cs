using System.Buffers;
using System.IO.Pipelines;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// Simple duplex pipe for network connection etc.
    /// </summary>
    public class DuplexPipe : IDuplexPipe
    {
        /// <summary>
        /// Gets the receive pipe.
        /// </summary>
        public Pipe ReceivePipe { get; private set; }

        /// <summary>
        /// Gets the send pipe.
        /// </summary>
        public Pipe SendPipe { get; private set; }

        /// <summary>
        /// Gets the input pipe reader.
        /// </summary>
        public PipeReader Input => this.ReceivePipe.Reader;

        /// <summary>
        /// Gets the output pipe reader.
        /// </summary>
        public PipeWriter Output => this.SendPipe.Writer;

        /// <summary>
        /// Initializes a new instance of <see cref="DuplexPipe"/>.
        /// </summary>
        /// <param name="pool"></param>
        public DuplexPipe(MemoryPool<byte> pool)
        {
            this.SendPipe = new Pipe(new PipeOptions(pool));
            this.ReceivePipe = new Pipe(new PipeOptions(pool));
        }
    }
}
