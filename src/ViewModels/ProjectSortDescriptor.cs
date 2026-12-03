// Represents a single configurable table sorting criterion.
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Controls.Tabular;

namespace KartProsjekt.ViewModels;

public sealed partial class ProjectSortDescriptor : ObservableObject
{
    public string PropertyName { get; }

    public string DisplayName { get; }

    [ObservableProperty]
    private SortDirection _direction;

    [ObservableProperty]
    private int _priority;

    // Initializes the sorting criterion.
    public ProjectSortDescriptor(
        string propertyName,
        string displayName,
        SortDirection direction,
        int priority)
    {
        PropertyName = propertyName;
        DisplayName = displayName;
        Direction = direction;
        Priority = priority;
    }
}
