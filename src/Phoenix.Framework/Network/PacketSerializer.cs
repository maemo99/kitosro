using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Phoenix.Framework.Network
{
    class PacketSerializerWorkItem
    {
        public ReadOnlyMemory<byte> Memory { get; private set; }
    }

    /// <summary>
    /// The network packet serializer class.
    /// TODO: Implement custom tasks @ Phoenix.Framework.Threading
    /// </summary>
    public class PacketSerializer
    {
        private ConcurrentQueue<PacketStream> _packetQueue;
        private ConcurrentQueue<PacketSerializerWorkItem> _workQueue;
        private Task _serializeWorker;
        private int _threadCount;
        private bool _processWork;

        public PacketSerializer()
        {
            _packetQueue = new ConcurrentQueue<PacketStream>();
            _workQueue = new ConcurrentQueue<PacketSerializerWorkItem>();
        }

        public void EnqueueForSerialization(ReadOnlyMemory<byte> data)
        {

        }


    }
}
