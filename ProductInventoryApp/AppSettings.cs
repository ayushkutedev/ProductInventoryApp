// This class represents the "AppSettings" section of appsettings.json.
// It's a plain C# class - no logic, just properties matching the JSON structure.
// This is used with the Options pattern (IOptions<AppSettings>).
public class AppSettings
{
    public double TaxRate { get; set; }
    public double DiscountPercentage { get; set; }
    public int MinimumStockLevel { get; set; }
}


            