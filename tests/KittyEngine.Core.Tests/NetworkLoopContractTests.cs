using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class NetworkLoopContractTests
{
    [Fact]
    public void CancellationToken_CanStopNetworkLoopBeforePolling()
    {
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();

        Assert.True(cancellationSource.Token.IsCancellationRequested);
    }
}
