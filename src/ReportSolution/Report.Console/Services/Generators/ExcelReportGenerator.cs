using Report.Console.Domain.Reports;
using Report.Console.Services.Generators.Interfaces;

namespace Report.Console.Services.Generators;

public class ExcelReportGenerator : IReportGenerator
{
    public void Generate(SalesReport report)
    {
        System.Console.WriteLine("Gerando Excel...");
        System.Console.WriteLine($"Título: {report.Title}");
        System.Console.WriteLine($"Colunas: {string.Join(", ", report.Columns)}");
        
        if (report.IncludeTotals)
            System.Console.WriteLine("Totais incluídos");
            
        if (report.IncludeSummary)
            System.Console.WriteLine("Resumo incluído");
    }
}