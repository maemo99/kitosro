using System;

namespace Phoenix.Framework.Collections
{
    /// <summary>
    /// The binary stream mode.
    /// </summary>
    public enum BinaryStreamMode
    {
        /// <summary>
        /// Stream is is read-only mode.
        /// </summary>
        Read,

        /// <summary>
        /// Stream is in write-only mode.
        /// </summary>
        Write
    }

    /// <summary>
    /// The binary stream interface. By default the stream is in write mode (once created).
    /// </summary>
    public interface IBinaryStream : IDisposable
    {
        /// <summary>
        /// Gets the stream mode.
        /// </summary>
        BinaryStreamMode Mode { get; }

        /// <summary>
        /// Gets the current stream length.
        /// </summary>
        int Length { get; }

        /// <summary>
        /// Gets the current stream offset (position).
        /// </summary>
        int Offset { get; }

        /// <summary>
        /// Switches the stream mode.
        /// </summary>
        /// <param name="mode">The new mode.</param>
        void SwitchMode(BinaryStreamMode mode);

        /// <summary>
        /// Seeks the stream to given offset.
        /// </summary>
        /// <param name="offset">The offset.</param>
        void Seek(int offset);

        /// <summary>
        /// Reads an value from the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <returns>The value.</returns>
        T Read<T>();

        /// <summary>
        /// Reads an array of items of given type.
        /// </summary>
        /// <typeparam name="T">The type of array.</typeparam>
        /// <param name="count">The count of items.</param>
        /// <returns>The array.</returns>
        T[] ReadArray<T>(int count);

        /// <summary>
        /// Writes an value to the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <param name="value">The value.</param>
        void Write<T>(T value);

        /// <summary>
        /// Writes an array of items to the stream.
        /// </summary>
        /// <typeparam name="T">The type of array.</typeparam>
        /// <param name="arr">The array.</param>
        /// <param name="offset">The starting offset.</param>
        /// <param name="count">The count of items.</param>
        void WriteArray<T>(T[] arr, int offset, int count);

        /// <summary>
        /// Reads an enumeration from the stream.
        /// </summary>
        /// <typeparam name="TEnum">The type of enum.</typeparam>
        /// <returns>The enum.</returns>
        TEnum ReadEnum<TEnum>() where
            TEnum : IComparable, IFormattable, IConvertible;

        /// <summary>
        /// Writes an enumeration to the stream.
        /// </summary>
        /// <typeparam name="TEnum">The type of enum.</typeparam>
        /// <param name="enum">The enum.</param>
        void WriteEnum<TEnum>(TEnum @enum) where
            TEnum : IComparable, IFormattable, IConvertible;
    }
}
