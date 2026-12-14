using System.IO;
using Acc_Trede_winForms_Buisness.Sales;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Acc_Trede_winForms_Buisness.Global.PDF
{
    public class InvoicesToPdf
    {
        public InvoicesToPdf()
        {
            // تفعيل رخصة المجتمع المجانية
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;
        }
        public string GenerateInvoicePdf(clsSalesInvoices_BLL invoice, string outputFolder, string storeName, string taxNumber)
        {
            Directory.CreateDirectory(outputFolder);
            string filePath = Path.Combine(outputFolder, $"Invoice_{invoice.InvoiceNumber}.pdf");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    // يدعم مقاس A4 أو يمكن تغييره لمقاس حراري 80mm
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    // page.DefaultTextStyle(x => x.FontFamily("Segoe UI").FontSize(11));
                    page.ContentFromRightToLeft(); // دعم كامل للغة العربية RTL

                    // رأس الفاتورة
                    page.Header().Column(col =>
                    {
                        col.Item().Text(storeName).Bold().FontSize(18).FontColor(Colors.Indigo.Darken2).AlignCenter();
                        col.Item().Text($"الرقم الضريبي: {taxNumber}").FontSize(10).AlignCenter();
                        col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text($"فاتورة ضريبية مبسطة رقم: {invoice.InvoiceNumber}").Bold();
                            row.RelativeItem().AlignLeft().Text($"التاريخ: {invoice.Date:yyyy/MM/dd}");
                        });
                        string customerName = invoice.Customer == null ? "أخرى" : invoice.Customer.CustomerName;
                        col.Item().Row(row =>
                        {
                            col.Item().Text($"العميل: {customerName}");
                            row.RelativeItem().AlignLeft().Text($"الوقت: {invoice.Date:HH:mm}");

                        });
                        col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                    // جدول الأصناف
                    page.Content().PaddingVertical(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4); // الصنف
                            columns.RelativeColumn(1); // الكمية
                            columns.RelativeColumn(2); // السعر
                            columns.RelativeColumn(2); // الإجمالي
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("الصنف").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("الكمية").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("السعر").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("الإجمالي").Bold();
                        });

                        foreach (var item in invoice.SalesCart)
                        {
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.ProductName);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Quantity.ToString());
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{item.UnitPrice:N2}");
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{item.LineTotal:N2}");
                        }
                    });

                    // ملخص الإجماليات والتذييل
                    page.Footer().Column(col =>
                    {
                        col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        col.Item().AlignRight().Column(totals =>
                        {
                            totals.Item().Text($"المجموع قبل الضريبة: {invoice.TotalAmount:N2}");
                            totals.Item().Text($"الخصم : {invoice.Discount:N2}");
                            totals.Item().Text($"ضريبة القيمة المضافة: {invoice.TaxAmount:N2}");
                            totals.Item().Text($"الإجمالي النهائي: {invoice.NetAmount:N2}").Bold().FontSize(13);
                        });
                        col.Item().PaddingTop(10).AlignCenter().Text("شكراً لتعاملكم معنا").FontSize(10).FontColor(Colors.Grey.Darken1);
                    });
                });
            }).GeneratePdf(filePath);

            return filePath;
        }
    }
}
