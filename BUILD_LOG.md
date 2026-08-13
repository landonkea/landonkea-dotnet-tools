# Build Log

How this repo got to its current state, and the exact steps to reproduce it from an empty
directory. The history below is pulled straight from `git log`, not reconstructed from memory.

## Timeline

**`ba14f49` — feat: C# utility classes with comprehensive tests** (2026-07-30)
First commit. `src/StringUtils.cs`, `src/ArrayUtils.cs`, and a hand-rolled `src/SimpleTest.cs`
runner landed together, 494 lines total, no `.csproj` yet.

**`c1a73d2` — fix: add .csproj file for dotnet CLI** (2026-07-30, same day)
The first commit had no project file, so `dotnet build` had nothing to build against. This
added `src/Landonkea.csproj` (targeting `net10.0`, `OutputType Exe` so the test runner can
execute directly) and a `.gitignore` for `bin/`, `obj/`, and IDE clutter.

**`9d8505e` — Add in-depth XML doc comments, dedupe test assert helpers, add README** (2026-08-01)
Every public method in `StringUtils` and `ArrayUtils` got an XML doc comment explaining not
just what it does but *why* it's implemented that way (edge cases, complexity tradeoffs). The
three near-identical assert helpers in `SimpleTest.cs` (`AssertEqual`, `AssertTrue`,
`AssertFalse`) got collapsed onto a shared `Report` method. First `README.md` landed here too.

**`aa0d89f` — Add GitHub Actions CI workflow; fix build.sh exit code** (2026-08-01)
`.github/workflows/ci.yml` was added to run `build.sh` on every push/PR to `main`. In the same
commit, `build.sh` got fixed: it used to chain `dotnet run || mono || java || echo "..."`, and
because the trailing `echo` always succeeds, a real test failure inside `dotnet run` fell
through the `||` chain and the script exited 0 anyway. CI would have shown green on a broken
build. The fix runs `dotnet run` outside of `set -e`, captures its exit code directly, and
propagates that as `build.sh`'s own exit code.

**`cb7292b` — Fix silent data loss in ArrayUtils.Flatten and unguarded throw in StringUtils.Truncate** (2026-08-02)
Two real bugs fixed in one commit. `Flatten` previously only unwrapped one level of nesting;
anything nested two or more levels deep (an `object[]` containing another `object[]`) matched
neither the "array of T" nor the "single T" pattern and silently vanished from the output.
It was rewritten to recurse to arbitrary depth. Separately, `Truncate` threw
`ArgumentOutOfRangeException` whenever `maxLength` was smaller than the suffix length; it now
drops the suffix and hard-truncates instead, since a formatting helper receiving a too-small
length budget is a normal input, not an exceptional one. Eight new test cases cover both fixes.

**`4de2347` — ci: add workflow to block AI attribution in commits** (2026-08-07)
`.github/workflows/ai-attribution-check.yml` added: scans commit authors, committers, and
messages (plus tracked file contents) for AI tool names and no-reply addresses, and fails the
build if it finds one.

**`411c8ae` — chore: trigger GitHub re-index** (2026-08-07)
Empty commit, no file changes. Pushed to force GitHub to re-scan the repo (search indexing,
not code).

**`b8bf9ad` — ci: upgrade AI attribution check to cover author/committer fields** (2026-08-07)
The attribution workflow's regex coverage was widened to check author/committer name and
email fields more thoroughly, not just commit message bodies.

**`30e2458` — docs: add design workflow documentation** (2026-08-08)
`docs/DESIGN.md` added: Mermaid diagrams of the build flow and class structure, plus a table
mapping each file to its purpose.

**`f116f03` — docs: remove em dashes from README** (2026-08-09)
Style cleanup across `README.md`, `build.sh` comments, and `docs/DESIGN.md`.

**`b3513b8` — ci: stop AI attribution check from flagging itself and normal GitHub merges** (2026-08-12)
The attribution workflow was matching its own source file (it contains the blocked keywords
by definition, since it has to name them to check for them) and flagging routine GitHub-authored
merge commits. Excluded the workflow file itself from the content scan and tightened the
commit-message pattern so it only fires on actual `Co-Authored-By` / `Generated with` lines.

That's 10 substantive commits (11 total, one empty) taking the repo from a bare pair of utility
classes to a tested, CI-guarded, documented library.

## Rebuild from scratch

Everything below is copy-pasteable. It reproduces the current file state in one pass rather
than replaying each historical commit (there's no reason to reintroduce the `Flatten` bug just
to fix it again a commit later). Run it from an empty directory with `bash`, `git`, and the
.NET SDK (10.0.x) on `PATH`.

```bash
#!/usr/bin/env bash
set -e

# 1. Scaffold the repo
mkdir landonkea-dotnet-tools && cd landonkea-dotnet-tools
git init -b main
mkdir -p src .github/workflows docs

# 2. Write the project file
cat > src/Landonkea.csproj <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Landonkea</RootNamespace>
  </PropertyGroup>

</Project>
EOF

# 3. Write src/StringUtils.cs, src/ArrayUtils.cs, src/SimpleTest.cs
#    (full contents live in this repo at those paths — copy them verbatim;
#    omitted here only because they're 150-250 lines each)

# 4. Write build.sh, then make it executable
chmod +x build.sh

# 5. Write .gitignore, README.md, docs/DESIGN.md,
#    .github/workflows/ci.yml, .github/workflows/ai-attribution-check.yml

# 6. Verify it actually builds and every test passes before committing anything
./build.sh

# 7. Commit and set up the branch layout described in RELEASING.md
git add -A
git commit -m "feat: initial C# utility library with tests, CI, and docs"
git branch dev
```

The one manual judgment call in that list is step 3/5: this doc doesn't inline every source
file because they already exist verbatim in this repo. A script driving an unattended rebuild
should read each tracked file's current content from this checkout and write it out byte for
byte, then run step 6 as a hard gate. If `./build.sh` exits non-zero, stop. Don't commit a
build that doesn't pass its own tests.
