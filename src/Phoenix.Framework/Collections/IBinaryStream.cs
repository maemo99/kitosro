using System;
using System.IO;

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
        /// Gets the remaining byts in the current stream.
        /// </summary>
        int Remaining { get; }

        /// <summary>
        /// Switches the stream mode.
        /// </summary>
        /// <param name="newMode">The new mode.</param>
        void SwitchMode(BinaryStreamMode newMode);

        /// <summary>
        /// Seeks the stream to given offset.
        /// </summary>
        /// <param name="offset">The offset.</param>
        /// <param name="seekOrigin">The seekOrigin.</param>
        void Seek(int offset, SeekOrigin seekOrigin = SeekOrigin.Begin);

        /// <summary>
        /// Reads an value from the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <returns>The value.</returns>
        T Read<T>()
            where T : unmanaged;

        /// <summary>
        /// Reads an array of items of given type.
        /// </summary>
        /// <typeparam name="T">The type of array.</typeparam>
        /// <param name="count">The count of items.</param>
        /// <returns>The array.</returns>
        T[] ReadArray<T>(int count)
            where T : unmanaged;

        /// <summary>
        /// Reads <see cref="Memory{T}"/> from the stream.
        /// </summary>
        /// <typeparam name="T">Type of the array.</typeparam>
        /// <param name="destination">destination of the items</param>
        void ReadArray<T>(in Memory<T> destination)
            where T : unmanaged;

        /// <summary>
        /// Reads <see cref="Span{T}"/> from the stream.
        /// </summary>
        /// <typeparam name="T">Type of the array.</typeparam>
        /// <param name="destination">destination of the items</param>
        void ReadArray<T>(in Span<T> destination)
            where T : unmanaged;

        /// <summary>
        /// Writes a value to the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <param name="value">The value.</param>
        void Write<T>(T value)
            where T : unmanaged;

        /// <summary>
        /// Writes a value to the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <param name="value">The value.</param>
        void Write<T>(ref T value)
            where T : unmanaged;

        /// <summary>
        /// Writes an array of items to the stream.
        /// </summary>
        /// <typeparam name="T">The type of array.</typeparam>
        /// <param name="values">The array.</param>
        void WriteArray<T>(in T[] values)
            where T : unmanaged;

        /// <summary>
        /// Writes an array of items to the stream.
        /// </summary>
        /// <typeparam name="T">The type of array.</typeparam>
        /// <param name="values">The array.</param>
        /// <param name="offset">The starting offset.</param>
        /// <param name="count">The count of items.</param>
        void WriteArray<T>(in T[] values, int offset, int count)
            where T : unmanaged;

        /// <summary>
        /// Writes an array of items to the stream.
        /// </summary>
        /// <typeparam name="T">Type of array.</typeparam>
        /// <param name="source">Span with items</param>
        void WriteArray<T>(in ReadOnlySpan<T> source)
            where T : unmanaged;

        /// <summary>
        /// Writes an array of items to the stream.
        /// </summary>
        /// <typeparam name="T">Type of array.</typeparam>
        /// <param name="source">Memory with items</param>
        void WriteArray<T>(in ReadOnlyMemory<T> source)
            where T : unmanaged;
    }
}