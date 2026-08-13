# Releasing

This is a library, not a hosted service, so there's no "production environment" to deploy to.
"Dev/staging/prod" here means release channels: an in-progress branch, a pre-release NuGet
package people can try early, and a stable NuGet package everyone else installs.

## Branches

- **`main`** — stable. Every commit here is expected to be release-ready. Stable tags only get
  created on `main`.
- **`dev`** — integration branch. Day-to-day work and PRs land here first.
- **`feature/<name>`** — short-lived branches off `dev` for individual changes, merged back via
  PR and deleted afterward.

## Pre-release channel (rc)

Use this to publish a package people can install and test before it becomes the default
version everyone gets.

1. Get the code you want to test onto `dev` (or a short-lived `release/x.y.z` branch cut from
   `dev`, if you want the rc to keep baking while other work continues on `dev`).
2. Tag it: `git tag v1.2.0-rc.1 && git push origin v1.2.0-rc.1`
3. `.github/workflows/release-rc.yml` picks up any tag matching `v*.*.*-rc*`, runs `build.sh`
   (the release is blocked if tests fail), packs the project with that exact version number,
   pushes it to NuGet.org, and creates a GitHub pre-release with the `.nupkg` attached.
4. Someone can install it explicitly with `dotnet add package Landonkea.Tools --version 1.2.0-rc.1`.
   It won't show up for people running a plain `dotnet add package Landonkea.Tools`, since NuGet
   ignores pre-release versions by default.
5. Found a problem? Fix it, tag `v1.2.0-rc.2`, repeat. rc numbers don't need to be sequential
   with anything else, they just need to increase for a given base version.

## Stable channel

1. Once an rc has been tested and looks good, open a PR merging `dev` into `main`.
2. After that PR merges, tag the merge commit on `main`: `git tag v1.2.0 && git push origin v1.2.0`
3. `.github/workflows/release.yml` picks up any tag matching `v*.*.*` that does **not** contain
   `-rc`, double-checks the tagged commit is actually reachable from `main` (so a stable tag
   accidentally pushed from a feature branch gets rejected instead of silently publishing), runs
   `build.sh`, packs, publishes to NuGet.org, and creates a GitHub release with the `.nupkg`
   attached and auto-generated release notes from the merged PRs.

## Version numbers

Plain semver: `MAJOR.MINOR.PATCH`, e.g. `1.2.0`, with `-rc.N` appended for pre-releases, e.g.
`1.2.0-rc.1`. Bump `MAJOR` for a breaking API change (a method's signature or behavior changes
in a way that could break existing callers), `MINOR` for a new method or overload, `PATCH` for
a bug fix that doesn't change any public API surface.

The version isn't tracked anywhere in source beyond the `<Version>` fallback in
`src/Landonkea.csproj`. The tag is the source of truth: both workflows strip the leading `v`
off the git tag and pass it to `dotnet pack` with `-p:Version=...`, overriding whatever's in the
`.csproj`.

## One-time setup this repo still needs before either workflow can actually publish

- **`NUGET_API_KEY` secret** — both workflows push to `https://api.nuget.org/v3/index.json`
  using a repo secret named `NUGET_API_KEY`. Generate one at nuget.org (Account settings → API
  Keys, scoped to this package) and add it under Settings → Secrets and variables → Actions in
  this GitHub repo. Neither workflow will do anything useful until that secret exists.
- **A LICENSE file** — there isn't one in this repo yet. NuGet.org strongly prefers packages to
  declare a license (via a `PackageLicenseExpression` in the `.csproj`, or a `LICENSE` file
  referenced by `PackageLicenseFile`); it'll accept a push without one, but it'll nag about it
  in the package listing. Worth deciding on a license before the first real publish, not
  something this task should choose on its own.
