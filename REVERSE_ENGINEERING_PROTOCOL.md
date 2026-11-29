# REVERSE_ENGINEERING_PROTOCOL.md
## Legacy & Existing Code Inspection Protocol — WpfTiledWatermark

### 1. Purpose
Define how to inspect and verify existing source code, XAML views, export logic, documentation, and GitHub Actions workflows in **WpfTiledWatermark** before making modifications or adding features.

### 2. Inspection Areas
When analyzing existing files in the repository, trace and verify:

1. **Image Loading & Preview Behavior:**
   - How `.jpg`, `.jpeg`, and `.png` files are filtered and loaded via multi-select dialogs or drag-and-drop.
   - How the active image is selected from the loaded list and rendered in the live preview.
2. **Staggered Grid Watermark Calculation:**
   - How watermark text, system font family, text color, font size, rotation angle, opacity, and horizontal/vertical spacing are applied across the image area.
   - How parameter changes refresh the preview and final output image.
3. **Single vs. Batch Save Flow:**
   - How single-image export prompts for a custom file name (`.jpg` or `.png`) versus multi-image export prompting for a custom `.zip` archive name containing all watermarked images.
4. **Build & Release Workflow Alignment:**
   - How `.github/workflows/release.yml` responds to `v*.*.*` tags, runs `dotnet restore`, `dotnet build -c Release`, and publishes a self-contained `win-x64` single-file `.exe` to `./publish` without requiring end users to pre-install a .NET runtime.
5. **License & Attribution Alignment:**
   - Whether `README.md`, `LICENSE`, `NOTICE` (`Copyright 2026 Panit Onpokaew`), and references to **Gemini** as AI Agent under human direction, review, and verification remain consistent.

### 3. Findings & Ambiguity Handling
- Base all findings strictly on observed files, methods, XAML bindings, and workflow definitions rather than assumptions.
- Record unclear behavior, edge cases, or mismatches as `[NEEDS_CLARIFICATION]` in `AGENT_MEMORY_LOG.md` before changing existing logic.