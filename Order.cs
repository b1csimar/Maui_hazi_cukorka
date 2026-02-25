namespace MauiCukorka;

public class Order
{
    public int Id { get; set; }
    public string SugarName { get; set; }
    public int Quantity { get; set; }
    public DateTime OrderDate { get; set; }
    public int TotalPrice { get; set; }
}
