# CONTRIBUTING.md
## Contributing to WpfTiledWatermark

Thank you for your interest in **WpfTiledWatermark**! Contributions, bug reports, and feature suggestions are welcome.

### 1. Project & Licensing Terms
- **License:** All contributions to this repository are made under the **Apache License, Version 2.0** (`LICENSE`).
- **Copyright & Attribution:** Copyright 2026 **Panit Onpokaew**. Please preserve existing license headers, `NOTICE` entries, and attribution notes.
- **AI Assistance:** If you use AI tools or agents when preparing changes, review and verify all generated code and documentation carefully before submitting, and document significant AI assistance transparently where appropriate.

### 2. Local Development & Build Prerequisites
- Windows OS (`win-x64`)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git / GitHub Desktop

To restore, build, and publish a self-contained single-file binary locally:

```bash
dotnet restore
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish