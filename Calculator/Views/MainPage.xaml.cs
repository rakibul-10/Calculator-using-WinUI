using Calculator.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace Calculator.Views;

public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel
    {
        get;
    }

    public MainPage()
    {
        this.InitializeComponent();

        ViewModel = App.GetService<MainViewModel>();

        this.DataContext = ViewModel;
    }
}