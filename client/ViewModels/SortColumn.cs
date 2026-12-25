using System.Windows.Input;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

/// <summary>A clickable table header and its current sort state.</summary>
public partial class SortColumn(string label, string key, ParcelSortField sortField, ICommand sortCommand)
    : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AccessibleName))]
    private bool _isActive;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AccessibleName))]
    private bool _isDescending;

    public string Label => label;

    /// <summary>Column name shown in the "Ordered by" badge.</summary>
    public string Key => key;

    public ParcelSortField Field => sortField;

    public ICommand SortCommand => sortCommand;

    public string AccessibleName => (IsActive, IsDescending) switch
    {
        (false, _) => $"{Label}, not sorted",
        (true, false) => $"{Label}, sorted ascending",
        (true, true) => $"{Label}, sorted descending",
    };
}
