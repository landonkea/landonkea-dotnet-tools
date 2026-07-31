using System;
using System.Linq;

namespace Landonkea
{
    /// <summary>
    /// StringUtils — String manipulation utilities.
    /// </summary>
    public static class StringUtils
    {
        /// <summary>
        /// Capitalize the first letter of a string.
        /// </summary>
        /// <param name="str">The input string</param>
        /// <returns>The string with the first letter capitalized</returns>
        public static string Capitalize(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            return char.ToUpper(str[0]) + str.Substring(1);
        }

        /// <summary>
        /// Convert a string to camelCase.
        /// </summary>
        /// <param name="str">The input string</param>
        /// <returns>The camelCase version</returns>
        public static string CamelCase(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            var result = new System.Text.StringBuilder();
            bool nextUpper = false;

            foreach (char c in str)
            {
                if (c == ' ' || c == '-' || c == '_')
                {
                    nextUpper = true;
                }
                else
                {
                    if (nextUpper)
                    {
                        result.Append(char.ToUpper(c));
                        nextUpper = false;
                    }
                    else
                    {
                        result.Append(char.ToLower(c));
                    }
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Convert a string to snake_case.
        /// </summary>
        /// <param name="str">The input string</param>
        /// <returns>The snake_case version</returns>
        public static string SnakeCase(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            var result = new System.Text.StringBuilder();

            for (int i = 0; i < str.Length; i++)
            {
                char c = str[i];

                if (char.IsUpper(c))
                {
                    if (i > 0)
                        result.Append('_');
                    result.Append(char.ToLower(c));
                }
                else if (c == '-' || c == ' ')
                {
                    result.Append('_');
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Truncate a string to a maximum length with ellipsis.
        /// </summary>
        /// <param name="str">The input string</param>
        /// <param name="maxLength">Maximum length (including ellipsis)</param>
        /// <param name="suffix">The suffix to add (default: "...")</param>
        /// <returns>The truncated string</returns>
        public static string Truncate(string str, int maxLength, string suffix = "...")
        {
            if (str == null || str.Length <= maxLength)
                return str;

            return str.Substring(0, maxLength - suffix.Length) + suffix;
        }

        /// <summary>
        /// Check if a string is a palindrome.
        /// </summary>
        /// <param name="str">The input string</param>
        /// <param name="caseSensitive">Whether to consider case</param>
        /// <returns>True if the string is a palindrome</returns>
        public static bool IsPalindrome(string str, bool caseSensitive = false)
        {
            string processed = caseSensitive ? str : str.ToLower();
            char[] arr = processed.ToCharArray();
            Array.Reverse(arr);
            string reversed = new string(arr);
            return processed == reversed;
        }

        /// <summary>
        /// Count occurrences of a substring in a string.
        /// </summary>
        /// <param name="str">The input string</param>
        /// <param name="substring">The substring to count</param>
        /// <returns>The number of occurrences</returns>
        public static int CountOccurrences(string str, string substring)
        {
            int count = 0;
            int index = 0;

            while ((index = str.IndexOf(substring, index)) != -1)
            {
                count++;
                index += substring.Length;
            }

            return count;
        }
    }
}
