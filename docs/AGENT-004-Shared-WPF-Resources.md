# Shared WPF Resources

## Merge Order

`App.xaml` merges the dictionaries in this order:

1. `Resources/Styles/DesignTokens.xaml`
2. `Resources/Styles/ControlStyles.xaml`

Later dictionaries may reference keys from earlier dictionaries. Future theme dictionaries should be placed after `DesignTokens.xaml` and before `ControlStyles.xaml` if they replace semantic brush keys.

## Resource Keys

Brush keys use semantic names: `SurfaceBrush`, `PrimaryTextBrush`, `SecondaryTextBrush`, `AccentBrush`, `AccentHoverBrush`, `AccentPressedBrush`, `AccentTextBrush`, `BorderBrush`, `FocusBrush`, `DisabledBackgroundBrush`, and `DisabledTextBrush`.

Spacing keys use `SpacingSmall`, `SpacingMedium`, and `SpacingLarge`. Font keys use `StandardFontFamily`, `FontSizeSmall`, `FontSizeStandard`, and `FontSizeHeading`. Control tokens use `ControlCornerRadius`, `ControlBorderThickness`, and `ControlPadding`.

## Extension Convention

Use `DynamicResource` for theme-dependent brushes and semantic style values. Use `StaticResource` only for resources that are not intended to change at runtime.

## Style Convention

`ControlStyles.xaml` owns baseline styles for `Button`, `TextBox`, `ComboBox`, `DataGrid`, `ListView`, and `Label`. Feature views should consume these implicit styles or the named `HeadingTextStyle` and `SecondaryTextStyle` keys rather than duplicate control styles.
