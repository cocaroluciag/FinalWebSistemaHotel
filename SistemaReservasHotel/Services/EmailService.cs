using System.Net;
using System.Net.Mail;

namespace SistemaReservasHotel.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarAsync(
            string destinatario,
            string asunto,
            string mensaje)
        {
            var correoEmisor = _configuration["Email:Gmail"];
            var claveAplicacion = _configuration["Email:ClaveAplicacion"];

            if (string.IsNullOrWhiteSpace(correoEmisor) ||
                string.IsNullOrWhiteSpace(claveAplicacion))
            {
                throw new InvalidOperationException(
                    "No está configurada la cuenta de correo electrónico.");
            }

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(
                    correoEmisor,
                    claveAplicacion),
                EnableSsl = true
            };

            using var correo = new MailMessage
            {
                From = new MailAddress(correoEmisor, "Sistema de Reservas"),
                Subject = asunto,
                Body = mensaje,
                IsBodyHtml = true
            };

            correo.To.Add(destinatario);

            await smtp.SendMailAsync(correo);
        }
    }
}