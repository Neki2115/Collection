using Microsoft.Maui.Controls;
using Collection.Models;
using Collection.Services;

namespace Collection.Views;

public partial class AddCollectionPage : ContentPage
{
    public AddCollectionPage()
    {
        InitializeComponent();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var title = TitleEntry.Text?.Trim();
        var type = TypeEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(type))
        {
            await DisplayAlert("B³¹d", "Wype³nij wszystkie pola", "OK");
            return;
        }

        var newCollection = new MyCollection { Title = title, Type = type };
        DataService.Collections.Add(newCollection);
        DataService.Save(newCollection);

        await Navigation.PopAsync();
    }
}
