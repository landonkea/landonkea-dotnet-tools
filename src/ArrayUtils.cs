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
        /// Remove duplicate elements from an array.
        /// </summary>
        /// <param name="arr">The input array</param>
        /// <returns>A new array with duplicates removed</returns>
        public static T[] Unique<T>(T[] arr)
        {
            return arr.Distinct().ToArray();
        }

        /// <summary>
        /// Chunk an array into smaller arrays of a given size.
        /// </summary>
        /// <param name="arr">The input array</param>
        /// <param name="size">The size of each chunk</param>
        /// <returns>Array of chunks</returns>
        public static T[][] Chunk<T>(T[] arr, int size)
        {
            var chunks = new List<T[]>();

            for (int i = 0; i < arr.Length; i += size)
            {
                int end = Math.Min(i + size, arr.Length);
                var chunk = new T[end - i];
                Array.Copy(arr, i, chunk, 0, end - i);
                chunks.Add(chunk);
            }

            return chunks.ToArray();
        }

        /// <summary>
        /// Flatten a nested array.
        /// </summary>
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
        /// <param name="arr">The input array</param>
        /// <returns>The maximum value</returns>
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
        /// <param name="arr">The input array</param>
        /// <returns>The minimum value</returns>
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
