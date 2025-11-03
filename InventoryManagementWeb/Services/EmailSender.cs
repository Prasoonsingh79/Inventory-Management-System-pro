using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace InventoryManagementWeb.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Dummy implementation for development - do nothing
            return Task.CompletedTask;
        }
    }
}
