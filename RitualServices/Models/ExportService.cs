using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using Word = DocumentFormat.OpenXml.Wordprocessing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RitualServices.Services
{
    public static class ExportService
    {
        // ---------------- XLSX ----------------
        public static void ExportOrdersToXlsx(IEnumerable<Orders> orders, string path)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Orders");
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
                    ws.Cell(r, 4).Value = o.OrderDate.ToString("yyyy-MM-dd");
                    ws.Cell(r, 5).Value = o.Status;
                    ws.Cell(r, 6).Value = o.TotalAmount;
                    r++;
                }
                ws.Columns().AdjustToContents();
                wb.SaveAs(path);
            }
        }

        // ---------------- DOCX ----------------
        public static void ExportOrdersToDocx(IEnumerable<Orders> orders, string path)
        {
            using (var doc = WordprocessingDocument.Create(path,
                DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                var main = doc.AddMainDocumentPart();
                main.Document = new Word.Document();
                var body = main.Document.AppendChild(new Word.Body());

                body.AppendChild(new Word.Paragraph(new Word.Run(new Word.Text("Ritual Services — Orders Report"))));

                var table = new Word.Table();

                var header = new Word.TableRow();
                foreach (var h in new[] { "ID", "Client", "Manager", "Date", "Status", "Total" })
                    header.AppendChild(new Word.TableCell(new Word.Paragraph(new Word.Run(new Word.Text(h)))));
                table.AppendChild(header);

                foreach (var o in orders)
                {
                    var row = new Word.TableRow();
                    var cells = new[]
                    {
                        o.Id.ToString(),
                        o.Clients != null ? o.Clients.FullName : "",
                        o.Users   != null ? o.Users.FullName   : "",
                        o.OrderDate.ToString("yyyy-MM-dd"),
                        o.Status,
                        o.TotalAmount.ToString("0.00")
                    };
                    foreach (var v in cells)
                        row.AppendChild(new Word.TableCell(new Word.Paragraph(new Word.Run(new Word.Text(v)))));
                    table.AppendChild(row);
                }

                body.AppendChild(table);
            }
        }

        // ---------------- PDF ----------------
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
                    page.Header().Text("Ritual Services — Orders Report").FontSize(18).Bold();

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
                                h.Cell().Text(t).Bold();
                        });

                        foreach (var o in list)
                        {
                            table.Cell().Text(o.Id.ToString());
                            table.Cell().Text(o.Clients != null ? o.Clients.FullName : "");
                            table.Cell().Text(o.Users != null ? o.Users.FullName : "");
                            table.Cell().Text(o.OrderDate.ToString("yyyy-MM-dd"));
                            table.Cell().Text(o.Status);
                            table.Cell().Text(o.TotalAmount.ToString("0.00"));
                        }
                    });
                });
            }).GeneratePdf(path);
        }
    }
}