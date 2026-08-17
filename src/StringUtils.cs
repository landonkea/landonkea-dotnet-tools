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
        /// <remarks>
        /// Mechanism: uppercases just <c>str[0]</c> and concatenates the rest unchanged — the rest
        /// of the string is left as-is (e.g. "hELLO" becomes "HELLO", not "Hello"), which matches
        /// the narrow "capitalize" meaning rather than a full title-case transform.
        /// Edge case: null/empty input is returned unchanged rather than throwing.
        /// </remarks>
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
        /// <remarks>
        /// Mechanism: scans character by character; space, hyphen, and underscore are treated as
        /// word separators that are dropped and set a "capitalize next letter" flag, while every
        /// other character is lowercased unless that flag is set. This means the very first
        /// character is always lowercased (never capitalized), which is what makes the result
        /// "camelCase" rather than "PascalCase".
        /// Edge case: null/empty input is returned unchanged.
        /// </remarks>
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
        /// <remarks>
        /// Mechanism: single pass over the string. An uppercase letter gets lowercased and preceded
        /// by an underscore (except when it's the very first character, to avoid a leading "_");
        /// hyphens and spaces are replaced with underscores; everything else passes through as-is.
        /// This means existing underscores and digits are left untouched, and consecutive
        /// uppercase letters (e.g. an acronym like "HTTPServer") each get their own underscore
        /// rather than being treated as one word.
        /// Edge case: null/empty input is returned unchanged.
        /// </remarks>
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
        /// <remarks>
        /// Mechanism: if the string already fits within <paramref name="maxLength"/> it's returned
        /// unchanged; otherwise it's cut short so that the truncated text plus
        /// <paramref name="suffix"/> together total exactly <paramref name="maxLength"/> characters.
        /// Edge cases (chosen to fail gracefully rather than throw, since a formatting/display
        /// helper like this getting a too-small budget is a normal occurrence, not exceptional):
        /// if <paramref name="maxLength"/> is zero or negative, an empty string is returned — there
        /// is no length budget for any content, suffix included. If <paramref name="maxLength"/> is
        /// positive but still shorter than <paramref name="suffix"/> (so the suffix alone wouldn't
        /// fit), the suffix is dropped entirely and the string is hard-truncated to
        /// <paramref name="maxLength"/> characters with no suffix — this was chosen over throwing
        /// (surprising for callers) or over always including a truncated suffix fragment (e.g. ".."
        /// instead of "...", which looks like a bug rather than an intentional ellipsis). The
        /// resulting string length never exceeds <paramref name="maxLength"/> in any case.
        /// </remarks>
        /// <param name="str">The input string</param>
        /// <param name="maxLength">Maximum length (including ellipsis)</param>
        /// <param name="suffix">The suffix to add (default: "...")</param>
        /// <returns>The truncated string</returns>
        public static string Truncate(string str, int maxLength, string suffix = "...")
        {
            if (str == null || str.Length <= maxLength)
                return str;

            if (maxLength <= 0)
                return "";

            if (maxLength < suffix.Length)
                return str.Substring(0, maxLength);

            return str.Substring(0, maxLength - suffix.Length) + suffix;
        }

        /// <summary>
        /// Check if a string is a palindrome.
        /// </summary>
        /// <remarks>
        /// Mechanism: builds the reversed copy of the string and compares it to the (optionally
        /// lowercased) original. This is O(n) time and O(n) extra space; it does not strip spaces
        /// or punctuation, so "race car" is not considered a palindrome even though "racecar" is.
        /// Edge case: null returns false (unlike every other method in this file, which returns
        /// null/empty input unchanged, "is this a palindrome" has no unchanged value to return, and
        /// null isn't meaningfully a palindrome), matching this file's general null-safe style
        /// instead of throwing.
        /// </remarks>
        /// <param name="str">The input string</param>
        /// <param name="caseSensitive">Whether to consider case</param>
        /// <returns>True if the string is a palindrome</returns>
        public static bool IsPalindrome(string str, bool caseSensitive = false)
        {
            if (str == null)
                return false;

            string processed = caseSensitive ? str : str.ToLower();
            char[] arr = processed.ToCharArray();
            Array.Reverse(arr);
            string reversed = new string(arr);
            return processed == reversed;
        }

        /// <summary>
        /// Count occurrences of a substring in a string.
        /// </summary>
        /// <remarks>
        /// Mechanism: repeatedly calls <see cref="string.IndexOf(string, int)"/> starting after the
        /// end of each match, so overlapping matches are not double-counted (e.g. "aaa" contains
        /// "aa" exactly once by this count, not twice).
        /// Edge case: null/empty <paramref name="str"/> or <paramref name="substring"/> returns 0
        /// rather than throwing or hanging. An empty substring is the important case here:
        /// IndexOf("", index) "matches" at the current index with zero length, so index never
        /// advances and the loop would spin forever without this guard.
        /// </remarks>
        /// <param name="str">The input string</param>
        /// <param name="substring">The substring to count</param>
        /// <returns>The number of occurrences</returns>
        public static int CountOccurrences(string str, string substring)
        {
            if (string.IsNullOrEmpty(str) || string.IsNullOrEmpty(substring))
                return 0;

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
