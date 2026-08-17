using System;
using Landonkea;

namespace Landonkea.Tests
{
    /// <summary>
    /// SimpleTest — Basic tests without NUnit dependency.
    /// </summary>
    class SimpleTest
    {
        private static int passed = 0;
        private static int failed = 0;

        /// <summary>
        /// Entry point: runs every test group for StringUtils and ArrayUtils, prints a summary,
        /// and exits non-zero if anything failed.
        /// </summary>
        /// <remarks>
        /// Why: this is a hand-rolled runner instead of NUnit/xUnit so the library has zero test
        /// dependencies — anyone can run <c>dotnet run</c> without restoring a test framework.
        /// The non-zero exit code on failure is what lets build.sh (or CI) detect a failing run.
        /// </remarks>
        static void Main(string[] args)
        {
            Console.WriteLine("=== StringUtils tests ===\n");

            TestCapitalize();
            TestCamelCase();
            TestSnakeCase();
            TestTruncate();
            TestTruncateSmallMaxLength();
            TestPalindrome();
            TestCountOccurrences();

            Console.WriteLine("\n=== ArrayUtils tests ===\n");

            TestUnique();
            TestChunk();
            TestDifference();
            TestIntersection();
            TestReverse();
            TestMax();
            TestMin();
            TestFlatten();

            Console.WriteLine("\n========================================");
            Console.WriteLine($"Results: {passed} passed, {failed} failed, {passed + failed} total");
            Console.WriteLine("========================================");

            if (failed > 0)
                Environment.Exit(1);
        }

        /// <summary>
        /// Record a pass or fail for one assertion and print its result. Extracted from
        /// AssertEqual/AssertTrue/AssertFalse since all three only differed in the failure
        /// message text — this keeps the passed/failed bookkeeping and console output in one
        /// place instead of triplicated.
        /// </summary>
        /// <param name="ok">Whether the assertion held</param>
        /// <param name="testName">Human-readable name shown in the test output</param>
        /// <param name="failureDetail">Detail appended to the line when the assertion fails</param>
        static void Report(bool ok, string testName, string failureDetail)
        {
            if (ok)
            {
                Console.WriteLine($"  ✓ {testName}");
                passed++;
            }
            else
            {
                Console.WriteLine($"  ✗ {testName}: {failureDetail}");
                failed++;
            }
        }

        static void AssertEqual<T>(T expected, T actual, string testName)
        {
            Report(expected.Equals(actual), testName, $"expected '{expected}', got '{actual}'");
        }

        static void AssertTrue(bool condition, string testName)
        {
            Report(condition, testName, "expected true, got false");
        }

        static void AssertFalse(bool condition, string testName)
        {
            Report(!condition, testName, "expected false, got true");
        }

        // ========== StringUtils tests ==========

        static void TestCapitalize()
        {
            AssertEqual("Hello", StringUtils.Capitalize("hello"), "capitalize: lowercase");
            AssertEqual("Hello", StringUtils.Capitalize("Hello"), "capitalize: already capitalized");
            AssertEqual("", StringUtils.Capitalize(""), "capitalize: empty string");
        }

        static void TestCamelCase()
        {
            AssertEqual("helloWorld", StringUtils.CamelCase("hello world"), "camelCase: space separated");
            AssertEqual("fooBarBaz", StringUtils.CamelCase("foo-bar-baz"), "camelCase: hyphen separated");
            AssertEqual("helloWorld", StringUtils.CamelCase("hello_world"), "camelCase: underscore separated");
        }

        static void TestSnakeCase()
        {
            AssertEqual("hello_world", StringUtils.SnakeCase("helloWorld"), "snakeCase: camelCase");
            AssertEqual("foo_bar_baz", StringUtils.SnakeCase("fooBarBaz"), "snakeCase: camelCase");
            AssertEqual("hello_world", StringUtils.SnakeCase("hello-world"), "snakeCase: hyphen");
        }

        static void TestTruncate()
        {
            AssertEqual("Hello, ...", StringUtils.Truncate("Hello, World!", 10), "truncate: with ellipsis");
            AssertEqual("Hi", StringUtils.Truncate("Hi", 10), "truncate: no truncation needed");
            AssertEqual("Hello", StringUtils.Truncate("Hello", 8, "..."), "truncate: exact length");
        }

        static void TestTruncateSmallMaxLength()
        {
            // maxLength < suffix.Length: previously threw ArgumentOutOfRangeException.
            // Now: suffix is dropped and the string is hard-truncated to maxLength chars.
            AssertEqual("He", StringUtils.Truncate("Hello, World!", 2), "truncate: maxLength(2) < suffix.Length(3), no suffix fits");
            AssertEqual("H", StringUtils.Truncate("Hello, World!", 1), "truncate: maxLength(1) < suffix.Length(3)");

            // maxLength <= 0: no budget at all, returns empty string.
            AssertEqual("", StringUtils.Truncate("Hello, World!", 0), "truncate: maxLength 0 returns empty string");
            AssertEqual("", StringUtils.Truncate("Hello, World!", -5), "truncate: negative maxLength returns empty string");

            // Custom (longer) suffix still triggers the same guard.
            AssertEqual("Hel", StringUtils.Truncate("Hello, World!", 3, "[...]"), "truncate: maxLength(3) < custom suffix.Length(5)");
        }

        static void TestPalindrome()
        {
            AssertTrue(StringUtils.IsPalindrome("racecar"), "palindrome: racecar");
            AssertFalse(StringUtils.IsPalindrome("Hello"), "palindrome: Hello");
            AssertTrue(StringUtils.IsPalindrome("Racecar"), "palindrome: case insensitive");

            // Regression: null used to throw NullReferenceException (str.ToLower() on null).
            AssertFalse(StringUtils.IsPalindrome(null), "palindrome: null returns false, no throw");
        }

        static void TestCountOccurrences()
        {
            AssertEqual(3, StringUtils.CountOccurrences("hello world", "l"), "countOccurrences: 3 l");
            AssertEqual(3, StringUtils.CountOccurrences("aaa", "a"), "countOccurrences: 3 a");
            AssertEqual(0, StringUtils.CountOccurrences("hello", "x"), "countOccurrences: 0 x");

            // Regression: an empty substring used to hang forever. IndexOf("", index) "matches"
            // at the current index with zero length, so index never advanced past it.
            AssertEqual(0, StringUtils.CountOccurrences("hello", ""), "countOccurrences: empty substring returns 0, doesn't hang");
            AssertEqual(0, StringUtils.CountOccurrences(null, "l"), "countOccurrences: null str returns 0");
        }

        // ========== ArrayUtils tests ==========

        static void TestUnique()
        {
            int[] arr = { 1, 2, 2, 3, 3, 3 };
            AssertEqual(3, ArrayUtils.Unique(arr).Length, "unique: 3 unique numbers");

            string[] arr2 = { "a", "b", "a" };
            AssertEqual(2, ArrayUtils.Unique(arr2).Length, "unique: 2 unique strings");
        }

        static void TestChunk()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            var chunks = ArrayUtils.Chunk(arr, 2);
            AssertEqual(3, chunks.Length, "chunk: 3 chunks");
            AssertEqual(2, chunks[0].Length, "chunk: first chunk size 2");
            AssertEqual(1, chunks[2].Length, "chunk: last chunk size 1");

            // Regression: size 0 used to hang forever (the loop counter never advanced).
            bool threw = false;
            try { ArrayUtils.Chunk(arr, 0); }
            catch (ArgumentException) { threw = true; }
            AssertTrue(threw, "chunk: size 0 throws ArgumentException instead of hanging");
        }

        static void TestDifference()
        {
            int[] arr1 = { 1, 2, 3, 4 };
            int[] arr2 = { 2, 4 };
            var diff = ArrayUtils.Difference(arr1, arr2);
            AssertEqual(2, diff.Length, "difference: 2 elements");
            AssertTrue(Array.Exists(diff, x => x == 1), "difference: contains 1");
            AssertTrue(Array.Exists(diff, x => x == 3), "difference: contains 3");
        }

        static void TestIntersection()
        {
            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = { 2, 3, 4 };
            var inter = ArrayUtils.Intersection(arr1, arr2);
            AssertEqual(2, inter.Length, "intersection: 2 elements");
            AssertTrue(Array.Exists(inter, x => x == 2), "intersection: contains 2");
            AssertTrue(Array.Exists(inter, x => x == 3), "intersection: contains 3");
        }

        static void TestReverse()
        {
            int[] arr = { 1, 2, 3 };
            var reversed = ArrayUtils.Reverse(arr);
            AssertEqual(3, reversed[0], "reverse: first is 3");
            AssertEqual(2, reversed[1], "reverse: second is 2");
            AssertEqual(1, reversed[2], "reverse: third is 1");
        }

        static void TestMax()
        {
            int[] arr = { 1, 5, 3, 2, 4 };
            AssertEqual(5, ArrayUtils.Max(arr), "max: 5");
        }

        static void TestMin()
        {
            int[] arr = { 1, 5, 3, 2, 4 };
            AssertEqual(1, ArrayUtils.Min(arr), "min: 1");
        }

        static void TestFlatten()
        {
            // One level of nesting (the previously-supported case) still works.
            object[] oneLevel = { 1, new int[] { 2, 3 }, 4 };
            var flatOneLevel = ArrayUtils.Flatten<int>(oneLevel);
            AssertEqual(4, flatOneLevel.Length, "flatten: one level, 4 elements");
            AssertTrue(Array.Exists(flatOneLevel, x => x == 1), "flatten: one level contains 1");
            AssertTrue(Array.Exists(flatOneLevel, x => x == 2), "flatten: one level contains 2");
            AssertTrue(Array.Exists(flatOneLevel, x => x == 3), "flatten: one level contains 3");
            AssertTrue(Array.Exists(flatOneLevel, x => x == 4), "flatten: one level contains 4");

            // Two-plus levels of nesting: previously silently dropped, now correctly flattened.
            object[] deeplyNested =
            {
                1,
                new int[] { 2, 3 },
                new object[]
                {
                    4,
                    new int[] { 5, 6 },
                    new object[] { 7, 8 }
                }
            };
            var flatDeep = ArrayUtils.Flatten<int>(deeplyNested);
            AssertEqual(8, flatDeep.Length, "flatten: deeply nested, no data silently dropped (8 elements)");
            for (int expected = 1; expected <= 8; expected++)
            {
                int value = expected;
                AssertTrue(Array.Exists(flatDeep, x => x == value), $"flatten: deeply nested contains {value}");
            }
        }
    }
}
