namespace Report.Console.Infrastructure.Logging.Interfaces;

public interface IReportLogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? ex = null);
}