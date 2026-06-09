using Microsoft.Maui.Controls;
using Collection.Models;
using Collection.Services;

namespace Collection.Views;

public partial class EditItemPage : ContentPage
{
    MyCollection ParentCollection { get; }
    public CollectionItem EditingItem { get; }

    bool IsNewItem { get; }
    public bool IsExistingItem => !IsNewItem;

    public EditItemPage(MyCollection collection, CollectionItem item, bool isNew)
    {
        InitializeComponent();
        ParentCollection = collection;
        EditingItem = item;
        IsNewItem = isNew;
        BindingContext = this;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (IsNewItem)
            ParentCollection.Items.Add(EditingItem);

        DataService.Save(ParentCollection);
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (!IsNewItem)
            ParentCollection.Items.Remove(EditingItem);

        DataService.Save(ParentCollection);
        await Navigation.PopAsync();
    }
}
