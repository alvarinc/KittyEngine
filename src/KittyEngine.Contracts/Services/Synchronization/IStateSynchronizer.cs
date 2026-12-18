using Microsoft.AspNetCore.JsonPatch;

namespace KittyEngine.Contracts.Synchronization
{
    public interface IStateSynchronizer<TSynchronized>
    {
        JsonPatchDocument GetJsonPatch();
        string GetJsonSerializedState();
    }
}
