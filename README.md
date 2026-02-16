![CR-2](https://github.com/user-attachments/assets/77a4d99a-9524-4322-9482-3f6833d9b2a0)


## 🥁 CarnaCode 2026 - Desafio 02 - Builder

Oi, eu sou o [seu nome aqui] e este é o espaço onde compartilho minha jornada de aprendizado durante o desafio **CarnaCode 2026**, realizado pelo [balta.io](https://balta.io). 👻

Aqui você vai encontrar projetos, exercícios e códigos que estou desenvolvendo durante o desafio. O objetivo é colocar a mão na massa, testar ideias e registrar minha evolução no mundo da tecnologia.

### Sobre este desafio
No desafio **Builder** eu tive que resolver um problema real implementando o **Design Pattern** em questão.
Neste processo eu aprendi:
* ✅ Boas Práticas de Software
* ✅ Código Limpo
* ✅ SOLID
* ✅ Design Patterns (Padrões de Projeto)

## Problema
Sistema precisa gerar diferentes tipos de relatórios (PDF, Excel, HTML) com múltiplas configurações opcionais (cabeçalho, rodapé, gráficos, tabelas, filtros).
O código atual usa construtores enormes ou muitos setters, tornando difícil criar relatórios.

## 🎯 Solução Implementada

Implementação completa do **Padrão Builder** para construção de relatórios de vendas com validações, presets e múltiplos geradores.

### ✅ Recursos Implementados

#### Builder (`SalesReportBuilder`)
- Factory Method: `Create(title, format)`
- Período: `ForPeriod(start, end)`
- Header/Footer: `WithHeader()`, `WithFooter()`, `WithoutHeader()`
- Colunas: `AddColumn()`, `AddColumns()`
- Filtros: `AddFilter()`
- Gráficos: `WithChart(type)`, `WithoutChart()`
- Agrupamento: `GroupBy(field)`, `SortBy(field)`
- Totalizadores: `IncludeTotals()`, `IncludeSummary()`
- Layout: `Landscape()`, `Portrait()`, `PageSize()`, `WithPageNumbers()`
- Branding: `WithLogo()`, `WithWatermark()`
- Validação: `Build()` com validações automáticas

#### Presets Pré-Configurados
- 💰 **Financial** - Relatórios financeiros completos
- 🛒 **Sales** - Relatórios comerciais com gráficos
- 👔 **Executive** - Resumos executivos
- 📅 **Annual** - Relatórios anuais consolidados

#### Geradores de Relatórios
- 📄 **PdfReportGenerator** - Geração de PDFs
- 📊 **ExcelReportGenerator** - Geração de planilhas Excel
- 🌐 **HtmlReportGenerator** - Geração de dashboards HTML

#### Tipos de Gráficos
- Bar (Barras), Line (Linhas), Pie (Pizza), Area (Área)

### 📊 Exemplo de Uso

```csharp
// Relatório simples
var relatorio = SalesReportBuilder
    .Create("Vendas Mensais", ReportFormat.Pdf)
    .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31))
    .AddColumns("Data", "Produto", "Quantidade", "Valor")
    .Build();

// Relatório completo
var relatorio = SalesReportBuilder
    .Create("Relatório Anual", ReportFormat.Excel)
    .ForPeriod(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31))
    .WithHeader("CONFIDENCIAL")
    .WithFooter("© 2026")
    .AddColumns("Mês", "Região", "Produto", "Valor")
    .WithChart(ChartType.Bar)
    .IncludeTotals()
    .Landscape()
    .Build();

// Usando preset
var relatorio = ReportPresets
    .Financial("Balanço Q1 2026")
    .ForPeriod(new DateTime(2026, 1, 1), new DateTime(2026, 3, 31))
    .Build();
```

### 🏃 Como Executar

```bash
cd src/ReportSolution/Report.Console
dotnet build
dotnet run
```

### 🧪 Testes Unitários

O projeto conta com **64 testes unitários** com xUnit, cobrindo todas as funcionalidades:

```bash
cd src/ReportSolution/Report.Tests
dotnet test
```

**Resultado dos Testes:**
- ✅ **Total**: 64 testes
- ✅ **Aprovados**: 64 (100%)
- ✅ **Falhados**: 0
- ✅ **Duração**: ~2.8s

**Cobertura:**
- 30 testes para SalesReportBuilder
- 10 testes para Presets
- 7 testes para Geradores
- 6 testes para SalesReport
- 11 testes para Enums

📄 [Documentação completa dos testes](TESTES.md)

### 🎓 Conceitos Aplicados

- **Builder Pattern** - Construção fluente de objetos complexos
- **Fluent Interface** - Encadeamento de métodos
- **Factory Method** - Criação padronizada
- **Strategy Pattern** - Múltiplos geradores
- **SOLID Principles** - SRP, OCP, LSP, ISP, DIP
- **Clean Code** - Código limpo e legível
- **Validations** - Regras de negócio centralizadas

### 🎯 Validações

- ✅ Título obrigatório
- ✅ Período obrigatório e válido
- ✅ Ao menos uma coluna
- ✅ HeaderText obrigatório quando incluir header
- ✅ ChartType obrigatório quando incluir charts

## Sobre o CarnaCode 2026
O desafio **CarnaCode 2026** consiste em implementar todos os 23 padrões de projeto (Design Patterns) em cenários reais. Durante os 23 desafios desta jornada, os participantes são submetidos ao aprendizado e prática na idetinficação de códigos não escaláveis e na solução de problemas utilizando padrões de mercado.

### eBook - Fundamentos dos Design Patterns
Minha principal fonte de conhecimento durante o desafio foi o eBook gratuito [Fundamentos dos Design Patterns](https://lp.balta.io/ebook-fundamentos-design-patterns).

### Veja meu progresso no desafio
[Incluir link para o repositório central]
