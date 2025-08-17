using System.IO;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendTemplateEmailAsync(string fromName, string fromEmail, string templateId, object parameters,
            params string[] toEmails);

        Task<bool> SendEmailAsync(string subject, string content, params string[] toEmails);
        Task<bool> SendTradeConfirmationAsync(string toEmail, string name, string datetime, Stream stream);
        Task<bool> SendMonthlyOutstandingAssetsAsync(string toEmail, string datetime, Stream stream);
    }
}
