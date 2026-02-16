using Report.Console.Domain.Builders;
using Report.Console.Domain.Reports.Enums;

namespace Report.Tests.Builders;

public class ReportPresetsTests
{
    [Fact]
    public void Financial_ShouldReturnBuilderWithFinancialPreset()
    {
        // Act
        var builder = ReportPresets.Financial("Financial Report");

        // Assert
        Assert.NotNull(builder);
    }

    [Fact]
    public void Financial_ShouldHaveCorrectDefaultSettings()
    {
        // Arrange & Act
        var report = ReportPresets
            .Financial("Q1 2026")
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 3, 31))
            .Build();

        // Assert
        Assert.Equal("Q1 2026", report.Title);
        Assert.Equal(ReportFormat.Pdf, report.Format);
        Assert.True(report.IncludeHeader);
        Assert.Equal("Relatório Financeiro", report.HeaderText);
        Assert.True(report.IncludeFooter);
        Assert.Equal("Confidencial", report.FooterText);
        Assert.Equal("Landscape", report.Orientation);
        Assert.Equal("A4", report.PageSize);
        Assert.Equal("logo.png", report.CompanyLogo);
        Assert.Equal("Uso Interno", report.WaterMark);
        Assert.Contains("Data", report.Columns);
        Assert.Contains("Descrição", report.Columns);
        Assert.Contains("Valor", report.Columns);
        Assert.Contains("Saldo", report.Columns);
        Assert.True(report.IncludeTotals);
        Assert.True(report.IncludeSummary);
    }

    [Fact]
    public void Sales_ShouldReturnBuilderWithSalesPreset()
    {
        // Act
        var builder = ReportPresets.Sales("Sales Report");

        // Assert
        Assert.NotNull(builder);
    }

    [Fact]
    public void Sales_ShouldHaveCorrectDefaultSettings()
    {
        // Arrange & Act
        var report = ReportPresets
            .Sales("Monthly Sales")
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .Build();

        // Assert
        Assert.Equal("Monthly Sales", report.Title);
        Assert.Equal(ReportFormat.Excel, report.Format);
        Assert.True(report.IncludeHeader);
        Assert.Equal("Relatório Comercial", report.HeaderText);
        Assert.Equal("Portrait", report.Orientation);
        Assert.Contains("Produto", report.Columns);
        Assert.Contains("Quantidade", report.Columns);
        Assert.Contains("Valor", report.Columns);
        Assert.True(report.IncludeCharts);
        Assert.Equal(ChartType.Bar, report.ChartType);
        Assert.True(report.IncludeTotals);
    }

    [Fact]
    public void Executive_ShouldReturnBuilderWithExecutivePreset()
    {
        // Act
        var builder = ReportPresets.Executive("Executive Summary");

        // Assert
        Assert.NotNull(builder);
    }

    [Fact]
    public void Executive_ShouldHaveCorrectDefaultSettings()
    {
        // Arrange & Act
        var report = ReportPresets
            .Executive("Dashboard")
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .Build();

        // Assert
        Assert.Equal("Dashboard", report.Title);
        Assert.Equal(ReportFormat.Pdf, report.Format);
        Assert.True(report.IncludeHeader);
        Assert.Equal("Resumo Executivo", report.HeaderText);
        Assert.Equal("Landscape", report.Orientation);
        Assert.Contains("Indicador", report.Columns);
        Assert.Contains("Resultado", report.Columns);
        Assert.True(report.IncludeSummary);
        Assert.True(report.IncludeCharts);
        Assert.Equal(ChartType.Pie, report.ChartType);
    }

    [Fact]
    public void Annual_ShouldReturnBuilderWithAnnualPreset()
    {
        // Act
        var builder = ReportPresets.Annual("Annual Report", 2025);

        // Assert
        Assert.NotNull(builder);
    }

    [Fact]
    public void Annual_ShouldHaveCorrectDefaultSettings()
    {
        // Arrange & Act
        var report = ReportPresets
            .Annual("Year 2025", 2025)
            .Build();

        // Assert
        Assert.Equal("Year 2025", report.Title);
        Assert.Equal(ReportFormat.Pdf, report.Format);
        Assert.Equal(new DateTime(2025, 1, 1), report.StartDate);
        Assert.Equal(new DateTime(2025, 12, 31), report.EndDate);
        Assert.True(report.IncludeHeader);
        Assert.Equal("Relatório Anual 2025", report.HeaderText);
        Assert.Equal("Landscape", report.Orientation);
        Assert.Contains("Mês", report.Columns);
        Assert.Contains("Total", report.Columns);
        Assert.True(report.IncludeTotals);
    }

    [Fact]
    public void Presets_ShouldAllowCustomization()
    {
        // Arrange & Act - Override preset settings
        var report = ReportPresets
            .Financial("Custom Financial")
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 3, 31))
            .Portrait() // Override Landscape
            .PageSize("A3") // Override A4
            .WithChart(ChartType.Line) // Add chart
            .Build();

        // Assert
        Assert.Equal("Portrait", report.Orientation);
        Assert.Equal("A3", report.PageSize);
        Assert.True(report.IncludeCharts);
        Assert.Equal(ChartType.Line, report.ChartType);
    }

    [Fact]
    public void Presets_CanAddAdditionalColumns()
    {
        // Arrange & Act
        var report = ReportPresets
            .Sales("Enhanced Sales")
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .AddColumn("Discount")
            .AddColumn("Tax")
            .Build();

        // Assert
        Assert.Contains("Produto", report.Columns);
        Assert.Contains("Quantidade", report.Columns);
        Assert.Contains("Valor", report.Columns);
        Assert.Contains("Discount", report.Columns);
        Assert.Contains("Tax", report.Columns);
        Assert.Equal(5, report.Columns.Count);
    }

    [Fact]
    public void Presets_CanAddFilters()
    {
        // Arrange & Act
        var report = ReportPresets
            .Executive("Filtered Dashboard")
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .AddFilter("Region = 'North'")
            .Build();

        // Assert
        Assert.Single(report.Filters);
        Assert.Contains("Region = 'North'", report.Filters);
    }
}

