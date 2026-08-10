# landonkea-dotnet-tools - Design & Workflow

## High-Level Overview

```mermaid
graph TB
    subgraph "landonkea-dotnet-tools"
        A[build.sh] --> B[dotnet build]
        A --> C[dotnet run --project src]
    end

    subgraph "src/"
        D[Landonkea.csproj] --> E[StringUtils.cs]
        D --> F[ArrayUtils.cs]
        D --> G[SimpleTest.cs]
    end

    B --> D
    C --> G
```

## Class Structure

```mermaid
graph LR
    subgraph "StringUtils"
        A[Capitalize] --> B[CamelCase]
        B --> C[SnakeCase]
        C --> D[Truncate]
        D --> E[IsPalindrome]
        E --> F[CountOccurrences]
    end

    subgraph "ArrayUtils"
        G[Unique] --> H[Chunk]
        H --> I[Flatten]
        I --> J[Difference]
        J --> K[Intersection]
        K --> L[Reverse]
        L --> M[Max/Min]
    end

    subgraph "SimpleTest"
        N[Run all tests] --> O[Print pass/fail]
    end
```

## Build Workflow

```mermaid
flowchart TD
    A[User runs build.sh] --> B{dotnet available?}
    B -->|Yes| C[dotnet build src]
    B -->|No| D{mono available?}
    D -->|Yes| E[mono compile]
    D -->|No| F{javac available?}
    F -->|Yes| G[javac compile]
    F -->|No| H[csc compile]
    C --> I[dotnet run --project src]
    E --> I
    G --> I
    H --> I
    I --> J[Run SimpleTest.cs]
    J --> K[Print results]
```

## File Relationships

| File | Purpose | Used By |
|------|---------|---------|
| `build.sh` | Build + test script | User |
| `src/Landonkea.csproj` | Project file | dotnet CLI |
| `src/StringUtils.cs` | String helpers | Tests |
| `src/ArrayUtils.cs` | Array helpers | Tests |
| `src/SimpleTest.cs` | Test runner | `build.sh` |

## draw.io

[Open in draw.io](https://app.diagrams.net/#R.NET%20utility%20library)
