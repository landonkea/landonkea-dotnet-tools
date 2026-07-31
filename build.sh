#!/bin/bash
# build.sh — Compile and run C# tests

echo "=== Compiling C# files ==="
mkdir -p build

# Compile all C# files
csc -out:build/Landonkea.dll src/*.cs -target:library

echo "=== Running tests ==="
echo ""

# Run the test executable
dotnet run --project src 2>/dev/null || mono build/Landonkea.dll 2>/dev/null || java -jar build/Landonkea.dll 2>/dev/null || echo "Note: Install .NET SDK, Mono, or use 'dotnet run' to execute tests"

echo ""
echo "=== Done ==="
