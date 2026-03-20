using Avalonia.Controls;
using PonyTest.ViewModels;

namespace PonyTest;

public partial class MainWindow : Window
{
    private MainWindowViewModel viewModel;
    public MainWindow(MainWindowViewModel vm)
    {
        InitializeComponent();
        viewModel = vm;
        DataContext = viewModel;
    }
}