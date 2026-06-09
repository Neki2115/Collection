using Microsoft.Maui.Controls;
using Collection.Models;
using Collection.Services;
using System.Collections.ObjectModel;

namespace Collection.Views;

public partial class MainPage : ContentPage
{
    public ObservableCollection<MyCollection> Collections => DataService.Collections;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
        DataService.Load();
    }

    private async void OnAddCollection(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddCollectionPage());
    }

    private async void OnCollectionSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is MyCollection selected)
        {
            await Navigation.PushAsync(new CollectionDetailsPage(selected));
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
