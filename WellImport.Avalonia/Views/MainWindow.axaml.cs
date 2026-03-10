using Avalonia.Controls;
using WellImport.Avalonia.ViewModels;

namespace WellImport.Avalonia.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        if (DataContext is MainViewModel vm)
            vm.StorageProvider = StorageProvider;
    }
}
