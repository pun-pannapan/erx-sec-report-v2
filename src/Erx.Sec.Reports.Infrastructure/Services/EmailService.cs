using Erx.Sec.Reports.Application.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;
using Serilog;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class EmailService : IEmailService
    {
        private readonly ISendGridClient _client;
        private readonly ILogger _logger;

        public EmailService(ISendGridClient client, ILogger logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<bool> SendTemplateEmailAsync(string fromName, string fromEmail, string templateId, object parameters, params string[] toEmails)
        {
            if (!toEmails.Any())
            {
                _logger.Warning("No emails was found");
                return false;
            }

            _logger
                .ForContext("Emails", toEmails, true)
                .Information("Sending email");
            var message = new SendGridMessage
            {
                TemplateId = templateId,
                From = new EmailAddress(fromEmail, fromName)
            };
            message.AddTos(toEmails.Select(e => new EmailAddress(e)).ToList());
            message.SetTemplateData(parameters);
            var response = await _client.SendEmailAsync(message);
            return response.StatusCode == HttpStatusCode.Accepted;
        }

        public async Task<bool> SendEmailAsync(string subject, string content, params string[] toEmails)
        {
            if (!toEmails.Any())
            {
                _logger.Warning("No emails was found");
                return false;
            }

            _logger
                .ForContext("Emails", toEmails, true)
                .Information("Sending email");

            var message = new SendGridMessage
            {
                From = new EmailAddress("do-not-reply@er-x.io", "ERX Notification"),
                Subject = subject,
                HtmlContent = content,
                PlainTextContent = content
            };
            message.AddTos(toEmails.Select(e => new EmailAddress(e)).ToList());
            var response = await _client.SendEmailAsync(message);
            return response.StatusCode == HttpStatusCode.Accepted;
        }

        public async Task<bool> SendTradeConfirmationAsync(string toEmail, string name, string datetime, Stream stream)
        {
            var message = new SendGridMessage
            {
                TemplateId = "d-86ba9ffcefc74e8f8774495cdc579445",
                From = new EmailAddress("do-not-reply@er-x.io", "ERX Notification"),
            };
            var parameters = new
            {
                fullName = name,
                yesterdayDate = datetime
            };
            message.AddTo(toEmail);
            message.SetTemplateData(parameters);
            await message.AddAttachmentAsync("DailyTradeConfirmationReport.pdf", stream, "application/pdf", "attachment", $"1234_{DateTime.UtcNow:yyyy-MM-dd}");
            var response = await _client.SendEmailAsync(message);
            var content = await response.Body.ReadAsStringAsync();
            return response.StatusCode == HttpStatusCode.Accepted;
        }

        public async Task<bool> SendMonthlyOutstandingAssetsAsync(string toEmail, string datetime, Stream stream)
        {
            var message = new SendGridMessage
            {
                TemplateId = "d-aeb72c138958496bbcd7116503a75894",
                From = new EmailAddress("do-not-reply@er-x.io", "ERX Notification"),
            };
            var parameters = new
            {
                email = toEmail
            };
            message.AddTo(toEmail);
            message.SetTemplateData(parameters);
            await message.AddAttachmentAsync($"OutstandingAssetsReport-{datetime}.pdf", stream, "application/pdf", "attachment", $"1234_{DateTime.UtcNow:yyyy-MM-dd}");
            var response = await _client.SendEmailAsync(message);
            var content = await response.Body.ReadAsStringAsync();
            return response.StatusCode == HttpStatusCode.Accepted;
        }
    }
}
