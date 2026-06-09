using Microsoft.Maui.Controls;
using Collection.Models;
using Collection.Services;

namespace Collection.Views;

public partial class CollectionDetailsPage : ContentPage
{
    MyCollection CurrentCollection { get; set; }

    public CollectionDetailsPage(MyCollection collection)
    {
        InitializeComponent();
        CurrentCollection = collection;
        BindingContext = CurrentCollection;
    }

    private async void OnAddItem(object sender, EventArgs e)
    {
        var newItem = new CollectionItem();
        await Navigation.PushAsync(new EditItemPage(CurrentCollection, newItem, true));
    }

    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CollectionItem item)
        {
            await Navigation.PushAsync(new EditItemPage(CurrentCollection, item, false));
            ((CollectionView)sender).SelectedItem = null;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        DataService.Save(CurrentCollection);
    }
}
