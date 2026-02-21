using SendGrid;
using SendGrid.Helpers.Mail;

namespace Demo.Services;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlContent);
    Task SendContactFormEmailAsync(string name, string email, string subject, string message);
}

public class EmailService : IEmailService
{
    private readonly SendGridClient _client;
    private readonly string _fromEmail;
    private readonly string _fromName;

    public EmailService(IConfiguration configuration)
    {
        var apiKey = configuration["SendGrid:ApiKey"] ?? throw new InvalidOperationException("SendGrid API key not configured");
        _client = new SendGridClient(apiKey);
        _fromEmail = configuration["SendGrid:FromEmail"] ?? "noreply@portfolio.com";
        _fromName = configuration["SendGrid:FromName"] ?? "Portfolio";
    }

    public async Task SendEmailAsync(string toEmail, string subject, string htmlContent)
    {
        var from = new EmailAddress(_fromEmail, _fromName);
        var to = new EmailAddress(toEmail);
        var msg = MailHelper.CreateSingleEmail(from, to, subject, null, htmlContent);
        await _client.SendEmailAsync(msg);
    }

    public async Task SendContactFormEmailAsync(string name, string email, string subject, string message)
    {
        var htmlContent = $@"
            <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>New Contact Form Submission</h2>
                    <p><strong>Name:</strong> {name}</p>
                    <p><strong>Email:</strong> {email}</p>
                    <p><strong>Subject:</strong> {subject}</p>
                    <p><strong>Message:</strong></p>
                    <p>{message}</p>
                </body>
            </html>";

        await SendEmailAsync(_fromEmail, $"New Contact: {subject}", htmlContent);
    }
}
