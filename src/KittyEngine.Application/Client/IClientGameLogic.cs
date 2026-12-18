using KittyEngine.Application.Server;
using KittyEngine.Contracts;

namespace KittyEngine.Application.Client
{
    public interface IClientGameLogic
    {
        void Bind(INetworkAdapter networkAdapter);

        void HandleServerMessage(GameCommandInput input);

        void HandleServerSnapshot(GameStateSnapshotMessage snapshot);

        void SimulationLoop();

        void RunSimulation(CancellationToken cancellationToken);

        void NetworkLoop(CancellationToken cancellationToken);
    }
}
