using Report.Console.Domain.Reports;
using Report.Console.Services.Charts.Interfaces;

namespace Report.Console.Services.Charts;

public class LineChartService : IChartService
{
    public void GenerateChart(SalesReport report)
    {
        System.Console.WriteLine("Generating Line Chart...");
        System.Console.WriteLine($"Report Title: {report.Title}");
    }
}