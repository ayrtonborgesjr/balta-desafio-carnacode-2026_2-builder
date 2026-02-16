using Report.Console.Infrastructure.Logging.Interfaces;

namespace Report.Console.Infrastructure.Logging;

public class ReportLogger : IReportLogger
{
    public void Info(string message)
        => System.Console.WriteLine($"[INFO] {message}");

    public void Warning(string message)
        => System.Console.WriteLine($"[WARN] {message}");

    public void Error(string message, Exception? ex = null)
    {
        System.Console.WriteLine($"[ERROR] {message}");
        if (ex != null)
            System.Console.WriteLine(ex.Message);
    }
}