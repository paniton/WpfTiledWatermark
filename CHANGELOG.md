# CHANGELOG.md
## Changelog

All notable changes to **WpfTiledWatermark** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-11-29
### Added
- Initial open-source release of **WpfTiledWatermark** built with **C# (.NET 8)** and **WPF** (`win-x64`).
- Staggered grid tiled text watermark rendering with live preview and customizable text, system font family, text color, font size, rotation angle, opacity, and horizontal/vertical spacing.
- Single and batch image loading for `.jpg`, `.jpeg`, and `.png` files via multi-select file dialogs and drag-and-drop, with a file list to switch previewed images.
- Smart save workflow: custom output file name (`.jpg` or `.png`) for a single image, and custom `.zip` archive packaging all watermarked images for multiple images.
- Automated GitHub Actions release workflow triggered by `v*.*.*` tags to build and attach a self-contained single-file Windows `.exe` (`./publish`) to GitHub Releases.
- **Apache License, Version 2.0** (`LICENSE`), copyright notice for **Panit Onpokaew** (2026), `README.md`, and attribution to **Gemini** as AI Agent assisting under human direction, review, and verification.