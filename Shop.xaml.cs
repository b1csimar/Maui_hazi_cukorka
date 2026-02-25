using System.Collections.ObjectModel;

namespace MauiCukorka;

public partial class Shop : ContentPage
{
    private ObservableCollection<Sugar> sugars = [];

    public Shop()
    {
        InitializeComponent();
        SugarsView.ItemsSource = sugars;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private void LoadData()
    {
        FileService.ReadSugarsFile();
        
        sugars.Clear();
        foreach (var sugar in FileService.Sugars.Where(s => s.Quantity > 0))
        {
            sugars.Add(sugar);
        }
    }

    private async void OnOrderClicked(object sender, EventArgs e)
    {
        var sugar = (Sugar)((Button)sender).BindingContext;

        string result = await DisplayPromptAsync(
            "Rendelés",
            $"Hány darab {sugar.Name}-t szeretnél rendelni? (Készlet: {sugar.Quantity} db)",
            "Rendel",
            "Mégse",
            keyboard: Keyboard.Numeric);

        if (string.IsNullOrWhiteSpace(result))
            return;

        if (!int.TryParse(result, out int quantity) || quantity <= 0)
        {
            await DisplayAlert("Hiba", "Érvénytelen mennyiség!", "OK");
            return;
        }

        if (quantity > sugar.Quantity)
        {
            await DisplayAlert("Hiba", "Nincs elegendõ készlet!", "OK");
            return;
        }

        FileService.ReadOrdersFile();
        
        int newId = FileService.Orders.Count > 0 ? FileService.Orders.Max(o => o.Id) + 1 : 1;
        
        var order = new Order
        {
            Id = newId,
            SugarName = sugar.Name,
            Quantity = quantity,
            OrderDate = DateTime.Now,
            TotalPrice = sugar.Price * quantity
        };

        FileService.Orders.Add(order);
        FileService.SaveOrdersToFile();

        sugar.Quantity -= quantity;
        FileService.SaveSugarsToFile();

        await DisplayAlert("Sikeres rendelés", 
            $"{quantity} db {sugar.Name} rendelve!\nVégösszeg: {order.TotalPrice} Ft", 
            "OK");

        LoadData();
    }
}