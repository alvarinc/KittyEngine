using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class SimulationLoopContractTests
{
    [Fact]
    public void CancellationToken_CanRepresentAnAlreadyStoppedSimulation()
    {
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();

        Assert.True(cancellationSource.Token.IsCancellationRequested);
    }
}
