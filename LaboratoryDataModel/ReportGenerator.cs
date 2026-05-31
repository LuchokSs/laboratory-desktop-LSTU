using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using LaboratoryDataModel.Model;
using LaboratoryDesktop.Model;

namespace LaboratoryDataModel.Services
{
    public class ReportGenerator
    {
        public void GenerateBiomaterialReport(
            string outputPath,
            Biomaterial biomaterial,
            Orderer orderer,
            List<RequiredAnalisys> allRequiredAnalyses,
            List<AnalysisType> analysisTypes)
        {
            if (biomaterial == null) throw new ArgumentNullException(nameof(biomaterial));

            var currentAnalyses = allRequiredAnalyses
                .Where(a => a.BiomaterialId == biomaterial.Id)
                .ToList();

            using (var writer = new PdfWriter(outputPath))
            {
                using (var pdf = new PdfDocument(writer))
                {
                    var document = new Document(pdf);

                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts", "arial.ttf");
                    PdfFont font = PdfFontFactory.CreateFont(fontPath, "Identity-H");
                    document.SetFont(font);

                    var title = new Paragraph($"Отчет по результатам исследования биоматериала № {biomaterial.Id}")
                        .SetFont(font)
                        .SetFontSize(16)
                        .SimulateBold()
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetMarginBottom(20);
                    document.Add(title);

                    document.Add(new Paragraph($"Заказчик: {orderer.Name}").SetFont(font).SetFontSize(11));
                    document.Add(new Paragraph($"Дата заказа: {biomaterial.OrderDate:dd.MM.yyyy}").SetFont(font).SetFontSize(11));

                    string receivedDateStr = biomaterial.ReceievedDate.HasValue
                        ? biomaterial.ReceievedDate.Value.ToString("dd.MM.yyyy")
                        : "не получен";
                    document.Add(new Paragraph($"Дата получения: {receivedDateStr}").SetFont(font).SetFontSize(11));

                    string completeDateStr = biomaterial.CompleteDate.HasValue
                        ? biomaterial.CompleteDate.Value.ToString("dd.MM.yyyy")
                        : "в процессе обработки";
                    document.Add(new Paragraph($"Дата завершения: {completeDateStr}").SetFont(font).SetMarginBottom(25).SetFontSize(11));

                    document.Add(new Paragraph("Результаты анализов:")
                        .SetFont(font)
                        .SetFontSize(14)
                        .SimulateBold()
                        .SetMarginBottom(10));

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 60, 40 }))
                        .UseAllAvailableWidth();

                    table.AddHeaderCell(new Cell().Add(new Paragraph("Название анализа").SetFont(font).SimulateBold()));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("Результат").SetFont(font).SimulateBold()));

                    foreach (var analysis in currentAnalyses)
                    {
                        var typeName = analysisTypes.FirstOrDefault(t => t.Id == analysis.AnalysistypeId)?.Name
                                      ?? $"Тип анализа (ID: {analysis.AnalysistypeId})";

                        string resultStr = !string.IsNullOrWhiteSpace(analysis.AnalysisResult)
                            ? analysis.AnalysisResult
                            : "Нет данных";

                        table.AddCell(new Cell().Add(new Paragraph(typeName).SetFont(font)));
                        table.AddCell(new Cell().Add(new Paragraph(resultStr).SetFont(font)));
                    }

                    document.Add(table);

                    document.Close();
                }
            }
        }

        public void GeneratePurchaseReport(
            string outputPath,
            List<Custom> customs,
            List<ReagentItem> reagentItems,
            DateTime startDate,
            DateTime endDate)
        {
            var filteredCustoms = customs
                .Where(c => c.PurchaseDate >= startDate.Date && c.PurchaseDate <= endDate.Date)
                .ToList();

            var filteredCustomIds = filteredCustoms.Select(c => c.Id).ToHashSet();
            var filteredReagentItems = reagentItems
                .Where(ri => ri.Custom != null && filteredCustomIds.Contains(ri.Custom.Id))
                .ToList();

            using (var writer = new PdfWriter(outputPath))
            {
                using (var pdf = new PdfDocument(writer))
                {
                    var document = new Document(pdf);

                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts", "arial.ttf");
                    PdfFont font = PdfFontFactory.CreateFont(fontPath, "Identity-H");
                    document.SetFont(font);

                    var title = new Paragraph($"Отчет о закупках за период\nс {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}")
                        .SetFontSize(16)
                        .SimulateBold()
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetMarginBottom(20);
                    document.Add(title);

                    if (!filteredReagentItems.Any())
                    {
                        document.Add(new Paragraph("За выбранный период закупки отсутствуют.")
                            .SetFontSize(12)
                            .SimulateItalic());
                        document.Close();
                        return;
                    }

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 15, 50, 35 }))
                        .UseAllAvailableWidth();

                    table.AddHeaderCell(new Cell().Add(new Paragraph("Дата").SimulateBold()));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("Поставщик").SimulateBold()));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("Сумма").SimulateBold()));

                    var sortedItems = filteredReagentItems
                        .OrderBy(ri => ri.Custom.PurchaseDate)
                        .ThenBy(ri => ri.Custom.Supplier)
                        .ToList();

                    foreach (var item in sortedItems)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(item.Custom.PurchaseDate.ToString("dd.MM.yyyy"))));
                        table.AddCell(new Cell().Add(new Paragraph(item.Custom.Supplier ?? "")));
                        table.AddCell(new Cell().Add(new Paragraph(item.Custom.Amount.ToString())));
                    }

                    document.Add(table);
                    document.Close();
                }
            }
        }
    }
}