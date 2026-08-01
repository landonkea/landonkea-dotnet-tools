using System;
using System.Collections.Generic;
using System.Linq;

namespace Landonkea
{
    /// <summary>
    /// ArrayUtils — Array manipulation utilities.
    /// </summary>
    public static class ArrayUtils
    {
        /// <summary>
        /// Remove duplicate elements from an array, preserving the order of first occurrence.
        /// </summary>
        /// <remarks>
        /// Mechanism: delegates to LINQ's <see cref="Enumerable.Distinct{T}(IEnumerable{T})"/>,
        /// which uses <see cref="EqualityComparer{T}.Default"/> to compare elements. For reference
        /// types without a custom <c>Equals</c>/<c>GetHashCode</c> override this means duplicates
        /// are detected by reference identity, not by value.
        /// </remarks>
        /// <param name="arr">The input array</param>
        /// <returns>A new array with duplicates removed</returns>
        public static T[] Unique<T>(T[] arr)
        {
            return arr.Distinct().ToArray();
        }

        /// <summary>
        /// Chunk an array into smaller arrays of a given size.
        /// </summary>
        /// <remarks>
        /// Mechanism: walks the array in strides of <paramref name="size"/>, copying each slice
        /// out with <see cref="Array.Copy(Array, int, Array, int, int)"/>. The final chunk may be
        /// shorter than <paramref name="size"/> if the array length isn't an exact multiple — this
        /// is intentional (no padding) so callers never see spurious default-value elements.
        /// </remarks>
        /// <param name="arr">The input array</param>
        /// <param name="size">The size of each chunk. Must be greater than zero.</param>
        /// <returns>Array of chunks</returns>
        public static T[][] Chunk<T>(T[] arr, int size)
        {
            var chunks = new List<T[]>();

            for (int i = 0; i < arr.Length; i += size)
            {
                int end = Math.Min(i + size, arr.Length);
                chunks.Add(CopySlice(arr, i, end));
            }

            return chunks.ToArray();
        }

        /// <summary>
        /// Copy the half-open range [<paramref name="start"/>, <paramref name="end"/>) of
        /// <paramref name="arr"/> into a new array. Extracted from <see cref="Chunk{T}"/> so the
        /// slicing mechanics stay separate from the loop that decides chunk boundaries.
        /// </summary>
        private static T[] CopySlice<T>(T[] arr, int start, int end)
        {
            var slice = new T[end - start];
            Array.Copy(arr, start, slice, 0, end - start);
            return slice;
        }

        /// <summary>
        /// Flatten a one-level-nested array of mixed items into a single flat array.
        /// </summary>
        /// <remarks>
        /// Mechanism: <paramref name="arr"/> is typed <c>object[]</c> (not <c>T[][]</c>) because it
        /// may contain a mix of <typeparamref name="T"/> values and <typeparamref name="T"/>[]
        /// sub-arrays; each element is pattern-matched at runtime and either spread or appended.
        /// Only one level of nesting is flattened — a <typeparamref name="T"/>[][] element inside
        /// <paramref name="arr"/> would not match <c>T[]</c> and would be silently dropped, since it
        /// matches neither the array-of-T nor the single-T pattern.
        /// </remarks>
        /// <param name="arr">The nested array</param>
        /// <returns>The flattened array</returns>
        public static T[] Flatten<T>(object[] arr)
        {
            var result = new List<T>();

            foreach (var item in arr)
            {
                if (item is T[] typedArray)
                {
                    result.AddRange(typedArray);
                }
                else if (item is T typedItem)
                {
                    result.Add(typedItem);
                }
            }

            return result.ToArray();
        }

        /// <summary>
        /// Get the difference between two arrays.
        /// </summary>
        /// <remarks>
        /// Mechanism: builds a <see cref="HashSet{T}"/> from <paramref name="arr2"/> for O(1)
        /// membership checks, then filters <paramref name="arr1"/> against it — O(n + m) overall
        /// rather than the O(n * m) a nested-loop lookup would cost.
        /// </remarks>
        /// <param name="arr1">The first array</param>
        /// <param name="arr2">The second array</param>
        /// <returns>Elements in arr1 that are not in arr2</returns>
        public static T[] Difference<T>(T[] arr1, T[] arr2)
        {
            var set2 = new HashSet<T>(arr2);
            return arr1.Where(item => !set2.Contains(item)).ToArray();
        }

        /// <summary>
        /// Get the intersection of two arrays.
        /// </summary>
        /// <remarks>
        /// Mechanism: same hash-set approach as <see cref="Difference{T}"/> for O(n + m) lookup.
        /// Order and duplicates follow <paramref name="arr1"/> — if arr1 contains the same value
        /// twice and it's present in arr2, it appears twice in the result.
        /// </remarks>
        /// <param name="arr1">The first array</param>
        /// <param name="arr2">The second array</param>
        /// <returns>Elements that appear in both arrays</returns>
        public static T[] Intersection<T>(T[] arr1, T[] arr2)
        {
            var set2 = new HashSet<T>(arr2);
            return arr1.Where(item => set2.Contains(item)).ToArray();
        }

        /// <summary>
        /// Reverse an array.
        /// </summary>
        /// <remarks>
        /// Mechanism: copies into a new array first, then reverses in place with
        /// <see cref="Array.Reverse(Array)"/>. Copying first (rather than reversing
        /// <paramref name="arr"/> directly) keeps the method non-mutating, which is the expected
        /// behavior for the rest of this utility class.
        /// </remarks>
        /// <param name="arr">The input array</param>
        /// <returns>The reversed array</returns>
        public static T[] Reverse<T>(T[] arr)
        {
            var result = new T[arr.Length];
            Array.Copy(arr, result, arr.Length);
            Array.Reverse(result);
            return result;
        }

        /// <summary>
        /// Find the maximum value in an array.
        /// </summary>
        /// <remarks>
        /// Mechanism: single manual pass using <see cref="IComparable{T}.CompareTo(T)"/> rather
        /// than LINQ's <c>Max()</c>, so it works uniformly for any <c>IComparable&lt;T&gt;</c> type
        /// without relying on <c>Comparer&lt;T&gt;.Default</c> special cases. Throws on an empty
        /// array instead of returning a default value, since "the max of nothing" has no sensible
        /// answer for arbitrary types.
        /// </remarks>
        /// <param name="arr">The input array</param>
        /// <returns>The maximum value</returns>
        /// <exception cref="ArgumentException">Thrown when the array is empty</exception>
        public static T Max<T>(T[] arr) where T : IComparable<T>
        {
            if (arr.Length == 0)
                throw new ArgumentException("Array must not be empty");

            T max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i].CompareTo(max) > 0)
                    max = arr[i];
            }
            return max;
        }

        /// <summary>
        /// Find the minimum value in an array.
        /// </summary>
        /// <remarks>
        /// Mechanism: mirrors <see cref="Max{T}"/> — same single-pass approach and the same choice
        /// to throw on an empty array rather than return a default value.
        /// </remarks>
        /// <param name="arr">The input array</param>
        /// <returns>The minimum value</returns>
        /// <exception cref="ArgumentException">Thrown when the array is empty</exception>
        public static T Min<T>(T[] arr) where T : IComparable<T>
        {
            if (arr.Length == 0)
                throw new ArgumentException("Array must not be empty");

            T min = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i].CompareTo(min) < 0)
                    min = arr[i];
            }
            return min;
        }
    }
}
