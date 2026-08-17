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
        /// The "must be greater than zero" precondition below used to be documented but never
        /// enforced: a stride of 0 leaves the loop counter unchanged every iteration, so
        /// Chunk(arr, 0) on a non-empty array hung forever instead of failing fast. Confirmed with
        /// a 3-second timeout probe before adding the guard: it never returned.
        /// </remarks>
        /// <param name="arr">The input array</param>
        /// <param name="size">The size of each chunk. Must be greater than zero.</param>
        /// <returns>Array of chunks</returns>
        /// <exception cref="ArgumentException">Thrown when size is zero or negative</exception>
        public static T[][] Chunk<T>(T[] arr, int size)
        {
            if (size <= 0)
                throw new ArgumentException("size must be greater than zero", nameof(size));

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
        /// Flatten an arbitrarily-nested array of mixed items into a single flat array.
        /// </summary>
        /// <remarks>
        /// Mechanism: <paramref name="arr"/> is typed <c>object[]</c> (not <c>T[][]</c>) because it
        /// may contain a mix of <typeparamref name="T"/> values and nested sub-arrays; each element
        /// is pattern-matched at runtime and either recursed into or appended.
        /// Depth: nesting is unwound to arbitrary depth via plain recursion (an element that is
        /// itself an <c>object[]</c> — which any reference-typed array, including
        /// <typeparamref name="T"/>[][] and deeper, is covariantly castable to — is recursed into
        /// rather than only unwound one level). This replaces the previous implementation, whose
        /// XML doc admitted that a <typeparamref name="T"/>[][] element would silently vanish
        /// because it matched neither the array-of-T nor the single-T pattern — real, silent data
        /// loss. Plain recursion (rather than an explicit worklist/stack) was chosen because
        /// realistic inputs to a utility like this are not going to nest anywhere near deep enough
        /// to threaten the call stack; an iterative version would add complexity without a
        /// practical benefit here.
        /// A <typeparamref name="T"/>[] element (as opposed to a nested <c>object[]</c>) is still
        /// handled as an explicit base case: when <typeparamref name="T"/> is a value type, arrays
        /// of it are NOT covariantly castable to <c>object[]</c>, so without this branch a
        /// one-level-nested array of e.g. <c>int</c> would fail to match the "nested object[]"
        /// branch and would need to be caught here instead.
        /// </remarks>
        /// <param name="arr">The nested array</param>
        /// <returns>The flattened array</returns>
        public static T[] Flatten<T>(object[] arr)
        {
            var result = new List<T>();
            FlattenInto(arr, result);
            return result.ToArray();
        }

        /// <summary>
        /// Recursive helper for <see cref="Flatten{T}"/>: walks <paramref name="arr"/>, appending
        /// scalar <typeparamref name="T"/> items directly into <paramref name="result"/> and
        /// recursing into anything that is itself a nested array, regardless of depth.
        /// </summary>
        private static void FlattenInto<T>(object[] arr, List<T> result)
        {
            foreach (var item in arr)
            {
                if (item is object[] nestedObjArray)
                {
                    FlattenInto(nestedObjArray, result);
                }
                else if (item is T[] typedArray)
                {
                    result.AddRange(typedArray);
                }
                else if (item is T typedItem)
                {
                    result.Add(typedItem);
                }
            }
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
