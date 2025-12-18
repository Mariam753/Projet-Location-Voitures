using System;
using System.IO;
using System.Threading.Tasks;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using MimeKit;
using MailKit.Net.Smtp;
using ITextDocument = iText.Layout.Document; // alias pour lever l'ambiguïté

namespace CarRental.Data.Services
{
    // UNE SEULE interface
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendRentalConfirmationAsync(
            string email,
            string clientName,
            string vehicleName,
            DateTime startDate,
            DateTime endDate);
    }

    // Implémentation unique
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _fromEmail;
        private readonly string _fromPassword;

        public EmailService(string smtpServer, int smtpPort, string fromEmail, string fromPassword)
        {
            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
            _fromEmail = fromEmail;
            _fromPassword = fromPassword;
        }

        // Implémentation publique de SendEmailAsync (requise par l'interface)
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Location Voitures", _fromEmail));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = body }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpServer, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_fromEmail, _fromPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        // Méthode principale pour envoyer la confirmation
        public async Task SendRentalConfirmationAsync(
            string email,
            string clientName,
            string vehicleName,
            DateTime startDate,
            DateTime endDate)
        {
            string subject = "Confirmation de votre réservation - Location Voitures";

            string body = $@"
                <html>
                <body>
                    <h2>Bonjour {clientName},</h2>
                    <p>Votre réservation pour le véhicule <strong>{vehicleName}</strong> est confirmée.</p>
                    <p>Date de début : {startDate:dddd dd MMMM yyyy}</p>
                    <p>Date de fin : {endDate:dddd dd MMMM yyyy}</p>
                    <p>Durée : {(endDate - startDate).Days} jour(s)</p>
                    <p>Merci pour votre confiance !</p>
                </body>
                </html>";

            await SendEmailAsync(email, subject, body);
        }

        // Méthode PDF optionnelle (supprimez si non utilisée)
        private byte[] GeneratePdfReceipt(string clientName, string vehicleName, DateTime startDate, DateTime endDate)
        {
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var document = new ITextDocument(pdf, PageSize.A4);

            var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            document.Add(new Paragraph("Reçu de réservation")
                .SetFont(font)
                .SetFontSize(18)
                .SetTextAlignment(TextAlignment.CENTER));

            document.Add(new Paragraph($"Client: {clientName}"));
            document.Add(new Paragraph($"Véhicule: {vehicleName}"));
            document.Add(new Paragraph($"Date de début: {startDate:dd/MM/yyyy}"));
            document.Add(new Paragraph($"Date de fin: {endDate:dd/MM/yyyy}"));

            document.Close();
            return ms.ToArray();
        }
    }
}