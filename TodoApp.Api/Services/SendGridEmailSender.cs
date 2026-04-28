using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace TodoApp.Api.Services;

public class SendGridEmailSender : IEmailSender
{
    private readonly ISendGridClient _client;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly ILogger<SendGridEmailSender> _logger;

    public SendGridEmailSender(ISendGridClient client, string fromEmail, string fromName, ILogger<SendGridEmailSender> logger)
    {
        _client = client;
        _fromEmail = fromEmail;
        _fromName = fromName;
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        var message = new SendGridMessage
        {
            From = new EmailAddress(_fromEmail, _fromName),
            Subject = subject,
            HtmlContent = htmlBody
        };

        message.AddTo(new EmailAddress(toEmail));

        var response = await _client.SendEmailAsync(message);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Body.ReadAsStringAsync();
            _logger.LogError("SendGrid rejected email to {ToEmail}. Status: {Status}. Body: {Body}",
                toEmail, response.StatusCode, responseBody);
            throw new InvalidOperationException($"SendGrid error {response.StatusCode}: {responseBody}");
        }

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Email sent to {ToEmail} via SendGrid. Subject: {Subject}", toEmail, subject);
        }
    }
}
