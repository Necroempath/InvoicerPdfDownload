using InvoiceManagerApi.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace InvoiceManagerApiFinal.Services.Implementations;

public class InvoicePdfDocument : IDocument
{
    private readonly Invoice _invoice;

    public InvoicePdfDocument(Invoice invoice)
    {
        _invoice = invoice;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(40);

            page.Header().Element(ComposeHeader);

            page.Content().PaddingTop(20).Column(column =>
            {
                column.Spacing(20);

                column.Item().Element(ComposeCustomerSection);
                column.Item().Element(ComposeInvoiceInfo);
                column.Item().Element(ComposeTable);
                column.Item().Element(ComposeSummary);
            });

            page.Footer()
                .AlignCenter()
                .Text(x =>
                {
                    x.Span("Generated at ");
                    x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm"))
                        .SemiBold();
                });
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("INVOICE")
                    .FontSize(28)
                    .Bold();

                column.Item().Text($"Invoice No: {_invoice.Id}");
                column.Item().Text($"Status: {_invoice.Status}");
            });

            row.ConstantItem(200).AlignRight().Column(column =>
            {
                column.Item().Text("Individia Store").Bold();
                column.Item().Text("contact@email.com");
                column.Item().Text("+1-981-11-61");
            });
        });
    }

    private void ComposeCustomerSection(IContainer container)
    {
        container
            .Column(column =>
            {
                column.Item().Text("Billed To").Bold().FontSize(14);

                column.Item().Text(_invoice.Customer.Name);
                column.Item().Text(_invoice.Customer.Email);
                column.Item().Text(_invoice.Customer.Address ?? "No address");
                column.Item().Text(_invoice.Customer.PhoneNumber ?? "No phone");
            });
    }

    private void ComposeInvoiceInfo(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text($"Start Date: {_invoice.StartDate:yyyy-MM-dd}");
            row.RelativeItem().Text($"End Date: {_invoice.EndDate:yyyy-MM-dd}");
        });
    }

    private void ComposeTable(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(40);
                columns.RelativeColumn();
                columns.ConstantColumn(80);
                columns.ConstantColumn(80);
                columns.ConstantColumn(100);
            });

            table.Header(header =>
            {
                header.Cell().Border(1).Padding(5).Text("No").Bold();
                header.Cell().Border(1).Padding(5).Text("Service").Bold();
                header.Cell().Border(1).Padding(5).AlignRight().Text("Qty").Bold();
                header.Cell().Border(1).Padding(5).AlignRight().Text("Rate").Bold();
                header.Cell().Border(1).Padding(5).AlignRight().Text("Sum").Bold();
            });

            foreach (var row in _invoice.Rows)
            {
                table.Cell().Border(1).Padding(5).Text(row.Id.ToString());
                table.Cell().Border(1).Padding(5).Text(row.Service);
                table.Cell().Border(1).Padding(5).AlignRight().Text(row.Quantity.ToString("0.##"));
                table.Cell().Border(1).Padding(5).AlignRight().Text(row.Rate.ToString("0.00") + '$');
                table.Cell().Border(1).Padding(5).AlignRight().Text(row.Sum.ToString("0.00") + '$');
            }
        });
    }

    private void ComposeSummary(IContainer container)
    {
        container.AlignRight()
            .Column(column =>
            {
                column.Item().Text($"Total: {_invoice.TotalSum:0.00}")
                    .FontSize(16)
                    .Bold();

                if (!string.IsNullOrWhiteSpace(_invoice.Comment))
                {
                    column.Item().PaddingTop(10)
                        .Text($"Comment: {_invoice.Comment}");
                }
            });
    }
}