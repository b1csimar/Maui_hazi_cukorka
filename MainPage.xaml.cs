using System.Collections.ObjectModel;

namespace MauiCukorka;

public partial class MainPage : ContentPage
{
    private ObservableCollection<Sugar> sugars = [];

    public MainPage()
    {
        InitializeComponent();

        SugarsView.ItemsSource = sugars;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        LoadData();
    }

    private async void OnAddNewClickedAsync(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Edit");
    }

    private void OnDeleteClickedAsync(object? sender, EventArgs e)
    {
        var sugar = (Sugar)((Button)sender).BindingContext;

        FileService.Sugars.Remove(sugar);
        FileService.SaveSugarsToFile();

        LoadData();
    }

    private async void OnEditClickedAsync(object? sender, EventArgs e)
    {
        var sugar = (Sugar)((Button)sender).BindingContext;

        await Shell.Current.GoToAsync("Edit", new ShellNavigationQueryParameters { { "Id", sugar.Id } });
    }

    private void LoadData()
    {
        FileService.ReadSugarsFile();

        sugars.Clear();

        foreach (var sugar in FileService.Sugars)
            sugars.Add(sugar);
    }
}
