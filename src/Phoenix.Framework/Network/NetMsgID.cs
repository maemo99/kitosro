using System;

namespace Phoenix.Framework.Network
{
    /// <summary>
    /// The network message direction.
    /// </summary>
    [Flags]
    public enum NetMsgDirection : byte
    {
        /// <summary>
        /// The message has no direction.
        /// </summary>
        NoDir = 0,

        /// <summary>
        /// The message is a request.
        /// </summary>
        Req = 1,

        /// <summary>
        /// The message is a reply.
        /// </summary>
        Ack = 2,

        /// <summary>
        /// The message can be both
        /// </summary>
        Any = Req | Ack
    }

    /// <summary>
    /// The network message application ID.
    /// </summary>
    public enum NetMsgAppID : byte
    {
        /// <summary>
        /// Daxters note: Used by SMC - Shard communication.
        /// </summary>
        None = 0,

        /// <summary>
        /// The app is net engine (actually I could only see handshake protocol related
        /// packets here, need to check).
        /// </summary>
        NetEngine = 1,

        /// <summary>
        /// The server framework.
        /// </summary>
        Framework = 2,

        /// <summary>
        /// Ingame.
        /// </summary>
        Game = 3
    }


    /// <summary>
    /// The network message identifier.
    /// </summary>
    public sealed class NetMsgID : IEquatable<NetMsgID>
    {
        #region Bit positions and masks

        //FROM LSB TO MSB BOTTOM UP
        private const int DirectionOffset = (AppIdOffset + AppIdSize), DirectionSize = 2;
        private const ushort DirectionMask = ((1 << DirectionSize) - 1) << DirectionOffset;

        private const int AppIdOffset = (OperationOffset + OperationSize), AppIdSize = 2;
        private const ushort AppIdMask = ((1 << AppIdSize) - 1) << AppIdOffset;

        private const int OperationOffset = 0, OperationSize = 12;
        private const ushort OperationMask = ((1 << OperationSize) - 1) << OperationOffset;


        #endregion

        /// <summary>
        /// The "opcode" in normal understanding (like 0xA102).
        /// </summary>
        public ushort Value { get; private set; }

        /// <summary>
        /// Gets or sets the message direction.
        /// </summary>
        public NetMsgDirection Direction
        {
            get => (NetMsgDirection)((this.Value & DirectionMask) >> DirectionOffset);
            set => this.Value = (ushort)((this.Value & ~DirectionMask) | ((Convert.ToByte(value) << DirectionOffset) & DirectionMask));
        }

        /// <summary>
        /// Gets or sets the message application identity.
        /// </summary>
        public NetMsgAppID AppID
        {
            get => (NetMsgAppID)((this.Value & AppIdMask) >> AppIdOffset);
            set => this.Value = (ushort)((this.Value & ~AppIdMask) | ((Convert.ToByte(value) << AppIdOffset) & AppIdMask));
        }

        /// <summary>
        /// User-defined operation id.
        /// </summary>
        public ushort Operation
        {
            get => Convert.ToUInt16((this.Value & OperationMask) >> OperationOffset);
            set => this.Value = (ushort)((this.Value & ~OperationMask) | ((value << OperationOffset) & OperationMask));
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgID"/>.
        /// </summary>
        /// <param name="direction">The message direction.</param>
        /// <param name="appID">The application identifier.</param>
        /// <param name="operation">The operation id.</param>
        public NetMsgID(NetMsgDirection direction, NetMsgAppID appID, ushort operation)
        {
            this.Value = ushort.MinValue;
            this.Direction = direction;
            this.AppID = appID;
            this.Operation = operation;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="NetMsgID"/>.
        /// </summary>
        /// <param name="value">The value.</param>
        public NetMsgID(ushort value) => this.Value = value;

        #region IEqutable

        /// <summary>
        /// Checks whether two net msg ids are equal.
        /// </summary>
        /// <param name="lhs">The first object (this).</param>
        /// <param name="rhs">The second object.</param>
        /// <returns>True if equal, otherwise false.</returns>
        public static bool operator ==(NetMsgID lhs, NetMsgID rhs) => lhs.Equals(rhs);

        /// <summary>
        /// Checks whether two net msg ids are equal.
        /// </summary>
        /// <param name="lhs">The first object (this) object.</param>
        /// <param name="rhs">The second object.</param>
        /// <returns></returns>
        public static bool operator !=(NetMsgID lhs, NetMsgID rhs) => !(lhs == rhs);

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is NetMsgID id && this.Equals(id);

        /// <inheritdoc />
        public bool Equals(NetMsgID other) => this.Value == other.Value;

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(this.Value);

        #endregion
    }
}
