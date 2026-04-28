using Moq;
using TodoApp.Api.Repositories;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class ShareServiceBuilder
{
    public Mock<IShareRepository> Repository { get; } = new();

    public ShareService Build()
    {
        return new ShareService(Repository.Object);
    }
}
