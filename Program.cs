using System.Globalization;
using CsvHelper;
using Newtonsoft.Json;

var applications = new List<DeploymentRecord>
{
    new("InventoryApp", "1.0.0", "Production"),
    new("ReportingTool", "2.1.0", "Testing"),
    new("BackupUtility", "1.5.2", "Development")
};

Console.WriteLine("================================");
Console.WriteLine(" SWE40006 Deployment Data Tool");
Console.WriteLine("================================");
Console.WriteLine();

Console.WriteLine("JSON output using Newtonsoft.Json:");
Console.WriteLine(JsonConvert.SerializeObject(applications, Formatting.Indented));

using var writer = new StringWriter();
using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
{
    csv.WriteRecords(applications);
}

Console.WriteLine();
Console.WriteLine("CSV output using CsvHelper:");
Console.WriteLine(writer.ToString());

Console.WriteLine("Dependencies successfully loaded:");
Console.WriteLine("- Newtonsoft.Json");
Console.WriteLine("- CsvHelper");

public record DeploymentRecord(
    string Application,
    string Version,
    string Environment
);
