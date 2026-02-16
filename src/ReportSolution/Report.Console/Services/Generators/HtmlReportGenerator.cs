using Report.Console.Domain.Reports;
using Report.Console.Services.Generators.Interfaces;

namespace Report.Console.Services.Generators;

public class HtmlReportGenerator : IReportGenerator
{
    public void Generate(SalesReport report)
    {
        System.Console.WriteLine("Gerando HTML...");
        System.Console.WriteLine($"Título: {report.Title}");
        System.Console.WriteLine($"Formato: {report.Format}");
        System.Console.WriteLine($"Período: {report.StartDate:dd/MM/yyyy} - {report.EndDate:dd/MM/yyyy}");
        
        if (report.IncludeCharts)
            System.Console.WriteLine($"Gráfico incluído: {report.ChartType}");
    }
}