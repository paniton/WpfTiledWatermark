# WpfTiledWatermark

An open-source Windows desktop application built with **C# (.NET 8) and WPF** for applying repeating **tiled (staggered grid) text watermarks** across images. It supports `.jpg`, `.jpeg`, and `.png` files, and is distributed free of charge—both source code and binaries—via GitHub under the **Apache License, Version 2.0**.

## Key Features

* **Tiled Text Watermark (Staggered Grid):** Renders repeating text watermarks in a staggered pattern across the image with customizable text, system font family, text color, font size, rotation angle, opacity, and horizontal/vertical spacing, complete with a live preview.
* **Single & Batch Image Loading:** Supports `.jpg`, `.jpeg`, and `.png` files via multi-select file dialogs or drag-and-drop, with a file list to switch between loaded images for previewing.
* **Smart Save Behavior:**
* **Single image:** Prompts for a custom output file name and saves as `.jpg` or `.png`.
* **Multiple images:** Prompts for a custom `.zip` file name and packages all watermarked images into a single ZIP archive.


* **Automated GitHub Actions Releases:** Builds a self-contained Windows `.exe` binary automatically when a version tag (`v*.*.*`) is pushed and attaches it to GitHub Releases.

## Building from Source

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows, then run:

```bash
dotnet restore
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish

```

## Downloading Binaries

Self-contained `.exe` releases are available free of charge on the **Releases** page on GitHub without requiring a pre-installed .NET runtime.

## License & Attribution

* **Copyright & License:** Copyright 2026 Panit Onpokaew. Licensed under the **Apache License, Version 2.0**. See the `LICENSE` and `NOTICE` files for full terms and notices.
* **AI Agent Attribution:** Project structure, source code, and workflow configurations were designed, developed, and refined with the assistance of an AI Agent (**Gemini**), under human direction, review, and verification.