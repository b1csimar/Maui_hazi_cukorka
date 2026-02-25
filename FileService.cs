namespace MauiCukorka;

public static class FileService
{
    public static string sugarPath = "Cukorka.csv";
    public static string orderPath = "Rendelés.csv";

    public static List<Sugar> Sugars { get; set; } = [];
    public static List<Order> Orders { get; set; } = [];

    public static void ReadSugarsFile()
    {
        Sugars.Clear();
        if (!File.Exists(sugarPath))
            return;
            
        var lines = File.ReadAllLines(sugarPath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            var sugar = new Sugar
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Price = int.Parse(parts[2]),
                Quantity = int.Parse(parts[3])
            };
            Sugars.Add(sugar);
        }
    }

    public static void SaveSugarsToFile()
    {
        var lines = new List<string>();
        foreach (var sugar in Sugars)
        {
            lines.Add($"{sugar.Id};{sugar.Name};{sugar.Price};{sugar.Quantity}");
        }
        File.WriteAllLines(sugarPath, lines);
    }

    public static void ReadOrdersFile()
    {
        Orders.Clear();
        if (!File.Exists(orderPath))
            return;
            
        var lines = File.ReadAllLines(orderPath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            var order = new Order
            {
                Id = int.Parse(parts[0]),
                SugarName = parts[1],
                Quantity = int.Parse(parts[2]),
                OrderDate = DateTime.Parse(parts[3]),
                TotalPrice = int.Parse(parts[4])
            };
            Orders.Add(order);
        }
    }

    public static void SaveOrdersToFile()
    {
        var lines = new List<string>();
        foreach (var order in Orders)
        {
            lines.Add($"{order.Id};{order.SugarName};{order.Quantity};{order.OrderDate:yyyy-MM-dd HH:mm:ss};{order.TotalPrice}");
        }
        File.WriteAllLines(orderPath, lines);
    }
}
