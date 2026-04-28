using Microsoft.Extensions.Logging;
using Moq;
using SendGrid;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class SendGridEmailSenderBuilder
{
    public Mock<ISendGridClient> SendGridClient { get; } = new();
    private string _fromEmail = "noreply@test.local";
    private string _fromName = "TestSender";

    public SendGridEmailSenderBuilder WithFromEmail(string fromEmail)
    {
        _fromEmail = fromEmail;
        return this;
    }

    public SendGridEmailSenderBuilder WithFromName(string fromName)
    {
        _fromName = fromName;
        return this;
    }

    public SendGridEmailSender Build()
    {
        return new SendGridEmailSender(
            SendGridClient.Object,
            _fromEmail,
            _fromName,
            Mock.Of<ILogger<SendGridEmailSender>>());
    }
}
