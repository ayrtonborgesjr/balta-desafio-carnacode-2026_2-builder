using Report.Console.Domain.Reports.Enums;

namespace Report.Console.Domain.Reports;

public class SalesReport
{
    // ===== PROPRIEDADES OBRIGATÓRIAS =====
    public string Title { get; internal set; } = string.Empty;
    public ReportFormat Format { get; internal set; }
    public DateTime StartDate { get; internal set; }
    public DateTime EndDate { get; internal set; }

    // ===== HEADER / FOOTER =====
    public bool IncludeHeader { get; internal set; }
    public string? HeaderText { get; internal set; }
    public bool IncludeFooter { get; internal set; }
    public string? FooterText { get; internal set; }

    // ===== CHART =====
    public bool IncludeCharts { get; internal set; }
    public ChartType ChartType { get; internal set; }

    // ===== DADOS =====
    public bool IncludeSummary { get; internal set; }
    public List<string> Columns { get; internal set; }
    public List<string> Filters { get; internal set; }
    public string? SortBy { get; internal set; }
    public string? GroupBy { get; internal set; }
    public bool IncludeTotals { get; internal set; }

    // ===== LAYOUT =====
    public string Orientation { get; internal set; }
    public string PageSize { get; internal set; }
    public bool IncludePageNumbers { get; internal set; }

    // ===== BRANDING =====
    public string? CompanyLogo { get; internal set; }
    public string? WaterMark { get; internal set; }

    // ===== CONSTRUTOR =====
    internal SalesReport()
    {
        Columns = new List<string>();
        Filters = new List<string>();
        Orientation = "Portrait";
        PageSize = "A4";
        IncludePageNumbers = true;
        ChartType = ChartType.None;
    }

    // ===== MÉTODO DE GERAÇÃO (EXEMPLO) =====
    public void Generate()
    {
        System.Console.WriteLine($"\n=== Gerando Relatório: {Title} ===");
        System.Console.WriteLine($"Formato: {Format}");
        System.Console.WriteLine($"Período: {StartDate:dd/MM/yyyy} a {EndDate:dd/MM/yyyy}");

        if (IncludeHeader)
            System.Console.WriteLine($"Cabeçalho: {HeaderText}");

        System.Console.WriteLine($"Colunas: {string.Join(", ", Columns)}");

        if (Filters.Count > 0)
            System.Console.WriteLine($"Filtros: {string.Join(", ", Filters)}");

        if (!string.IsNullOrWhiteSpace(GroupBy))
            System.Console.WriteLine($"Agrupado por: {GroupBy}");

        if (IncludeCharts)
            System.Console.WriteLine($"Gráfico: {ChartType}");

        if (IncludeTotals)
            System.Console.WriteLine("Inclui totais");

        if (IncludeFooter)
            System.Console.WriteLine($"Rodapé: {FooterText}");

        System.Console.WriteLine("Relatório gerado com sucesso!");
    }
}