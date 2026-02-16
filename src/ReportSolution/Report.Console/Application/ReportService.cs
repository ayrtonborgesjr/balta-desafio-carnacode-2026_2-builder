using Report.Console.Domain.Reports;
using Report.Console.Infrastructure.Logging.Interfaces;

namespace Report.Console.Application;

public class ReportService
{
    private readonly IReportLogger _logger;

    public ReportService(IReportLogger logger)
    {
        _logger = logger;
    }

    public void Generate(SalesReport report)
    {
        _logger.Info($"Generating  report: {report.Title}");
        System.Console.WriteLine($"Report '{report.Title}' generated successfully.");
    }
}