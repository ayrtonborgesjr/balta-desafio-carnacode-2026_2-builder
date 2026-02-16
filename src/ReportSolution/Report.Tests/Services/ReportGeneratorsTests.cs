using Report.Console.Domain.Builders;
using Report.Console.Domain.Reports.Enums;
using Report.Console.Services.Generators;

namespace Report.Tests.Services;

public class ReportGeneratorsTests
{
    [Fact]
    public void PdfReportGenerator_Generate_ShouldNotThrow()
    {
        // Arrange
        var report = SalesReportBuilder
            .Create("PDF Test", ReportFormat.Pdf)
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .AddColumn("Product")
            .Build();

        var generator = new PdfReportGenerator();

        // Act & Assert - Should not throw
        var exception = Record.Exception(() => generator.Generate(report));
        Assert.Null(exception);
    }

    [Fact]
    public void ExcelReportGenerator_Generate_ShouldNotThrow()
    {
        // Arrange
        var report = SalesReportBuilder
            .Create("Excel Test", ReportFormat.Excel)
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .AddColumns("Product", "Quantity", "Price")
            .IncludeTotals()
            .IncludeSummary()
            .Build();

        var generator = new ExcelReportGenerator();

        // Act & Assert - Should not throw
        var exception = Record.Exception(() => generator.Generate(report));
        Assert.Null(exception);
    }

    [Fact]
    public void HtmlReportGenerator_Generate_ShouldNotThrow()
    {
        // Arrange
        var report = SalesReportBuilder
            .Create("HTML Test", ReportFormat.Html)
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .AddColumn("Product")
            .WithChart(ChartType.Pie)
            .Build();

        var generator = new HtmlReportGenerator();

        // Act & Assert - Should not throw
        var exception = Record.Exception(() => generator.Generate(report));
        Assert.Null(exception);
    }

    [Fact]
    public void PdfReportGenerator_Generate_WithComplexReport_ShouldNotThrow()
    {
        // Arrange
        var report = SalesReportBuilder
            .Create("Complex PDF", ReportFormat.Pdf)
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31))
            .WithHeader("Annual Report")
            .WithFooter("Company Inc.")
            .AddColumns("Month", "Sales", "Profit")
            .WithChart(ChartType.Line)
            .IncludeTotals()
            .Landscape()
            .Build();

        var generator = new PdfReportGenerator();

        // Act & Assert
        var exception = Record.Exception(() => generator.Generate(report));
        Assert.Null(exception);
    }

    [Fact]
    public void ExcelReportGenerator_Generate_WithFilters_ShouldNotThrow()
    {
        // Arrange
        var report = SalesReportBuilder
            .Create("Filtered Excel", ReportFormat.Excel)
            .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
            .AddColumns("Product", "Category", "Price")
            .AddFilter("Category = 'Electronics'")
            .AddFilter("Price > 100")
            .IncludeTotals()
            .Build();

        var generator = new ExcelReportGenerator();

        // Act & Assert
        var exception = Record.Exception(() => generator.Generate(report));
        Assert.Null(exception);
    }

    [Fact]
    public void HtmlReportGenerator_Generate_WithDifferentChartTypes_ShouldNotThrow()
    {
        // Arrange
        var chartTypes = new[] { ChartType.Bar, ChartType.Line, ChartType.Pie };

        foreach (var chartType in chartTypes)
        {
            var report = SalesReportBuilder
                .Create($"HTML {chartType}", ReportFormat.Html)
                .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
                .AddColumn("Product")
                .WithChart(chartType)
                .Build();

            var generator = new HtmlReportGenerator();

            // Act & Assert
            var exception = Record.Exception(() => generator.Generate(report));
            Assert.Null(exception);
        }
    }

    [Fact]
    public void AllGenerators_ShouldImplementIReportGenerator()
    {
        // Arrange & Act
        var pdfGenerator = new PdfReportGenerator();
        var excelGenerator = new ExcelReportGenerator();
        var htmlGenerator = new HtmlReportGenerator();

        // Assert
        Assert.IsAssignableFrom<Console.Services.Generators.Interfaces.IReportGenerator>(pdfGenerator);
        Assert.IsAssignableFrom<Console.Services.Generators.Interfaces.IReportGenerator>(excelGenerator);
        Assert.IsAssignableFrom<Console.Services.Generators.Interfaces.IReportGenerator>(htmlGenerator);
    }
}

