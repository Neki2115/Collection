using Microsoft.Maui.Controls;
using Collection.Views;

namespace Collection;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage());
    }
}
