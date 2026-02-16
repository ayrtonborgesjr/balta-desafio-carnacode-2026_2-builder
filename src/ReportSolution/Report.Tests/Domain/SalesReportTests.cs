using Report.Console.Domain.Builders;
using Report.Console.Domain.Reports;
using Report.Console.Domain.Reports.Enums;

namespace Report.Tests.Domain;

public class SalesReportTests
{
    [Fact]
    public void SalesReport_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var report = SalesReportBuilder
            .Create("Test", ReportFormat.Pdf)
            .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
            .AddColumn("Col1")
            .Build();

        // Assert
        Assert.NotNull(report.Columns);
        Assert.NotNull(report.Filters);
        Assert.Equal("Portrait", report.Orientation);
        Assert.Equal("A4", report.PageSize);
        Assert.True(report.IncludePageNumbers);
        Assert.Equal(ChartType.None, report.ChartType);
    }

    [Fact]
    public void SalesReport_ShouldHaveCorrectFormat()
    {
        // Arrange & Act
        var pdfReport = SalesReportBuilder
            .Create("PDF Report", ReportFormat.Pdf)
            .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
            .AddColumn("Col1")
            .Build();

        var excelReport = SalesReportBuilder
            .Create("Excel Report", ReportFormat.Excel)
            .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
            .AddColumn("Col1")
            .Build();

        var htmlReport = SalesReportBuilder
            .Create("HTML Report", ReportFormat.Html)
            .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
            .AddColumn("Col1")
            .Build();

        // Assert
        Assert.Equal(ReportFormat.Pdf, pdfReport.Format);
        Assert.Equal(ReportFormat.Excel, excelReport.Format);
        Assert.Equal(ReportFormat.Html, htmlReport.Format);
    }

    [Fact]
    public void SalesReport_Properties_ShouldBeReadonly()
    {
        // Arrange
        var report = SalesReportBuilder
            .Create("Test", ReportFormat.Pdf)
            .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
            .AddColumn("Col1")
            .Build();

        // Act & Assert - Properties should have internal set
        var titleProperty = typeof(SalesReport).GetProperty("Title");
        var setMethod = titleProperty?.GetSetMethod(nonPublic: true);
        
        Assert.NotNull(setMethod);
        Assert.True(setMethod.IsAssembly); // internal
    }

    [Fact]
    public void SalesReport_Columns_ShouldBeInitialized()
    {
        // Arrange & Act
        var report = SalesReportBuilder
            .Create("Test", ReportFormat.Pdf)
            .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
            .AddColumn("Col1")
            .Build();

        // Assert
        Assert.NotNull(report.Columns);
        Assert.IsType<List<string>>(report.Columns);
    }

    [Fact]
    public void SalesReport_Filters_ShouldBeInitialized()
    {
        // Arrange & Act
        var report = SalesReportBuilder
            .Create("Test", ReportFormat.Pdf)
            .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
            .AddColumn("Col1")
            .Build();

        // Assert
        Assert.NotNull(report.Filters);
        Assert.IsType<List<string>>(report.Filters);
    }

    [Fact]
    public void SalesReport_WithAllProperties_ShouldRetainValues()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 1);
        var endDate = new DateTime(2026, 12, 31);

        // Act
        var report = SalesReportBuilder
            .Create("Complete Report", ReportFormat.Excel)
            .ForPeriod(startDate, endDate)
            .WithHeader("Header Text")
            .WithFooter("Footer Text")
            .AddColumns("A", "B", "C")
            .AddFilter("Filter1")
            .WithChart(ChartType.Bar)
            .GroupBy("GroupField")
            .SortBy("SortField")
            .IncludeTotals()
            .IncludeSummary()
            .Landscape()
            .PageSize("A3")
            .WithPageNumbers(true)
            .WithLogo("logo.jpg")
            .WithWatermark("Watermark")
            .Build();

        // Assert all properties
        Assert.Equal("Complete Report", report.Title);
        Assert.Equal(ReportFormat.Excel, report.Format);
        Assert.Equal(startDate, report.StartDate);
        Assert.Equal(endDate, report.EndDate);
        Assert.True(report.IncludeHeader);
        Assert.Equal("Header Text", report.HeaderText);
        Assert.True(report.IncludeFooter);
        Assert.Equal("Footer Text", report.FooterText);
        Assert.True(report.IncludeCharts);
        Assert.Equal(ChartType.Bar, report.ChartType);
        Assert.True(report.IncludeSummary);
        Assert.Equal(3, report.Columns.Count);
        Assert.Single(report.Filters);
        Assert.Equal("GroupField", report.GroupBy);
        Assert.Equal("SortField", report.SortBy);
        Assert.True(report.IncludeTotals);
        Assert.Equal("Landscape", report.Orientation);
        Assert.Equal("A3", report.PageSize);
        Assert.True(report.IncludePageNumbers);
        Assert.Equal("logo.jpg", report.CompanyLogo);
        Assert.Equal("Watermark", report.WaterMark);
    }
}

