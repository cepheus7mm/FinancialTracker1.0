using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FinancialTracker.Wpf.Presentation.Mvvm;

/// <summary>
/// Provides thread-affine property-change notification support for WPF view models.
/// View models must marshal UI-bound updates to the UI thread themselves.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    /// <summary>
    /// Occurs synchronously when a public property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Updates a backing field only when the new value differs, then raises a property notification.
    /// </summary>
    /// <typeparam name="T">The property value type.</typeparam>
    /// <param name="field">The backing field to update.</param>
    /// <param name="value">The proposed property value.</param>
    /// <param name="propertyName">The property name supplied by the caller or compiler.</param>
    /// <returns>True when the value changed; otherwise false.</returns>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    /// <summary>
    /// Raises a property notification synchronously on the calling thread.
    /// </summary>
    /// <param name="propertyName">The property name to notify.</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
