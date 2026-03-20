using System;
using System.Collections.Generic;
using PonyTest.Models;

namespace PonyTest.ViewModels;

public class ResultWindowViewModel : BaseViewModel
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ResultRepository _resultRepository;

    public ResultWindowViewModel(IServiceProvider serviceProvider, ResultRepository resultRepository, string userName, Test test, Dictionary<int, int> answers)
    {
        _serviceProvider = serviceProvider;
        _resultRepository = resultRepository;
        
        
    }

}