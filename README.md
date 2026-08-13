# landonkea-dotnet-tools

A small C# utility library of dependency-free string and array helpers.

## What's here

- **`src/StringUtils.cs`**: `Capitalize`, `CamelCase`, `SnakeCase`, `Truncate`,
  `IsPalindrome`, `CountOccurrences`
- **`src/ArrayUtils.cs`**: `Unique`, `Chunk`, `Flatten`, `Difference`, `Intersection`,
  `Reverse`, `Max`, `Min`
- **`src/SimpleTest.cs`**: a hand-rolled test runner (no NUnit/xUnit) that exercises every
  method above and prints a pass/fail summary

Every public method has an XML doc comment explaining what it does and how, so IDE
tooltips and IntelliSense show the details inline.

## Build & test

```bash
./build.sh
```

This runs `dotnet build src`, then `dotnet run --project src` to execute the test suite. A
summary line reports how many tests passed/failed, and the script exits non-zero if any test
failed, so it works as a CI gate (see `.github/workflows/ci.yml`).

Requires the .NET SDK (`net10.0`, see `src/Landonkea.csproj`).

You can also run things directly with the SDK:

```bash
dotnet run --project src    # build + run the test suite
dotnet build src            # just build
```

## Releasing

Pre-release and stable NuGet packages are published from tags via GitHub Actions. See
[`RELEASING.md`](./RELEASING.md) for the branching convention and exact steps.
