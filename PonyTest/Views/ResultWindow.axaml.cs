using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using PonyTest.ViewModels;

namespace PonyTest.Views;

public partial class ResultWindow : Window
{
    private ResultWindowViewModel viewModel;
    public ResultWindow(ResultWindowViewModel vm)
    {
        InitializeComponent();
        viewModel = vm;
        DataContext = viewModel;
    }
}