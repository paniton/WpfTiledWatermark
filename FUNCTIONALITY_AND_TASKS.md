# FUNCTIONALITY_AND_TASKS.md
## Functional Specification & Task Backlog for AI Agent — WpfTiledWatermark

> **Instruction to AI Agent:** Use this document together with `AGENT_MANIFEST.md`, `REVERSE_ENGINEERING_PROTOCOL.md`, `TARGET_ARCHITECTURE_RULES.md`, and `AGENT_MEMORY_LOG.md`. Pick tasks marked `[ ]`, verify behavior against existing code, and update `AGENT_MEMORY_LOG.md` as tasks are completed.

---

### 1. Project Context
- **Application:** `WpfTiledWatermark` (Windows Desktop App — C# / .NET 8 / WPF)
- **License & Copyright:** Apache License, Version 2.0 — Copyright 2026 Panit Onpokaew
- **AI Agent Attribution:** Gemini (under human direction, review, and verification)
- **Distribution:** Free source code and self-contained Windows `.exe` binary (`win-x64`) via GitHub Releases

---

### 2. Core Functional Specifications (Functionality)

#### F-01: Staggered Grid Tiled Text Watermark
- Render repeating text watermarks in a **staggered grid** pattern covering the entire image area without leaving uncovered corners after rotation.
- Support live preview updates when adjusting:
  - Watermark text
  - System font family
  - Text color
  - Font size
  - Rotation angle
  - Opacity
  - Horizontal and vertical spacing (step X / step Y)
- Preserve image resolution/quality and accurate DPI/DIP rendering.

#### F-02: Single & Batch Image Loading
- Support `.jpg`, `.jpeg`, and `.png` image files.
- Allow loading **1 file** or **multiple files at once** via multi-select file dialog and drag-and-drop.
- Provide a file list so the user can switch between loaded images to inspect the live watermark preview.

#### F-03: Smart Save / Export Behavior
- **Single image loaded (`count == 1`):** Prompt the user for a custom output file name and save the watermarked image as `.jpg` or `.png`.
- **Multiple images loaded (`count > 1`):** Prompt the user for a custom `.zip` archive file name and package all watermarked images into a single `.zip` file.

#### F-04: Automated GitHub Actions Release & Open-Source Compliance
- Trigger automated builds on version tags (`v*.*.*`) to produce a self-contained single-file Windows `.exe` in `./publish` and attach it to GitHub Releases so end users do not need a pre-installed .NET runtime.
- Maintain `README.md`, `LICENSE`, `NOTICE`, and AI Agent (**Gemini**) attribution consistently.

---

### 3. AI Agent Task Backlog

#### Phase 1: Verification & Baseline Audit
- `[ ]` **TASK-01 (Audit):** Inspect existing `.csproj`, `.xaml`, `.xaml.cs`, and `.github/workflows` files in the repository and compare actual behavior against `F-01` through `F-04` in `README.md`.
- `[ ]` **TASK-02 (Compliance Check):** Verify that `LICENSE`, `NOTICE` (Copyright 2026 Panit Onpokaew), `README.md`, and any UI About dialog accurately credit **Gemini** as AI Agent under human direction, review, and verification.

#### Phase 2: Robustness & Edge-Case Hardening
- `[ ]` **TASK-03 (Input & Error Handling):** Harden file loading (invalid extensions, missing files, corrupted images, duplicate file names inside ZIP archives) and display clear user-facing messages without crashing the UI.
- `[ ]` **TASK-04 (Resource & Stream Safety):** Audit `BitmapSource`, `MemoryStream`, `ZipArchive`, and file stream disposal during batch rendering and ZIP export to prevent memory leaks or file locks.

#### Phase 3: Optional Enhancements (Requires Human Approval)
- `[ ]` **TASK-05 (Async Batch Processing):** Evaluate and optionally implement async background processing with progress feedback when exporting many images into a `.zip` file while keeping the WPF UI responsive.
- `[ ]` **TASK-06 (Page / Canvas Presets):** Evaluate and optionally add page/canvas size presets (such as A4 or Letter) if full-page watermark layout is requested.

#### Phase 4: Release & Documentation Sync
- `[ ]` **TASK-07 (Docs & Release Readiness):** Keep `README.md`, `FUNCTIONALITY_AND_TASKS.md`, and `AGENT_MEMORY_LOG.md` synchronized whenever features, build flags, or release steps change.

---

### 4. Prompt Snippet for Assigning Tasks to AI Agent
> "Read `AGENT_MANIFEST.md`, `REVERSE_ENGINEERING_PROTOCOL.md`, `TARGET_ARCHITECTURE_RULES.md`, `FUNCTIONALITY_AND_TASKS.md`, and `AGENT_MEMORY_LOG.md`. Execute `[TASK-ID]` carefully, verify the result, and update `AGENT_MEMORY_LOG.md` and `FUNCTIONALITY_AND_TASKS.md`."