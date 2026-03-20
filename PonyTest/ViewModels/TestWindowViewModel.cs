using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PonyTest.Models;

namespace PonyTest.ViewModels;

public partial class TestWindowViewModel : BaseViewModel
{
    private readonly IServiceProvider _serviceProvider;
    private readonly QuestionRepository _questionRepository;

    private Dictionary<int, int> answers = new Dictionary<int, int>();
    [ObservableProperty] private bool _isAnswerA;
    [ObservableProperty] private bool _isAnswerB;
    [ObservableProperty] private bool _isAnswerC;

    public TestWindowViewModel(IServiceProvider serviceProvider, QuestionRepository questionRepository, Test test, string userName)
    {
        _serviceProvider = serviceProvider;
        _questionRepository = questionRepository;

        SelectedTest = test;
        UserName = userName;

        LoadQuestions();

        CurrentQuestion = Questions[0];
    }

    [ObservableProperty] private ObservableCollection<Question> _questions;

    [ObservableProperty] private Test _selectedTest;

    [ObservableProperty] private string _userName;

    [ObservableProperty] private Question _currentQuestion;

    private int _currentIndex;

    [RelayCommand]
    public void LoadQuestions()
    {
        Questions = new ObservableCollection<Question>(_questionRepository.GetAll()
            .Where(question => question.TestId == _selectedTest.Id));
    }

    [RelayCommand]
    public void BackCommand()
    {
        if (_currentIndex <= 0)
            return;
        
        CurrentQuestion = Questions[--_currentIndex];
        SetAnswers();
    }

    [RelayCommand]
    public void NextCommand()
    {
        if (_currentIndex >= Questions.Count )
            return;
        
        if (IsAnswerA)
            answers[_currentIndex]= 1;
        else if (IsAnswerB)
            answers[_currentIndex]= 2;
        else if (IsAnswerC)
            answers[_currentIndex]= 3;
        CurrentQuestion = Questions[++_currentIndex];
        SetAnswers();
    }

    [RelayCommand]
    public void SetAnswers()
    {
        IsAnswerA = false;
        IsAnswerB = false;
        IsAnswerC = false;

        if (answers.Count > _currentIndex)
        {
            if (answers[_currentIndex] == 1)
                IsAnswerA = true;
            if (answers[_currentIndex] == 2)
                IsAnswerB = true;
            if (answers[_currentIndex] == 3)
                IsAnswerC = true;

        }
    }
}