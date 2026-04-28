using System.Net;
using System.Net.Http;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Moq;
using SendGrid;
using SendGrid.Helpers.Mail;
using TodoApp.Tests.Builders;

namespace TodoApp.Tests.Services;

public class EmailSenderTests
{
    [Fact]
    public async Task SmtpEmailSender_SendAsync_ConnectsToConfiguredHostAndPort()
    {
        var builder = new SmtpEmailSenderBuilder().WithHost("mailhog").WithPort(1025);

        await builder.Build().SendAsync("to@test.com", "Subject", "<p>Body</p>");

        builder.SmtpClient.Verify(
            c => c.ConnectAsync("mailhog", 1025, SecureSocketOptions.None, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SmtpEmailSender_SendAsync_SendsMessageWithCorrectSubjectAndRecipient()
    {
        var builder = new SmtpEmailSenderBuilder()
            .WithFromEmail("sender@test.com")
            .WithFromName("Sender Name");
        MimeMessage? captured = null;
        builder.SmtpClient
            .Setup(c => c.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>(), It.IsAny<ITransferProgress?>()))
            .Callback<MimeMessage, CancellationToken, ITransferProgress?>((msg, _, _) => captured = msg)
            .ReturnsAsync(string.Empty);

        await builder.Build().SendAsync("to@test.com", "Hello Subject", "<p>Body</p>");

        Assert.NotNull(captured);
        Assert.Equal("Hello Subject", captured!.Subject);
        Assert.Contains(captured.To.Mailboxes, m => m.Address == "to@test.com");
        Assert.Contains(captured.From.Mailboxes, m => m.Address == "sender@test.com");
    }

    [Fact]
    public async Task SmtpEmailSender_SendAsync_DisconnectsWithQuitAfterSending()
    {
        var builder = new SmtpEmailSenderBuilder();

        await builder.Build().SendAsync("to@test.com", "Subject", "<p>Body</p>");

        builder.SmtpClient.Verify(
            c => c.DisconnectAsync(true, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SendGridEmailSender_SendAsync_CallsSendWithCorrectFromAndTo()
    {
        var builder = new SendGridEmailSenderBuilder()
            .WithFromEmail("sender@test.com")
            .WithFromName("Sender Name");
        SendGridMessage? captured = null;
        var response = new Response(HttpStatusCode.OK, new StringContent(string.Empty), null!);
        builder.SendGridClient
            .Setup(c => c.SendEmailAsync(It.IsAny<SendGridMessage>(), It.IsAny<CancellationToken>()))
            .Callback<SendGridMessage, CancellationToken>((msg, _) => captured = msg)
            .ReturnsAsync(response);

        await builder.Build().SendAsync("to@test.com", "Hello Subject", "<p>Body</p>");

        Assert.NotNull(captured);
        Assert.Equal("sender@test.com", captured!.From.Email);
        Assert.Equal("Hello Subject", captured.Subject);
        Assert.Contains(captured.Personalizations[0].Tos, t => t.Email == "to@test.com");
    }

    [Fact]
    public async Task SendGridEmailSender_SendAsync_SuccessResponse_DoesNotThrow()
    {
        var builder = new SendGridEmailSenderBuilder();
        var response = new Response(HttpStatusCode.Accepted, new StringContent(string.Empty), null!);
        builder.SendGridClient
            .Setup(c => c.SendEmailAsync(It.IsAny<SendGridMessage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        await builder.Build().SendAsync("to@test.com", "Subject", "<p>Body</p>");
    }

    [Fact]
    public async Task SendGridEmailSender_SendAsync_NonSuccessResponse_ThrowsInvalidOperationException()
    {
        var builder = new SendGridEmailSenderBuilder();
        var response = new Response(HttpStatusCode.BadRequest, new StringContent("bad request"), null!);
        builder.SendGridClient
            .Setup(c => c.SendEmailAsync(It.IsAny<SendGridMessage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => builder.Build().SendAsync("to@test.com", "Subject", "<p>Body</p>"));
    }

    [Fact]
    public async Task SendGridEmailSender_SendAsync_NonSuccessResponse_IncludesStatusCodeInException()
    {
        var builder = new SendGridEmailSenderBuilder();
        var response = new Response(HttpStatusCode.Unauthorized, new StringContent("unauthorized"), null!);
        builder.SendGridClient
            .Setup(c => c.SendEmailAsync(It.IsAny<SendGridMessage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => builder.Build().SendAsync("to@test.com", "Subject", "<p>Body</p>"));

        Assert.Contains("Unauthorized", exception.Message);
    }
}
