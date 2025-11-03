using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using InventoryManagementWeb.Models;
using System.Linq;
using System.IO;

namespace InventoryManagementWeb.Documents
{
    public class InvoiceDocument : IDocument
    {
        private readonly Invoice _invoice;

        public InvoiceDocument(Invoice invoice)
        {
            _invoice = invoice;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(50);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                });
            });
        }

        void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeColumn().Column(column =>
                {
                    column.Item().Text($"INVOICE #{_invoice.InvoiceId}")
                        .FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);

                    column.Item().Text(text =>
                    {
                        text.Span("Date: ").SemiBold();
                        text.Span($"{_invoice.Date:dd MMMM yyyy}");
                    });
                });

                row.ConstantColumn(200).Column(column =>
                {
                    column.Spacing(5);
                    column.Item().BorderBottom(1).PaddingBottom(5).Text("Bill To").SemiBold();
                    column.Item().Text(_invoice.Customer?.Name ?? "");
                    column.Item().Text(_invoice.Customer?.Email ?? "");
                    column.Item().Text(_invoice.Customer?.Phone ?? "");
                    column.Item().Text(_invoice.Customer?.Address ?? "");
                });
            });
        }

        void ComposeContent(IContainer container)
        {
            container.PaddingVertical(20).Column(column =>
            {
                column.Spacing(20);

                // Invoice Items Table
                column.Item().Table(table =>
                {
                    // Define columns
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(25);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(2);
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("#");
                        header.Cell().Element(CellStyle).Text("Product");
                        header.Cell().Element(CellStyle).AlignRight().Text("Qty");
                        header.Cell().Element(CellStyle).AlignRight().Text("Unit Price");
                        header.Cell().Element(CellStyle).AlignRight().Text("Total");

                        static IContainer CellStyle(IContainer container) => container
                            .BorderBottom(1)
                            .BorderColor(Colors.Grey.Lighten1)
                            .PaddingVertical(5);
                    });

                    // Items
                    int index = 1;
                    foreach (var item in _invoice.InvoiceItems)
                    {
                        table.Cell().Element(CellStyle).Text(index++.ToString());
                        table.Cell().Element(CellStyle).Text(item.Product?.Name ?? "");
                        table.Cell().Element(CellStyle).AlignRight().Text(item.Quantity.ToString());
                        table.Cell().Element(CellStyle).AlignRight().Text($"${item.Product?.Price:N2}");
                        table.Cell().Element(CellStyle).AlignRight().Text($"${item.TotalPrice:N2}");

                        static IContainer CellStyle(IContainer container) => container
                            .BorderBottom(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .PaddingVertical(5);
                    }

                    // Total
                    var total = _invoice.InvoiceItems.Sum(i => i.TotalPrice);
                    table.Cell().ColumnSpan(4).Element(TotalCellStyle).AlignRight().Text("Total");
                    table.Cell().Element(TotalCellStyle).AlignRight().Text($"${total:N2}");

                    static IContainer TotalCellStyle(IContainer container) => container
                        .BorderBottom(1)
                        .BorderColor(Colors.Grey.Medium)
                        .PaddingVertical(5);
                });

                // Thank you message
                column.Item().PaddingTop(10).Text("Thank you for your business!")
                    .FontSize(14)
                    .Italic()
                    .AlignRight();
            });
        }

        // Generate PDF document as byte array
        public byte[] GeneratePdf()
        {
            using var stream = new MemoryStream();
            this.GeneratePdf(stream);
            return stream.ToArray();
        }

        public void GeneratePdf(Stream stream)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                    });
                });
            });

            document.GeneratePdf(stream);
        }
    }
}
