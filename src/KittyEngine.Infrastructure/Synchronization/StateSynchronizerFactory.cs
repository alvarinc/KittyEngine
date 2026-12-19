
using KittyEngine.Contracts.Synchronization;

namespace KittyEngine.Infrastructure.Synchronization
{
    public class StateSynchronizerFactory : IStateSynchronizerFactory
    {
        public IStateSynchronizer<TSynchronized> Create<TSynchronized>(TSynchronized initial)
        {
            return new StateSynchronizer<TSynchronized>(initial);
        }
    }
}
