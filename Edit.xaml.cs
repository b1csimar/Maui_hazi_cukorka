namespace MauiCukorka;

public partial class Edit : ContentPage, IQueryAttributable
{
	private Sugar sugar;

    public Edit()
	{
		InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        query.TryGetValue("Id", out var idObject);
        var id = (int)(idObject ?? 0);

        if (id == 0)
            sugar = new Sugar { Id = 0, Name = "Új cukor", Price = 0, Quantity = 0 };
        else
            sugar = FileService.Sugars.Single(s => s.Id == id);

        NameEntry.Text = sugar.Name;
        PriceEntry.Text = sugar.Price.ToString();
        QuantityEntry.Text = sugar.Quantity.ToString();
    }

    private async void OnSaveClickedAsync(object? sender, EventArgs e)
    {
        sugar.Name = NameEntry.Text;
        sugar.Price = int.TryParse(PriceEntry.Text, out var price) ? price : 0;
        sugar.Quantity = int.TryParse(QuantityEntry.Text, out var quantity) ? quantity : 0;

        if (sugar.Id == 0)
        {
            sugar.Id = FileService.Sugars.Count > 0 ? FileService.Sugars.Max(s => s.Id) + 1 : 1;
            FileService.Sugars.Add(sugar);
        }
        
        FileService.SaveSugarsToFile();

        await Shell.Current.GoToAsync("Main");
    }
}