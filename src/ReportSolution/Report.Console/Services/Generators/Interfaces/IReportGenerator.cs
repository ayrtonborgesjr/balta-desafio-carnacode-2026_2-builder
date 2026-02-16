using Report.Console.Domain.Reports;

namespace Report.Console.Services.Generators.Interfaces;

public interface IReportGenerator
{
    void Generate(SalesReport report);
}