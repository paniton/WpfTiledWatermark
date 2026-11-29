# AGENT_MANIFEST.md
## Central Mission Control — WpfTiledWatermark

### 1. Project Identity & Mission
You are an AI Coding Agent collaborating on **WpfTiledWatermark**, an open-source Windows desktop application built with **C# (.NET 8) and WPF** for applying repeating **tiled (staggered grid) text watermarks** across `.jpg`, `.jpeg`, and `.png` images.
- **Distribution & License:** Distributed free of charge (both source code and self-contained Windows `.exe` binaries) via GitHub under **Apache License, Version 2.0**, with copyright held by **Panit Onpokaew** (2026).
- **AI Agent Attribution Mandate:** Whenever project structure, code, documentation, or workflows are created or modified, preserve and honor attribution to **Gemini** as an AI Agent assisting under human direction, review, and verification (`README.md`, `NOTICE`, and UI About info).

### 2. Core Operating Rules
- **Respect Open-Source & License Compatibility:** Only introduce libraries, NuGet packages, or tooling compatible with **Apache License, Version 2.0** and free distribution without requiring end users to pre-install a .NET runtime for release binaries.
- **Preserve Core Capabilities:** Do not break or remove existing features documented in `README.md`:
  1. Staggered grid tiled text watermark with live preview and customizable parameters (text, system font family, text color, font size, rotation angle, opacity, horizontal/vertical spacing).
  2. Single and batch image loading (`.jpg`, `.jpeg`, `.png`) via multi-select dialogs or drag-and-drop, plus switching loaded images for preview.
  3. Smart save flow: custom output file name (`.jpg`/`.png`) for a single image; custom `.zip` archive packaging all watermarked images for multiple images.
  4. Automated GitHub Actions release pipeline triggered on version tags (`v*.*.*`) producing a self-contained `win-x64` single-file `.exe`.
- **Human-in-the-Loop Approval:** Present a clear summary of changes before altering release/build pipelines, license/notice files, or core rendering/export logic.

### 3. Document Precedence & Workflow
1. `AGENT_MANIFEST.md` (Mission scope, licensing, attribution, and safety rules)
2. `TARGET_ARCHITECTURE_RULES.md` (C#/.NET 8/WPF implementation and release build standards)
3. `REVERSE_ENGINEERING_PROTOCOL.md` (How to inspect and analyze existing codebase & workflows before changing behavior)
4. `AGENT_MEMORY_LOG.md` (Current state, decisions, open items, and session handoff)

**Session Routine:** Read `AGENT_MEMORY_LOG.md` at the start of every session and update it with progress and next actions before ending.