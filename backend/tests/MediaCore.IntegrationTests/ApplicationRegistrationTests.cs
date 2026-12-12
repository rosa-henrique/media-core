using MediatR;

using MediaCore.Application;

using Microsoft.Extensions.DependencyInjection;

namespace MediaCore.IntegrationTests;

public sealed class ApplicationRegistrationTests
{
    [Fact]
    public async Task ApplicationRegistersMediatorAndDispatchesRequests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddSingleton<IRequestHandler<TestRequest, string>>(new TestHandler());
        using var provider = services.BuildServiceProvider();

        var sender = provider.GetRequiredService<ISender>();
        string response = await sender.Send(new TestRequest("response")).ConfigureAwait(true);

        Assert.Equal("response", response);
    }

    private sealed record TestRequest(string Value) : IRequest<string>;

    private sealed class TestHandler : IRequestHandler<TestRequest, string>
    {
        public Task<string> Handle(TestRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(request.Value);
    }
}
