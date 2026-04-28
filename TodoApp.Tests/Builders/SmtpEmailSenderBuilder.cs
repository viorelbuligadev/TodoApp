using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Moq;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class SmtpEmailSenderBuilder
{
    public Mock<ISmtpClient> SmtpClient { get; } = new();
    private string _host = "localhost";
    private int _port = 1025;
    private string _fromEmail = "noreply@test.local";
    private string _fromName = "TestSender";

    public SmtpEmailSenderBuilder()
    {
        SmtpClient
            .Setup(c => c.ConnectAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<SecureSocketOptions>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SmtpClient
            .Setup(c => c.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>(), It.IsAny<ITransferProgress?>()))
            .ReturnsAsync(string.Empty);
        SmtpClient
            .Setup(c => c.DisconnectAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    public SmtpEmailSenderBuilder WithHost(string host)
    {
        _host = host;
        return this;
    }

    public SmtpEmailSenderBuilder WithPort(int port)
    {
        _port = port;
        return this;
    }

    public SmtpEmailSenderBuilder WithFromEmail(string fromEmail)
    {
        _fromEmail = fromEmail;
        return this;
    }

    public SmtpEmailSenderBuilder WithFromName(string fromName)
    {
        _fromName = fromName;
        return this;
    }

    public SmtpEmailSender Build()
    {
        return new SmtpEmailSender(_host, _port, _fromEmail, _fromName, () => SmtpClient.Object);
    }
}
