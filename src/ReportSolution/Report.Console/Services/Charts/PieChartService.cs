using Report.Console.Domain.Reports;
using Report.Console.Services.Charts.Interfaces;

namespace Report.Console.Services.Charts;

public class PieChartService : IChartService
{
    public void GenerateChart(SalesReport report)
    {
        System.Console.WriteLine("Generating Pie Chart...");
        System.Console.WriteLine($"Report Title: {report.Title}");
    }
}