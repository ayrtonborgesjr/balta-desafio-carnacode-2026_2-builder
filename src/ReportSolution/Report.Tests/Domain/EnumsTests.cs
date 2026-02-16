using Report.Console.Domain.Reports.Enums;

namespace Report.Tests.Domain;

public class EnumsTests
{
    [Fact]
    public void ReportFormat_ShouldHaveCorrectValues()
    {
        // Assert
        Assert.Equal(1, (int)ReportFormat.Pdf);
        Assert.Equal(2, (int)ReportFormat.Excel);
        Assert.Equal(3, (int)ReportFormat.Html);
    }

    [Fact]
    public void ReportFormat_ShouldHaveAllFormats()
    {
        // Act
        var formats = Enum.GetValues<ReportFormat>();

        // Assert
        Assert.Contains(ReportFormat.Pdf, formats);
        Assert.Contains(ReportFormat.Excel, formats);
        Assert.Contains(ReportFormat.Html, formats);
        Assert.Equal(3, formats.Length);
    }

    [Fact]
    public void ChartType_ShouldHaveCorrectValues()
    {
        // Assert
        Assert.Equal(0, (int)ChartType.None);
        Assert.Equal(1, (int)ChartType.Bar);
        Assert.Equal(2, (int)ChartType.Line);
        Assert.Equal(3, (int)ChartType.Pie);
        Assert.Equal(4, (int)ChartType.Area);
    }

    [Fact]
    public void ChartType_ShouldHaveAllTypes()
    {
        // Act
        var types = Enum.GetValues<ChartType>();

        // Assert
        Assert.Contains(ChartType.None, types);
        Assert.Contains(ChartType.Bar, types);
        Assert.Contains(ChartType.Line, types);
        Assert.Contains(ChartType.Pie, types);
        Assert.Contains(ChartType.Area, types);
        Assert.Equal(5, types.Length);
    }

    [Fact]
    public void ChartType_None_ShouldBeDefault()
    {
        // Act
        ChartType defaultValue = default;

        // Assert
        Assert.Equal(ChartType.None, defaultValue);
    }

    [Theory]
    [InlineData(ReportFormat.Pdf, "Pdf")]
    [InlineData(ReportFormat.Excel, "Excel")]
    [InlineData(ReportFormat.Html, "Html")]
    public void ReportFormat_ToString_ShouldReturnCorrectName(ReportFormat format, string expected)
    {
        // Act
        var result = format.ToString();

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(ChartType.None, "None")]
    [InlineData(ChartType.Bar, "Bar")]
    [InlineData(ChartType.Line, "Line")]
    [InlineData(ChartType.Pie, "Pie")]
    [InlineData(ChartType.Area, "Area")]
    public void ChartType_ToString_ShouldReturnCorrectName(ChartType type, string expected)
    {
        // Act
        var result = type.ToString();

        // Assert
        Assert.Equal(expected, result);
    }
}

