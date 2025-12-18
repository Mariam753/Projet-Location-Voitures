using System;
using CarRental.Domain.Entities;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using ITextDocument = iText.Layout.Document; // alias pour lever l'ambiguïté
using iText.Layout.Element;
using iText.Layout.Properties;
using OfficeOpenXml.Drawing; // si tu utilises EPPlus pour Excel
using System.IO;

namespace CarRental.Data.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateRentalReceipt(Rental rental)
        {
            using var ms = new MemoryStream();

            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);

            // Utilisation de l'alias ITextDocument pour éviter l'ambiguïté
            var document = new ITextDocument(pdf, PageSize.A4);

            var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            document.Add(
                new Paragraph("Test PDF OK")
                    .SetFont(font)
                    .SetFontSize(18)
                    .SetTextAlignment(TextAlignment.CENTER)
            );

            document.Close();
            return ms.ToArray();
        }
    }
}
