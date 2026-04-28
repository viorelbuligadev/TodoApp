using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace TodoApp.Api.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly Func<ISmtpClient> _clientFactory;

    public SmtpEmailSender(string host, int port, string fromEmail, string fromName)
        : this(host, port, fromEmail, fromName, () => new SmtpClient())
    {
    }

    public SmtpEmailSender(string host, int port, string fromEmail, string fromName, Func<ISmtpClient> clientFactory)
    {
        _host = host;
        _port = port;
        _fromEmail = fromEmail;
        _fromName = fromName;
        _clientFactory = clientFactory;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_fromName, _fromEmail));
        message.To.Add(new MailboxAddress(string.Empty, toEmail));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var client = _clientFactory();
        await client.ConnectAsync(_host, _port, SecureSocketOptions.None);
        await client.SendAsync(message).ConfigureAwait(false);
        await client.DisconnectAsync(quit: true);
    }
}
