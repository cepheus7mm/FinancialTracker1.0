# AGENT-005 Theme Infrastructure

## Resource Responsibilities

- `Resources/Styles/DesignTokens.xaml` owns shared layout, typography, and control tokens.
- `Resources/Styles/ControlStyles.xaml` owns shared control styles and uses `DynamicResource` for theme-dependent values.
- `Resources/Themes/Light.xaml` and `Resources/Themes/Dark.xaml` expose the same semantic brush keys: `SurfaceBrush`, `PrimaryTextBrush`, `SecondaryTextBrush`, `AccentBrush`, `AccentHoverBrush`, `AccentPressedBrush`, `AccentTextBrush`, `BorderBrush`, `FocusBrush`, `DisabledBackgroundBrush`, and `DisabledTextBrush`.
- `App.xaml` merges shared tokens, one dedicated theme dictionary, and shared control styles in that order.

## Mode Behavior

`AppearanceMode` distinguishes the selected mode (`Light`, `Dark`, or `System`) from `EffectiveAppearance` (`Light` or `Dark`). A new session selects `System`. Light and Dark remain explicit regardless of later Windows preference notifications. System resolves the Windows application theme from `AppsUseLightTheme` under `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize`; if the preference cannot be read, it deterministically falls back to Light and writes a trace warning.

Theme changes replace only the dedicated theme ResourceDictionary. Existing windows, ViewModels, navigation state, and control trees are preserved.

## DI and Lifecycle

`IWindowsThemePreference`, `IThemeResourceApplier`, and `IThemeService` are registered as application-scoped singleton services in `WpfServiceCollectionExtensions`. Startup resolves `IThemeService` before creating and displaying `MainWindow`, then the composition root owns the service and disposes it during application shutdown. `WindowsThemePreference` unsubscribes from `SystemEvents.UserPreferenceChanged` during disposal. The WPF resource adapter marshals replacements to the application dispatcher.

## AGENT-006 Integration Boundary

AGENT-006 may apply a loaded preference through `IThemeService.ChangeMode(AppearanceMode mode)` during startup, before `MainWindow` becomes visible. AGENT-005 does not read or write settings and does not invent a persistence contract. `SelectedMode`, `EffectiveAppearance`, and their change events are available for settings UI and tests.
