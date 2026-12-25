using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

/// <summary>A numbered pagination button.</summary>
public partial class PageLink(int number, ICommand goToPageCommand) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AccessibleName))]
    private bool _isCurrent;

    public int Number => number;

    public ICommand GoToPageCommand => goToPageCommand;

    public string AccessibleName => IsCurrent ? $"Page {Number}, current page" : $"Page {Number}";
}
