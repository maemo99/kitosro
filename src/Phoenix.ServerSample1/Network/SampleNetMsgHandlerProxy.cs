using Phoenix.Framework.Network;

namespace Phoenix.ServerSample1.Network
{
    /// <summary>
    /// Using this proxy class to avoid generics which may be nightmare.
    /// </summary>
    abstract class SampleNetMsgHandlerProxy : INetMsgHandler
    {
        /// <summary>
        /// Proxy to the abstract method implemented by the child class.
        /// </summary>
        /// <param name="service">The network service.</param>
        /// <param name="session">The session.</param>
        /// <param name="msg">The net msg.</param>
        /// <returns>True if handling succeeded, otherwise false.</returns>
        public bool Execute(INetService service, INetSession session, INetMsg msg)
            => this.Execute(service as SampleNetService, session as SampleSession, msg);

        /// <summary>
        /// Proxy target, implement this in your handler classes.
        /// </summary>
        /// <param name="service">The network service.</param>
        /// <param name="session">The session.</param>
        /// <param name="msg">The net msg.</param>
        /// <returns></returns>
        public abstract bool Execute(SampleNetService service, SampleSession session, INetMsg msg);
    }
}
