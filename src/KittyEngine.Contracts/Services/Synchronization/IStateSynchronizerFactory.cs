
namespace KittyEngine.Contracts.Synchronization
{
    public interface IStateSynchronizerFactory
    {
        IStateSynchronizer<TSynchronized> Create<TSynchronized>(TSynchronized initial);
    }
}
