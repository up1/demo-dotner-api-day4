using Avalonia.Controls;

namespace Client.Views;

public partial class ParcelSearchView : UserControl
{
    public ParcelSearchView()
    {
        InitializeComponent();
        Loaded += (_, _) => ParcelNoBox.Focus();
    }
}
