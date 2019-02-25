using System;
using System.Buffers;
using System.Collections.Generic;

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
    /// The binary stream interface.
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
        long Length { get; }

        /// <summary>
        /// Gets the current stream offset (position).
        /// </summary>
        long Offset { get; }

        /// <summary>
        /// Reads an value from the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <returns>The value.</returns>
        T Read<T>();

        /// <summary>
        /// Reads an collection if items of given type.
        /// </summary>
        /// <typeparam name="T">The type of items.</typeparam>
        /// <param name="count">The count of items.</param>
        /// <returns>The collection.</returns>
        ICollection<T> Read<T>(int count);

        /// <summary>
        /// Writes value to the stream.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <param name="value">The value.</param>
        void Write<T>(params T[] value);

        /// <summary>
        /// Writes items to the stream.
        /// </summary>
        /// <typeparam name="T">The type of items.</typeparam>
        /// <param name="offset">The starting offset.</param>
        /// <param name="count">The count of items.</param>
        /// <param name="items">The items.</param>
        void Write<T>(long offset, long count, params T[] items);

        /// <summary>
        /// Writes an collection (list) of items to the stream. 
        /// </summary>
        /// <typeparam name="T">The type of items.</typeparam>
        /// <param name="items">The list of items.</param>
        /// <param name="offset">The starting offset.</param>
        /// <param name="count">The count of items.</param>
        void Write<T>(List<T> items, int offset, int count);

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
