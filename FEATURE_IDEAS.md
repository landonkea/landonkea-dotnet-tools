# Feature Ideas

Concrete additions that fit what this library actually is: dependency-free string and array
helpers, plus a zero-dependency test runner. Nothing here pulls in a database, a web
framework, or JSON parsing, that's a different library. Roughly ordered by how directly useful
they'd be to someone already using `StringUtils`/`ArrayUtils`.

## String utilities

1. **`PascalCase`** — the missing sibling of `CamelCase`/`SnakeCase`. Same separator-scanning
   approach, just capitalize the first letter too instead of forcing it lowercase.
2. **`KebabCase`** — same idea again, joining words with `-` instead of `_`. Between this and
   `SnakeCase`, `CamelCase`, and `PascalCase`, that's all four common case conventions covered
   by one consistent algorithm.
3. **`Slugify`** — turns arbitrary text into a URL-safe slug: lowercase, strip anything that
   isn't alphanumeric or a hyphen, collapse repeated hyphens, trim leading/trailing ones. Useful
   for anyone generating file names or URL paths from user input.
4. **`Mask`** — partially obscure a string for display, e.g. `Mask("4111111111111111", visibleEnd: 4)`
   → `"************1111"`. Common enough in logging/UI code that it's worth having as a
   one-liner instead of everyone hand-rolling it slightly differently.
5. **`WordWrap`** — break a long string into lines no longer than N characters, breaking on
   whitespace rather than mid-word. Handy for anything rendering to a fixed-width terminal or
   receipt printer.
6. **`LevenshteinDistance`** — edit distance between two strings. Pairs naturally with
   `IsPalindrome`/`CountOccurrences` as "compare two strings" utilities, and it's a genuinely
   common need (did-you-mean suggestions, fuzzy search) that people currently reach for a NuGet
   package to get.
7. **`Reverse`** (string overload) — `ArrayUtils` already has one for arrays; `StringUtils`
   doesn't have the string equivalent, which is a slightly odd gap given how often "reverse a
   string" shows up as a building block for other string functions.

## Array utilities

8. **`Shuffle`** — Fisher-Yates shuffle, non-mutating like the rest of the class. Take an
   optional `Random` (or seed) parameter so tests can assert a specific, reproducible order
   instead of just "the length didn't change."
9. **`Partition`** — split one array into two based on a predicate (matches / doesn't match),
   returning both as a tuple. Complements `Difference`/`Intersection`, which compare two arrays;
   this splits one.
10. **`Rotate`** — shift elements left or right by N positions, wrapping around. Small, but
    comes up constantly in scheduling/round-robin code.
11. **`Sample`** — pick N random elements without replacement. Same seedable-`Random` pattern
    as `Shuffle` so it stays testable.
12. **`Sum`/`Average`** — .NET 10's generic math (`INumber<T>`) makes these easy to write once
    and have them work for `int`, `double`, `decimal`, etc., mirroring how `Max`/`Min` already
    work generically via `IComparable<T>`.
13. **`Span<T>`/`ReadOnlySpan<T>` overloads for `Reverse` and `Chunk`** — the current versions
    always allocate a new array. Span-based overloads would let callers who care about
    allocations (hot loops, large arrays) opt in without changing the existing array-based API.

## Test runner (`SimpleTest.cs`)

14. **Name/tag filtering** — accept a command-line argument (`dotnet run --project src -- Truncate`)
    that runs only tests whose name contains the given string, instead of always running the
    full suite. Useful once the test count grows past what fits comfortably in one scroll of
    terminal output.
15. **Per-test timing** — wrap each `TestX()` call with a stopwatch and print milliseconds next
    to each result line. Cheap to add since `Report` already centralizes all output.
16. **Color output with a `--no-color` escape hatch** — green `✓`/red `✗` in an interactive
    terminal, but detect `NO_COLOR` or a `--no-color` flag so CI logs (which often don't render
    ANSI codes cleanly) stay plain text.

## Packaging and tooling

17. **NuGet packaging metadata** — `PackageId`, `Description`, `Authors`, and `RepositoryUrl` in
    `Landonkea.csproj` so `dotnet pack` produces something publishable, not just a build
    artifact. (Now added as part of setting up the release workflows, see `RELEASING.md`.)
18. **`.editorconfig` + `dotnet format --verify-no-changes` in CI** — the codebase is
    consistent today because one person wrote all of it, but that stops being true the moment
    a second contributor shows up. A formatting check in CI catches drift before it's a PR
    review comment.
19. **BenchmarkDotNet project for the O(n²)-vs-hashset tradeoffs** — `Difference`/`Intersection`
    already document why they use a `HashSet` instead of nested loops; a small benchmark
    project would turn that documented reasoning into an actual number, and catch regressions
    if someone "simplifies" the implementation later.
20. **Code coverage in CI** — `coverlet.collector` plus a coverage step in `ci.yml`. With a
    hand-rolled test runner instead of xUnit/NUnit, `dotnet test` isn't available out of the
    box, so this would need either a small adapter or a coverlet console invocation wrapping
    `dotnet run --project src`.
