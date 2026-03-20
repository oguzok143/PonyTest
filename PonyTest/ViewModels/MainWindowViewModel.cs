using System;
using System.Collections.ObjectModel;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using PonyTest.Models;
using PonyTest.Views;

namespace PonyTest.ViewModels;

public partial class MainWindowViewModel : BaseViewModel
{
    private readonly IServiceProvider _serviceProvider;
    private readonly TestRepository _testRepository;
    public string Greeting { get; }

    public MainWindowViewModel(IServiceProvider serviceProvider,  TestRepository testRepository)
    {
        _serviceProvider = serviceProvider;
        _testRepository = testRepository;
        
        LoadTests();
    }
    
    
    [ObservableProperty]
    private ObservableCollection<Test> _tests;

    [ObservableProperty] 
    private string _userName;
    
    [ObservableProperty]
    private Test _selectedTest;
    
    [RelayCommand]
    public void LoadTests()
    {
        Tests = new ObservableCollection<Test>(_testRepository.GetAll());
    }

    [RelayCommand]
    public async void OpenTestWindow()
    {
        // var vm = _serviceProvider.GetRequiredService<TestWindowViewModel>();
        // var win = _serviceProvider.GetRequiredService<TestWindow>();
        if (_selectedTest is not null && _userName is not null)
        {
            var testvm = ActivatorUtilities.CreateInstance<TestWindowViewModel>(_serviceProvider, _selectedTest, _userName);
            var testwin =  ActivatorUtilities.CreateInstance<TestWindow>(_serviceProvider, testvm);
            testwin.DataContext = testvm;
            var main = (App.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime).MainWindow;
            await testwin.ShowDialog(main);
        }
    }
}