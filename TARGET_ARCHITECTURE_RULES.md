# TARGET_ARCHITECTURE_RULES.md
## Mandatory Rules & Constraints — WpfTiledWatermark

### 1. Runtime & Distribution Constraints
- **Target Stack:** Must remain a C# / .NET 8 WPF Windows application (`win-x64`).
- **Zero-Runtime Requirement:** Release `.exe` builds must remain self-contained single-file binaries (`--self-contained true`, `PublishSingleFile=true`, `IncludeNativeLibrariesForSelfExtract=true`) so end users can run them directly without installing a .NET runtime.

### 2. Functional & Behavior Rules
- **Staggered Grid Integrity:** Changes to rendering or preview must preserve repeating staggered grid text watermarks and support text, system font family, text color, font size, rotation angle, opacity, and horizontal/vertical spacing with live preview.
- **Supported Formats & Multi-File Selection:** Must continue supporting `.jpg`, `.jpeg`, and `.png` via multi-select dialogs and drag-and-drop, plus switching loaded images for preview.
- **Smart Save Rules:**
  - **Single image:** Must prompt for a custom output file name and save as `.jpg` or `.png`.
  - **Multiple images:** Must prompt for a custom `.zip` file name and package all watermarked images into a single `.zip` file.

### 3. Code Quality, CI/CD & Compliance Rules
- **Resource & Error Safety:** Properly dispose image streams/bitmaps and ZIP resources during batch processing, avoid hardcoded local machine paths, and handle invalid inputs or I/O errors cleanly.
- **Release Pipeline Stability:** Keep `dotnet restore`, `dotnet build -c Release`, and the `v*.*.*` tag release publish workflow (`./publish`) working without breaking automated binary releases.
- **Apache 2.0 & Attribution:** Keep code and dependencies compatible with **Apache License, Version 2.0**, retain `LICENSE` and `NOTICE` (`Copyright 2026 Panit Onpokaew`), and preserve attribution to **Gemini** as AI Agent assisting under human direction, review, and verification in `README.md` and `NOTICE`.