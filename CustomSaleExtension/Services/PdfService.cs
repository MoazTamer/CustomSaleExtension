

using CustomSaleExtension.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;

namespace CustomSaleExtension.Services
{
    public class PdfService : IPdfService
    {
        private readonly ApplicationDbContext _context;

        public PdfService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> GenerateSaleOrderPdfAsync(int saleOrderId)
        {
            var saleOrder = await _context.SaleOrders
                .Include(s => s.Partner)
                .Include(s => s.OrderLines)
                .FirstOrDefaultAsync(s => s.Id == saleOrderId);

            if (saleOrder == null)
            {
                throw new Exception("Sale order not found");
            }

            using (var ms = new MemoryStream())
            {
                // Create PDF document
                var document = new Document(PageSize.A4, 50, 50, 50, 50);
                var writer = PdfWriter.GetInstance(document, ms);
                document.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                // Main title
                var title = new Paragraph($"Sale Order Report - {saleOrder.Name}", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20;
                document.Add(title);

                // Order info
                document.Add(new Paragraph($"Order Date: {saleOrder.OrderDate:dd/MM/yyyy HH:mm}", normalFont));
                document.Add(new Paragraph($"Customer: {saleOrder.Partner?.Name}", normalFont));
                document.Add(new Paragraph($"Total Amount: {saleOrder.AmountTotal:N2} EGP", normalFont));
                document.Add(new Paragraph(" ", normalFont)); // spacing

                // Delivery Note
                if (!string.IsNullOrEmpty(saleOrder.DeliveryNote))
                {
                    var noteHeader = new Paragraph("Delivery Note:", headerFont);
                    noteHeader.SpacingBefore = 10;
                    noteHeader.SpacingAfter = 5;
                    document.Add(noteHeader);

                    var noteContent = new Paragraph(saleOrder.DeliveryNote, normalFont);
                    noteContent.Alignment = Element.ALIGN_LEFT;
                    noteContent.SpacingAfter = 20;
                    document.Add(noteContent);
                }

                // Order Lines Table
                var tableHeader = new Paragraph("Order Lines:", headerFont);
                tableHeader.SpacingBefore = 10;
                tableHeader.SpacingAfter = 10;
                document.Add(tableHeader);

                // Create table with 5 columns
                var table = new PdfPTable(5);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 1f, 3f, 1.5f, 2f, 2f });

                // Table header
                AddTableHeader(table, "#", headerFont);
                AddTableHeader(table, "Product Name", headerFont);
                AddTableHeader(table, "Quantity", headerFont);
                AddTableHeader(table, "Unit Price", headerFont);
                AddTableHeader(table, "Subtotal", headerFont);

                // Table content
                int rowNum = 1;
                foreach (var line in saleOrder.OrderLines)
                {
                    AddTableCell(table, rowNum.ToString(), normalFont);
                    AddTableCell(table, line.ProductName, normalFont);
                    AddTableCell(table, line.Quantity.ToString(), normalFont);
                    AddTableCell(table, $"{line.UnitPrice:N2}", normalFont);
                    AddTableCell(table, $"{line.Subtotal:N2}", normalFont);
                    rowNum++;
                }

                // Total row
                var totalCell = new PdfPCell(new Phrase("Total:", headerFont));
                totalCell.Colspan = 4;
                totalCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                totalCell.BackgroundColor = new BaseColor(240, 240, 240);
                totalCell.Padding = 5;
                table.AddCell(totalCell);

                var totalValueCell = new PdfPCell(new Phrase($"{saleOrder.AmountTotal:N2} EGP", headerFont));
                totalValueCell.HorizontalAlignment = Element.ALIGN_CENTER;
                totalValueCell.BackgroundColor = new BaseColor(240, 240, 240);
                totalValueCell.Padding = 5;
                table.AddCell(totalValueCell);

                document.Add(table);

                // Footer
                var footer = new Paragraph($"\nGenerated on: {DateTime.Now:dd/MM/yyyy HH:mm}", normalFont);
                footer.Alignment = Element.ALIGN_CENTER;
                footer.SpacingBefore = 30;
                document.Add(footer);

                document.Close();
                writer.Close();

                return ms.ToArray();
            }
        }

        private void AddTableHeader(PdfPTable table, string text, Font font)
        {
            var cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = new BaseColor(200, 200, 200);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 5;
            table.AddCell(cell);
        }

        private void AddTableCell(PdfPTable table, string text, Font font)
        {
            var cell = new PdfPCell(new Phrase(text, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 5;
            table.AddCell(cell);
        }
    }
}
