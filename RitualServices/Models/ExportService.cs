using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using Word = DocumentFormat.OpenXml.Wordprocessing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RitualServices.Models
{
    public static class ExportService
    {
        // ---------------- XLSX (с границами) ----------------
        public static void ExportOrdersToXlsx(IEnumerable<Orders> orders, string path)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Orders");

                // Заголовки
                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Client";
                ws.Cell(1, 3).Value = "Manager";
                ws.Cell(1, 4).Value = "Date";
                ws.Cell(1, 5).Value = "Status";
                ws.Cell(1, 6).Value = "Total";

                int r = 2;
                foreach (var o in orders)
                {
                    ws.Cell(r, 1).Value = o.Id;
                    ws.Cell(r, 2).Value = o.Clients != null ? o.Clients.FullName : "";
                    ws.Cell(r, 3).Value = o.Users != null ? o.Users.FullName : "";
                    ws.Cell(r, 4).Value = o.OrderDate.ToString("yyyy-MM-dd HH:mm");
                    ws.Cell(r, 5).Value = o.Status ?? "";
                    ws.Cell(r, 6).Value = o.TotalAmount;
                    r++;
                }

                // Применяем границы и стили ко всей таблице с данными
                int totalRows = r - 1;
                if (totalRows >= 1)
                {
                    var tableRange = ws.Range(1, 1, totalRows, 6);

                    // Тонкие рамки вокруг всех ячеек таблицы
                    tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    tableRange.Style.Border.InsideBorderColor = XLColor.Gray;
                    tableRange.Style.Border.OutsideBorderColor = XLColor.Black;

                    // Выделяем шапку таблицы жирным и цветом
                    var headerRange = ws.Range(1, 1, 1, 6);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(path);
            }
        }

        // ---------------- DOCX (с границами) ----------------
        public static void ExportOrdersToDocx(IEnumerable<Orders> orders, string path)
        {
            using (var doc = WordprocessingDocument.Create(path,
                DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                var main = doc.AddMainDocumentPart();
                main.Document = new Word.Document();
                var body = main.Document.AppendChild(new Word.Body());

                body.AppendChild(new Word.Paragraph(new Word.Run(new Word.Text("Отчет по заказам."))));

                var table = new Word.Table();

                // Установка видимых границ для таблицы Word
                var tblProperties = new Word.TableProperties(
                    new Word.TableBorders(
                        new Word.TopBorder { Val = Word.BorderValues.Single, Size = 4, Space = 0, Color = "Auto" },
                        new Word.BottomBorder { Val = Word.BorderValues.Single, Size = 4, Space = 0, Color = "Auto" },
                        new Word.LeftBorder { Val = Word.BorderValues.Single, Size = 4, Space = 0, Color = "Auto" },
                        new Word.RightBorder { Val = Word.BorderValues.Single, Size = 4, Space = 0, Color = "Auto" },
                        new Word.InsideHorizontalBorder { Val = Word.BorderValues.Single, Size = 4, Space = 0, Color = "Auto" },
                        new Word.InsideVerticalBorder { Val = Word.BorderValues.Single, Size = 4, Space = 0, Color = "Auto" }
                    )
                );
                table.AppendChild(tblProperties);

                // Шапка таблицы
                var header = new Word.TableRow();
                foreach (var h in new[] { "ID", "Client", "Manager", "Date", "Status", "Total" })
                    header.AppendChild(new Word.TableCell(new Word.Paragraph(new Word.Run(new Word.Text(h)))));
                table.AppendChild(header);

                // Строки данных
                foreach (var o in orders)
                {
                    var row = new Word.TableRow();
                    var cells = new[]
                    {
                        o.Id.ToString(),
                        o.Clients != null ? o.Clients.FullName : "",
                        o.Users   != null ? o.Users.FullName   : "",
                        o.OrderDate.ToString("yyyy-MM-dd"),
                        o.Status ?? "",
                        o.TotalAmount.ToString("0.00")
                    };
                    foreach (var v in cells)
                        row.AppendChild(new Word.TableCell(new Word.Paragraph(new Word.Run(new Word.Text(v)))));
                    table.AppendChild(row);
                }

                body.AppendChild(table);
            }
        }

        // ---------------- PDF (с границами) ----------------
        public static void ExportOrdersToPdf(IEnumerable<Orders> orders, string path)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var list = orders.ToList();

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(t => t.FontSize(11));
                    page.Header().Text("Отчет по заказам.").FontSize(18).Bold();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(40);
                            c.RelativeColumn(3);
                            c.RelativeColumn(3);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                        });

                        table.Header(h =>
                        {
                            foreach (var t in new[] { "ID", "Client", "Manager", "Date", "Status", "Total" })
                            {
                                h.Cell()
                                 .Border(1)
                                 .BorderColor(Colors.Grey.Medium)
                                 .Background(Colors.Grey.Lighten3)
                                 .Padding(4)
                                 .Text(t)
                                 .Bold();
                            }
                        });

                        foreach (var o in list)
                        {
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(4).Text(o.Id.ToString());
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(4).Text(o.Clients != null ? o.Clients.FullName : "");
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(4).Text(o.Users != null ? o.Users.FullName : "");
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(4).Text(o.OrderDate.ToString("yyyy-MM-dd"));
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(4).Text(o.Status ?? "");
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(4).Text(o.TotalAmount.ToString("0.00"));
                        }
                    });
                });
            }).GeneratePdf(path);
        }
    }
}