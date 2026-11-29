# ARCHITECTURE.md
## System Architecture & Data Flow — WpfTiledWatermark

### 1. System Overview
**WpfTiledWatermark** is a Windows desktop application built with **C# (.NET 8) and WPF** targeting `win-x64` for applying repeating **staggered grid text watermarks** to `.jpg`, `.jpeg`, and `.png` images.

### 2. Core Components
- **Presentation & Controls (`MainWindow.xaml`, `App.xaml`):**
  - Hosts the UI layout for file selection (multi-select dialog and drag-and-drop), loaded image list/switcher, live preview area, and watermark controls (text, system font family, text color, font size, rotation angle, opacity, horizontal spacing, and vertical spacing).
- **Tiled Watermark Renderer & Preview Engine:**
  - Calculates grid coordinates in a staggered pattern across image dimensions using the selected font family, color, font size, rotation angle, opacity, and X/Y spacing, updating the live preview as inputs change.
- **File Loader & Export Handler:**
  - Loads `.jpg`, `.jpeg`, and `.png` files for single or multi-image sessions, switching the active image for preview.
  - Routes export to a single output file (`.jpg` or `.png`) when one image is loaded, or a `.zip` archive containing all watermarked images when multiple images are loaded.
- **Release Workflow (`.github/workflows/release.yml`):**
  - Runs on `v*.*.*` version tags to restore, build in `Release` mode, publish a self-contained single-file `win-x64` executable to `./publish`, and attach it to GitHub Releases.

### 3. End-to-End Execution Flow
1. **Load Images:** Users add one or more `.jpg`, `.jpeg`, or `.png` files via file dialog or drag-and-drop and choose an image from the list to preview.
2. **Adjust Watermark:** Users modify text, system font family, text color, font size, rotation angle, opacity, or horizontal/vertical spacing, updating the staggered grid preview.
3. **Save Output:** Users save a single image with a custom name (`.jpg`/`.png`) or save multiple images with a custom `.zip` file name.
4. **Publish Release:** Pushing a `v*.*.*` tag triggers GitHub Actions to build and attach the self-contained Windows `.exe`.