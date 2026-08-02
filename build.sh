#!/bin/bash
# build.sh — Build and run C# tests via the .NET SDK
set -e

echo "=== Building ==="
dotnet build src

echo "=== Running tests ==="
echo ""

# Run outside of `set -e` so we can capture the exit code, report it, and
# propagate it as build.sh's own exit code. Previously this line was part of
# a `dotnet run ... || mono ... || java ... || echo "Note: ..."` fallback
# chain: any nonzero exit from `dotnet run` (including a real test failure)
# tripped the `||` and fell through to the next fallback, ultimately landing
# on the always-succeeding `echo`, which meant build.sh always exited 0
# regardless of test outcome.
set +e
dotnet run --project src --no-build
test_status=$?
set -e

echo ""
echo "=== Done ==="

exit $test_status
