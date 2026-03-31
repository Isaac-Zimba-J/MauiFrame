# Changelog

All notable changes to MauiFrame are documented here.
Format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).
Versioning follows [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.0.0] - 2026-03-29

### Added
- `MauiFrame.Core` package with zero MAUI UI dependencies
  - `INavigationService` — Shell navigation abstraction
  - `IMessageService` — user notification abstraction (alert, confirm, toast)
  - `IErrorHandler` — pluggable error pipeline
  - `IViewModelLifecycle` — page lifecycle contract
  - `IViewModelBase` — marker interface for DI scanning
  - `BaseViewModel` — full-featured base with ExecuteSafelyAsync, lifecycle, retry
  - `MauiFrameCoreOptions` — configuration object
- `MauiFrame` package with MAUI implementations
  - `ShellNavigationService` — Shell.Current-based navigation (main thread safe)
  - `AlertMessageService` — DisplayAlert + CommunityToolkit.Maui Toast
  - `DefaultErrorHandler` — logs and passes through to UI error state
  - `BasePage<TViewModel>` — generic page with automatic lifecycle wiring
  - `MauiFrameOptions` — full configuration surface
  - `UseMauiFrame()` — MauiAppBuilder extension entry point
- GitHub Actions CI (build + test on every PR)
- GitHub Actions publish workflow (triggered on GitHub Release)
- Comprehensive unit tests for BaseViewModel
- Fake test doubles: FakeNavigationService, FakeMessageService, FakeErrorHandler

[Unreleased]: https://github.com/yourusername/MauiFrame/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/yourusername/MauiFrame/releases/tag/v1.0.0
