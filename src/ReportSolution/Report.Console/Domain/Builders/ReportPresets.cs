using Report.Console.Domain.Reports.Enums;

namespace Report.Console.Domain.Builders;

public static class ReportPresets
{
    // Financeiro padrão
    public static SalesReportBuilder Financial(string title)
    {
        return SalesReportBuilder
            .Create(title, ReportFormat.Pdf)
            .WithHeader("Relatório Financeiro")
            .WithFooter("Confidencial")
            .Landscape()
            .PageSize("A4")
            .WithLogo("logo.png")
            .WithWatermark("Uso Interno")
            .AddColumns("Data", "Descrição", "Valor", "Saldo")
            .IncludeTotals()
            .IncludeSummary();
    }

    // Comercial
    public static SalesReportBuilder Sales(string title)
    {
        return SalesReportBuilder
            .Create(title, ReportFormat.Excel)
            .WithHeader("Relatório Comercial")
            .Portrait()
            .AddColumns("Produto", "Quantidade", "Valor")
            .WithChart(ChartType.Bar)
            .IncludeTotals();
    }

    // Executivo (resumo)
    public static SalesReportBuilder Executive(string title)
    {
        return SalesReportBuilder
            .Create(title, ReportFormat.Pdf)
            .WithHeader("Resumo Executivo")
            .Landscape()
            .AddColumns("Indicador", "Resultado")
            .IncludeSummary()
            .WithChart(ChartType.Pie);
    }

    // Anual padrão
    public static SalesReportBuilder Annual(string title, int year)
    {
        return SalesReportBuilder
            .Create(title, ReportFormat.Pdf)
            .ForPeriod(
                new DateTime(year, 1, 1),
                new DateTime(year, 12, 31))
            .WithHeader($"Relatório Anual {year}")
            .Landscape()
            .AddColumns("Mês", "Total")
            .IncludeTotals();
    }
}