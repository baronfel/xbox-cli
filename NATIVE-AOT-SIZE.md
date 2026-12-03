# Native AOT binary size

This page shows where the size of the Native AOT build of the XBOX CLI comes from. It
covers the `osx-arm64` Release build on .NET 11.

## How it was measured

The binary was published with the linker's size reports turned on:

```shell
dotnet publish src/XboxDevCLI/XboxDevCLI.csproj -c Release -r osx-arm64 -p:PublishAot=true -p:IlcGenerateMstatFile=true -p:IlcGenerateDgmlFile=true -p:IlcGenerateMapFile=true
```

The reports were then analyzed with the [`sizospy`](https://www.nuget.org/packages/sizospy) .NET tool:

```shell
sizospy import --mstat src/XboxDevCLI/obj/Release/net11.0/osx-arm64/native/xbox.mstat --binary src/XboxDevCLI/bin/Release/net11.0/osx-arm64/native/xbox --output xbox-size.db
sizospy report -d xbox-size.db summary
```

`sizospy` finds the DGML and map files next to the MSTAT file. The sum of its categories
(27.6 MiB) is larger than the file, because type descriptors overlap the dehydrated data.

## Summary

The binary is **22.2 MiB**.

| Part | Size |
|------|------|
| Dehydrated runtime data | 4.0 MiB |
| The CLI's own code | 2.7 MiB |
| CoreLib | 1.9 MiB |
| Frozen objects | 1.7 MiB |
| Metadata | 1.2 MiB |
| MSAL, Azure.Identity, and Azure.Core | 940 KiB |
| System.Net | 908 KiB |
| Cryptography | 448 KiB |
| Stack-trace mapping | 430 KiB |
| OpenTelemetry | 352 KiB |

About 500 KiB of the CLI's own code is the source-generated JSON serialization contexts.
These figures predate setting `GenerationMode = JsonSourceGenerationMode.Metadata` on the
contexts. That setting stops generating serialization code the CLI doesn't use, and
reduces the binary by 178 KiB, to 22.0 MiB.

## Largest retainers

These are the methods that keep the most code in the binary. Removing one would remove
everything that only it reaches.

| Retainer | Size |
|----------|------|
| The `xbl` command factory | 1.2 MiB |
| `TelemetryService.Emit` | 1.0 MiB |
| The `playfab` command factory | 650 KiB |
| The `upgrade` command | 530 KiB |

## Optimizing for size

Publishing with `-p:OptimizationPreference=Size` was also measured:

| Setting | Size | Startup |
|---------|------|---------|
| Default | 22.2 MiB | 23.5 ms |
| `OptimizationPreference=Size` | 21.7 MiB | 23.4 ms |

It saves about 2%, so the build keeps the default setting.

## Where to look next

- `TelemetryService.Emit` retains about 1 MiB, more than any single command except `xbl`.
- The dehydrated runtime data, frozen objects, and metadata together take about 7 MiB.
  They grow with the number of types the CLI uses.
