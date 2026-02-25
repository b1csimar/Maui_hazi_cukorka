using System.Collections.ObjectModel;

namespace MauiCukorka;

public partial class Riport : ContentPage
{
    private ObservableCollection<Order> orders = [];

    public Riport()
    {
        InitializeComponent();
        OrdersView.ItemsSource = orders;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private void LoadData()
    {
        FileService.ReadOrdersFile();
        
        orders.Clear();
        
        foreach (var order in FileService.Orders.OrderByDescending(o => o.OrderDate))
        {
            orders.Add(order);
        }

        if (FileService.Orders.Count > 0)
        {
            NoOrdersLabel.IsVisible = false;
            
            TotalOrdersLabel.Text = $"Összes rendelés: {FileService.Orders.Count} db";
            
            int totalRevenue = FileService.Orders.Sum(o => o.TotalPrice);
            TotalRevenueLabel.Text = $"Összes bevétel: {totalRevenue:N0} Ft";
            
            var mostPopular = FileService.Orders
                .GroupBy(o => o.SugarName)
                .Select(g => new { Name = g.Key, TotalQuantity = g.Sum(o => o.Quantity) })
                .OrderByDescending(x => x.TotalQuantity)
                .FirstOrDefault();
            
            if (mostPopular != null)
            {
                MostPopularLabel.Text = $"Legnépszerûbb cukorka: {mostPopular.Name} ({mostPopular.TotalQuantity} db)";
            }
        }
        else
        {
            NoOrdersLabel.IsVisible = true;
            TotalOrdersLabel.Text = "Összes rendelés: 0 db";
            TotalRevenueLabel.Text = "Összes bevétel: 0 Ft";
            MostPopularLabel.Text = "Legnépszerûbb cukorka: -";
        }
    }
}