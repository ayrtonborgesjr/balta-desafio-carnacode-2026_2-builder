using Report.Console.Domain.Reports;

namespace Report.Console.Services.Charts.Interfaces;

public interface IChartService
{
    void GenerateChart(SalesReport report);
}