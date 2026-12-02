# Task Execution Log: MacOS Tahoe 1-Draw-Call Optimization

- **Branch**: `perf/macos-tahoe-draw-calls` (branched from `develop`)
- **Date**: 2026-12-02
- **Status**: Completed & Verified

## 1. Root Cause Diagnosis (`UIRenderDevice` & `RenderTree`)
Live Play Mode inspection of `MacOSTahoeView` revealed `7` draw calls (`drawRangeCount = 7`, `drawRangeCallCount = 8`, `stencilRefChanges = 5`) in the default view and `21` draw calls (`stencilRefChanges = 17`) under `Open All`:
1. `.tahoe-window-stage` (`border-radius: 20px; overflow: hidden;`) forced a stencil push/pop (`+2 DC`).
2. `.tahoe-floating-window` (`border-radius: 18px; overflow: hidden;`) forced a nested stencil push/pop per open window (`+2 DC` to `+14 DC`).
3. Two `<ui:ScrollView>` controls (`tahoe-list-scroll`, `tahoe-inv100-scroll`) emitted `PushView`/`PopView` scissor clips (`+2 DC` each) and pulled built-in arrow icons into a `64x32` `UIR Dynamic Atlas` page.

## 2. Architecture & Changes
Keeping business logic in services/math utilities and View/ViewModel thin:
- **Math & Business State**:
  - Added [VirtualScrollMath.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Common/VirtualScrollMath.cs) for pure row clamping, stepping, normalized scroll mapping, and thumb metrics.
  - Extended [TahoeDesktopService.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Services/TahoeDesktopService.cs) (`ITahoeDesktopService`) with row-based virtual scroll commands (`ScrollRecycledList`, `SetRecycledListScrollNormalized`, `ScrollInv100`, `SetInv100ScrollNormalized`), catalog-backed viewport sizing, and `UpdateState(...)`.
  - Added thin command forwarders in [MacOSTahoeViewModel.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Tahoe/MacOSTahoeViewModel.cs).
- **Reusable Zero-Alloc UI Wrappers**:
  - Added [VirtualViewportController.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Common/VirtualViewportController.cs) handling pooled slots, `WheelEvent`, custom track/thumb pointer capture dragging, and thumb layout sync.
  - Added [FloatingWindowDragController.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Common/FloatingWindowDragController.cs) encapsulating window focus, drag capture, and full-height (`win.layout.height`) stage clamping on drag and stage resize.
  - Added [FixedTextSlotGroup.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Common/FixedTextSlotGroup.cs) with zero-`AllocPage` post-style vertex tint refresh (`RefreshRenderedTints()`), fixing stale white `FixedTextSlot` vertex tints when switching from `Tahoe Dark` to `Tahoe White`.
  - Added `#if UNITY_EDITOR` zero-alloc [UiToolkitDrawCallSampler.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Benchmark/UiToolkitDrawCallSampler.cs) and updated [BenchmarkTelemetryService.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Benchmark/BenchmarkTelemetryService.cs) (`Count > 0` guard + Editor `UIRenderDevice.GatherDrawStatistics().drawRangeCallCount` sampling) so the telemetry pill accurately reports `DC: 1` instead of Editor GUI repaint spikes (`0 - 92`).
- **View, UXML & USS**:
  - Removed `overflow: hidden` from `.tahoe-shell`, `.tahoe-nav-label`, `.tahoe-window-stage`, and `.tahoe-floating-window` in [MacOSTahoe.uss](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/UI/Styles/MacOSTahoe.uss), and styled the custom rounded scrollbar tracks/thumbs.
  - Replaced both `<ui:ScrollView>` controls in [MacOSTahoeView.uxml](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/UI/Views/MacOSTahoeView.uxml) with virtualized viewport shells (`7` pooled rows instead of `60`, `20` pooled inventory slots instead of `100`).
  - Simplified [MacOSTahoeView.cs](file:///e:/GIT/SUIF_APPEARENCE/Assets/Showcase/Scripts/Tahoe/MacOSTahoeView.cs) to thin binding and slot wiring.

## 3. Verification
- **Compilation**: `recompile` succeeded (`0` errors).
- **EditMode Tests**: `25/25` tests in `Showcase.Tests` passed (`ShowcaseHubAndTahoeTests`, including new virtual scroll & thumb math tests).
- **Play Mode Profiling (`UIRenderDevice.GatherDrawStatistics()`)**:
  - Default (`Virtualized Recycled List`): `drawRangeCallCount = 1`, `materialSetCount = 1`, `stencilRefChanges = 1` (down from `7 DC`).
  - `Open All` (all 7 windows + both virtual viewports): `drawRangeCallCount = 1`, `materialSetCount = 1`, `stencilRefChanges = 1`, `drawCommandCount = 341` (down from `21 DC`, `934` commands).
- **Visual Verification (`game_view` 1920x1080)**: Inspected `Tahoe Dark`, `Tahoe White`, `Tahoe Indigo` (scrolled list + scrolled 100-item inventory), and `Open All` — crisp text, accurate theme tinting, and clean alignment confirmed.
