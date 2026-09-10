# Data Student Grade Indexer

Stores students and grade lists, exposes indexed grade access and computes averages.

## Implemented behavior and limitations

Stores students and grade lists, exposes indexed grade access and computes averages.

Fictional in-memory sample records only.

## Technology and architecture

- Language: C#.
- Framework: .NET.
- Application type: Console application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: Public classes in the project source.

## Important structure

- `StudentGrades.csproj`
- `StudentGrades.sln`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "StudentGrades.csproj"
```

Declared dependencies:

Only framework-provided libraries are declared.

### Build

```powershell
dotnet build "StudentGrades.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
dotnet run --project "StudentGrades.csproj" --no-launch-profile
```

## Environment and local configuration

No required environment variables are read by the implemented code.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
