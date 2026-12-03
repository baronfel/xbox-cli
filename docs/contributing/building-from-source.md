---
title: Building from source
description: Clone the repository and build the CLI with the .NET SDK.
---

# Building from source

Build the XBOX CLI yourself from a clone of the repository with the .NET SDK. Read
`CONTRIBUTING.md` at the root of the repository before you suggest a change.

## Before you begin

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) or later.

## Restore and build

From the repository root:

```bash
dotnet restore
dotnet build
```

Builds treat warnings as errors, so a change must build without warnings.

## Run from source

Prefix commands with `dotnet run --project src/XboxDevCLI --`:

```bash
dotnet run --project src/XboxDevCLI -- auth login
dotnet run --project src/XboxDevCLI -- playfab api /Admin/GetTitleData --playfab-title-id ABC123
```

## Run tests

```bash
dotnet test
```

See [Testing and coverage](testing.md) for the coverage bar and end-to-end tests, and
[Fuzz testing](fuzzing.md) for the property-based tests.

## Single-file publishing

Releases are single-file, self-contained executables for the runtime identifiers `win-x64`,
`linux-x64`, `osx-x64`, and `osx-arm64`. To publish one the same way, pass the runtime
identifier you want:

```bash
dotnet publish src/XboxDevCLI/XboxDevCLI.csproj --configuration Release --runtime linux-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

## Native AOT publishing

You can also publish a native executable with Native AOT, which starts faster and doesn't need
the .NET runtime. Native AOT compiles for the platform you build on, so publish each runtime
identifier on a machine of that operating system:

```bash
dotnet publish src/XboxDevCLI/XboxDevCLI.csproj --configuration Release --runtime osx-arm64 -p:PublishAot=true
```

Native AOT needs the platform's native toolchain, such as Xcode command-line tools on macOS or
the Visual Studio C++ build tools on Windows. See
[Native AOT deployment](https://learn.microsoft.com/dotnet/core/deploying/native-aot/) for the
requirements.

## PlayFab code generation

Don't edit the generated PlayFab models and API metadata in `src/XboxDevCLI/PlayFab/Generated/`
by hand. Regenerate them as [Code generation](code-generation.md) describes.
