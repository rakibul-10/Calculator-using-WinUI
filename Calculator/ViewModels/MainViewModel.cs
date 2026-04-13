using CommunityToolkit.Mvvm.ComponentModel;
using Calculator.Helpers;
using System.Windows.Input;
using System;

namespace Calculator.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private string _display = "0";

    public string Display
    {
        get => _display;
        set => SetProperty(ref _display, value);
    }

    public ICommand ButtonCommand
    {
        get;
    }

    private double _current = 0;
    private string _operator = "";
    private bool _isNew = true;

    public MainViewModel()
    {
        ButtonCommand = new RelayCommand(OnButtonClick);
    }

    private void OnButtonClick(object param)
    {
        string val = param.ToString();

        if (char.IsDigit(val, 0))
        {
            if (_isNew)
            {
                Display = val;
                _isNew = false;
            }
            else
            {
                Display += val;
            }
        }
        else if (val == "C")
        {
            Display = "0";
            _current = 0;
            _operator = "";
            _isNew = true;
        }
        else if (val == "=")
        {
            Calculate();
        }
        else
        {
            _current = double.Parse(Display);
            _operator = val;
            _isNew = true;
        }
    }

    private void Calculate()
    {
        double second = double.Parse(Display);

        switch (_operator)
        {
            case "+": Display = (_current + second).ToString(); break;
            case "-": Display = (_current - second).ToString(); break;
            case "*": Display = (_current * second).ToString(); break;
            case "/": Display = (_current / second).ToString(); break;
        }

        _isNew = true;
    }
}