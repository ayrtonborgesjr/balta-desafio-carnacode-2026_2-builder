using Report.Console.Domain.Reports;
using Report.Console.Services.Generators.Interfaces;

namespace Report.Console.Services.Generators;

public class PdfReportGenerator : IReportGenerator
{
    public void Generate(SalesReport report)
    {
        System.Console.WriteLine("Gerando PDF...");
        System.Console.WriteLine($"Título: {report.Title}");
    }
}