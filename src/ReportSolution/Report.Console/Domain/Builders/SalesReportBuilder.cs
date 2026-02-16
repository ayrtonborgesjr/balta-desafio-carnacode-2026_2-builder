using Report.Console.Domain.Reports;
using Report.Console.Domain.Reports.Enums;

namespace Report.Console.Domain.Builders;

public class SalesReportBuilder
{
    private readonly SalesReport _report;

    private SalesReportBuilder(string title, ReportFormat format)
    {
        _report = new SalesReport
        {
            Title = title,
            Format = format,
            Columns = new List<string>(),
            Filters = new List<string>(),
            IncludeHeader = false,
            IncludeFooter = false,
            IncludeCharts = false,
            IncludeTotals = false,
            IncludeSummary = false,
            IncludePageNumbers = true,
            Orientation = "Portrait",
            PageSize = "A4",
            ChartType = ChartType.None
        };
    }

    // ===== FACTORY =====
    public static SalesReportBuilder Create(string title, ReportFormat format)
        => new SalesReportBuilder(title, format);

    // ===== PERÍODO =====
    public SalesReportBuilder ForPeriod(DateTime start, DateTime end)
    {
        _report.StartDate = start;
        _report.EndDate = end;
        return this;
    }

    // ===== HEADER =====
    public SalesReportBuilder WithHeader(string text)
    {
        _report.IncludeHeader = true;
        _report.HeaderText = text;
        return this;
    }

    public SalesReportBuilder WithoutHeader()
    {
        _report.IncludeHeader = false;
        _report.HeaderText = null;
        return this;
    }

    // ===== FOOTER =====
    public SalesReportBuilder WithFooter(string text)
    {
        _report.IncludeFooter = true;
        _report.FooterText = text;
        return this;
    }

    // ===== COLUNAS =====
    public SalesReportBuilder AddColumn(string column)
    {
        if (!string.IsNullOrWhiteSpace(column))
            _report.Columns.Add(column);

        return this;
    }

    public SalesReportBuilder AddColumns(params string[] columns)
    {
        foreach (var c in columns)
            AddColumn(c);

        return this;
    }

    // ===== FILTROS =====
    public SalesReportBuilder AddFilter(string filter)
    {
        if (!string.IsNullOrWhiteSpace(filter))
            _report.Filters.Add(filter);

        return this;
    }

    // ===== CHART =====
    public SalesReportBuilder WithChart(ChartType type)
    {
        _report.IncludeCharts = true;
        _report.ChartType = type;
        return this;
    }

    public SalesReportBuilder WithoutChart()
    {
        _report.IncludeCharts = false;
        _report.ChartType = ChartType.None;
        return this;
    }

    // ===== AGRUPAMENTO / ORDENAÇÃO =====
    public SalesReportBuilder GroupBy(string field)
    {
        _report.GroupBy = field;
        return this;
    }

    public SalesReportBuilder SortBy(string field)
    {
        _report.SortBy = field;
        return this;
    }

    // ===== TOTAIS / RESUMO =====
    public SalesReportBuilder IncludeTotals(bool value = true)
    {
        _report.IncludeTotals = value;
        return this;
    }

    public SalesReportBuilder IncludeSummary(bool value = true)
    {
        _report.IncludeSummary = value;
        return this;
    }

    // ===== LAYOUT =====
    public SalesReportBuilder Landscape()
    {
        _report.Orientation = "Landscape";
        return this;
    }

    public SalesReportBuilder Portrait()
    {
        _report.Orientation = "Portrait";
        return this;
    }

    public SalesReportBuilder PageSize(string size)
    {
        _report.PageSize = size;
        return this;
    }

    public SalesReportBuilder WithPageNumbers(bool value = true)
    {
        _report.IncludePageNumbers = value;
        return this;
    }

    // ===== BRANDING =====
    public SalesReportBuilder WithLogo(string logoPath)
    {
        _report.CompanyLogo = logoPath;
        return this;
    }

    public SalesReportBuilder WithWatermark(string watermark)
    {
        _report.WaterMark = watermark;
        return this;
    }

    // ===== BUILD =====
    public SalesReport Build()
    {
        Validate();
        return _report;
    }

    // ===== VALIDATIONS =====
    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(_report.Title))
            throw new Exception("Título é obrigatório");

        if (_report.StartDate == default || _report.EndDate == default)
            throw new Exception("Período é obrigatório");

        if (_report.EndDate < _report.StartDate)
            throw new Exception("Data final não pode ser menor que a inicial");

        if (_report.Columns.Count == 0)
            throw new Exception("Informe ao menos uma coluna");

        if (_report.IncludeHeader && string.IsNullOrWhiteSpace(_report.HeaderText))
            throw new Exception("HeaderText obrigatório quando IncludeHeader = true");

        if (_report.IncludeCharts && _report.ChartType == ChartType.None)
            throw new Exception("ChartType obrigatório quando IncludeCharts = true");
    }
}