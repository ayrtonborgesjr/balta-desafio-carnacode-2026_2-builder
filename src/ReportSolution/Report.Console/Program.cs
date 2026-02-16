using Report.Console.Domain.Builders;
using Report.Console.Domain.Reports.Enums;
using Report.Console.Services.Generators;

System.Console.WriteLine("=== DEMONSTRAÇÃO DO PADRÃO BUILDER ===\n");

// ===== EXEMPLO 1: Relatório Simples =====
System.Console.WriteLine("1️⃣ Relatório Simples de Vendas");
System.Console.WriteLine("─────────────────────────────────────");

var relatorioSimples = SalesReportBuilder
    .Create("Vendas Mensais", ReportFormat.Pdf)
    .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
    .AddColumns("Data", "Produto", "Quantidade", "Valor")
    .Build();

var pdfGenerator = new PdfReportGenerator();
pdfGenerator.Generate(relatorioSimples);
System.Console.WriteLine();

// ===== EXEMPLO 2: Relatório Completo com Todas as Opções =====
System.Console.WriteLine("2️⃣ Relatório Completo (todas as features)");
System.Console.WriteLine("─────────────────────────────────────");

var relatorioCompleto = SalesReportBuilder
    .Create("Relatório Anual de Vendas 2025", ReportFormat.Excel)
    .ForPeriod(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31))
    .WithHeader("RELATÓRIO DE VENDAS - CONFIDENCIAL")
    .WithFooter("© 2026 - Minha Empresa LTDA")
    .AddColumns("Mês", "Região", "Produto", "Vendedor", "Quantidade", "Valor Total", "Comissão")
    .AddFilter("Região = 'Sul'")
    .AddFilter("Valor > 1000")
    .WithChart(ChartType.Bar)
    .GroupBy("Região")
    .SortBy("Valor Total")
    .IncludeTotals()
    .IncludeSummary()
    .Landscape()
    .PageSize("A3")
    .WithPageNumbers()
    .WithLogo("assets/logo.png")
    .WithWatermark("USO INTERNO")
    .Build();

System.Console.WriteLine($"✓ Relatório '{relatorioCompleto.Title}' criado com sucesso!");
System.Console.WriteLine($"  - Formato: {relatorioCompleto.Format}");
System.Console.WriteLine($"  - Período: {relatorioCompleto.StartDate:dd/MM/yyyy} a {relatorioCompleto.EndDate:dd/MM/yyyy}");
System.Console.WriteLine($"  - Orientação: {relatorioCompleto.Orientation}");
System.Console.WriteLine($"  - Colunas: {relatorioCompleto.Columns.Count}");
System.Console.WriteLine($"  - Gráfico: {relatorioCompleto.ChartType}");
System.Console.WriteLine();

// ===== EXEMPLO 3: Usando Presets =====
System.Console.WriteLine("3️⃣ Usando Presets Pré-Configurados");
System.Console.WriteLine("─────────────────────────────────────");

// Preset Financeiro
var relatorioFinanceiro = ReportPresets
    .Financial("Balanço Q1 2026")
    .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 3, 31))
    .Build();

System.Console.WriteLine($"✓ Preset Financeiro: {relatorioFinanceiro.Title}");
System.Console.WriteLine($"  - Colunas: {string.Join(", ", relatorioFinanceiro.Columns)}");

// Preset Comercial
var relatorioVendas = ReportPresets
    .Sales("Vendas Trimestrais")
    .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 3, 31))
    .Build();

System.Console.WriteLine($"✓ Preset Comercial: {relatorioVendas.Title}");
System.Console.WriteLine($"  - Formato: {relatorioVendas.Format}");

// Preset Executivo
var relatorioExecutivo = ReportPresets
    .Executive("Dashboard Executivo")
    .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 2, 15))
    .Build();

System.Console.WriteLine($"✓ Preset Executivo: {relatorioExecutivo.Title}");
System.Console.WriteLine($"  - Gráfico: {relatorioExecutivo.ChartType}");

// Preset Anual
var relatorioAnual = ReportPresets
    .Annual("Consolidado Anual", 2025)
    .Build();

System.Console.WriteLine($"✓ Preset Anual: {relatorioAnual.Title}");
System.Console.WriteLine($"  - Período: {relatorioAnual.StartDate:yyyy} completo");
System.Console.WriteLine();

// ===== EXEMPLO 4: Relatório com Diferentes Tipos de Gráficos =====
System.Console.WriteLine("4️⃣ Relatórios com Diferentes Gráficos");
System.Console.WriteLine("─────────────────────────────────────");

var tiposGraficos = new[] { ChartType.Bar, ChartType.Line, ChartType.Pie };

foreach (var tipoGrafico in tiposGraficos)
{
    var relatorio = SalesReportBuilder
        .Create($"Vendas - Gráfico {tipoGrafico}", ReportFormat.Html)
        .ForPeriod(new DateTime(2026, 2, 1), new DateTime(2026, 2, 15))
        .AddColumns("Produto", "Vendas")
        .WithChart(tipoGrafico)
        .Build();

    System.Console.WriteLine($"✓ Relatório com gráfico tipo {tipoGrafico} criado");
}
System.Console.WriteLine();

// ===== EXEMPLO 5: Testando Todos os Geradores =====
System.Console.WriteLine("5️⃣ Demonstração de Todos os Geradores");
System.Console.WriteLine("─────────────────────────────────────");

var relatorioExcel = SalesReportBuilder
    .Create("Relatório Excel Completo", ReportFormat.Excel)
    .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
    .AddColumns("Produto", "Quantidade", "Valor")
    .IncludeTotals()
    .IncludeSummary()
    .Build();

var excelGenerator = new ExcelReportGenerator();
excelGenerator.Generate(relatorioExcel);
System.Console.WriteLine();

var relatorioHtml = SalesReportBuilder
    .Create("Dashboard Web", ReportFormat.Html)
    .ForPeriod(new DateTime(2026, 2, 1), new DateTime(2026, 2, 15))
    .AddColumns("Categoria", "Total")
    .WithChart(ChartType.Pie)
    .Build();

var htmlGenerator = new HtmlReportGenerator();
htmlGenerator.Generate(relatorioHtml);
System.Console.WriteLine();

// ===== EXEMPLO 6: Validação de Erros =====
System.Console.WriteLine("6️⃣ Demonstração de Validações");
System.Console.WriteLine("─────────────────────────────────────");

try
{
    // Tentando criar relatório sem período (deve falhar)
    var relatorioInvalido = SalesReportBuilder
        .Create("Relatório Inválido", ReportFormat.Pdf)
        .AddColumns("Coluna1")
        .Build();
}
catch (Exception ex)
{
    System.Console.WriteLine($"❌ Erro esperado capturado: {ex.Message}");
}

try
{
    // Tentando criar relatório sem colunas (deve falhar)
    var relatorioSemColunas = SalesReportBuilder
        .Create("Sem Colunas", ReportFormat.Pdf)
        .ForPeriod(DateTime.Now, DateTime.Now.AddDays(1))
        .Build();
}
catch (Exception ex)
{
    System.Console.WriteLine($"❌ Erro esperado capturado: {ex.Message}");
}

System.Console.WriteLine();
System.Console.WriteLine("=== FIM DA DEMONSTRAÇÃO ===");
System.Console.WriteLine("\n✅ Padrão Builder implementado com sucesso!");
System.Console.WriteLine("   - Fluent Interface para configuração intuitiva");
System.Console.WriteLine("   - Validações automáticas");
System.Console.WriteLine("   - Presets reutilizáveis");
System.Console.WriteLine("   - Separação de responsabilidades");
