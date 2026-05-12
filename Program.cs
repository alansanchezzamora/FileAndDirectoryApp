using System.Text.Json;

var storesDirectory = Path.Combine(Environment.CurrentDirectory, "stores");

var salesFiles = FindFiles(storesDirectory);

double totalSales = 0;
Dictionary<string, double> fileTotals = new();

foreach (var file in salesFiles)
{
    string json = File.ReadAllText(file);

    SalesData? data = JsonSerializer.Deserialize<SalesData>(json);

    if (data != null)
    {
        totalSales += data.Total;

        fileTotals[Path.GetFileName(file)] = data.Total;
    }
}

Console.WriteLine("Sales Summary");
Console.WriteLine("----------------------------");
Console.WriteLine($" Total Sales: {totalSales:C}");
Console.WriteLine();
Console.WriteLine(" Details:");

foreach (var item in fileTotals)
{
    Console.WriteLine($"  {item.Key}: {item.Value:C}");
}

IEnumerable<string> FindFiles(string folderName)
{
    if (!Directory.Exists(folderName))
    {
        return Enumerable.Empty<string>();
    }

    return Directory.EnumerateFiles(
        folderName,
        "*.json",
        SearchOption.AllDirectories
    );
}

class SalesData
{
    public double Total { get; set; }
}