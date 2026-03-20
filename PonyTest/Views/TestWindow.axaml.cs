using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using PonyTest.ViewModels;

namespace PonyTest.Views;

public partial class TestWindow : Window
{
    private TestWindowViewModel viewModel;
    public TestWindow(TestWindowViewModel vm)
    {
        InitializeComponent();
        viewModel = vm;
        DataContext = viewModel;
    }
}