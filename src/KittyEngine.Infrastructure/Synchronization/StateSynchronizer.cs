using KittyEngine.Contracts.Synchronization;
using KittyEngine.Infrastructure.Common;
using Microsoft.AspNetCore.JsonPatch;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace KittyEngine.Infrastructure.Synchronization;

public class StateSynchronizer<TSynchronized> : IStateSynchronizer<TSynchronized>
{
    private sealed class SynchronizationContractResolver : DefaultContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            return base.CreateProperties(type, memberSerialization)
                .Where(p => !string.Equals(p.PropertyName, "MapBvhTree", StringComparison.Ordinal))
                .ToList();
        }
    }

    private static readonly JsonSerializerSettings SerializerSettings = new()
    {
        ContractResolver = new SynchronizationContractResolver(),
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
    };

    private static readonly JsonSerializer Serializer = JsonSerializer.Create(SerializerSettings);

    private readonly JObject _initial;
    private readonly TSynchronized _synchronized;

    public StateSynchronizer(TSynchronized initial)
    {
        _initial = JObject.FromObject(initial, Serializer);
        _synchronized = initial;
    }

    public JsonPatchDocument GetJsonPatch()
    {
        var updated = JObject.FromObject(_synchronized, Serializer);
        return JsonDiffPatch.Diff(_initial, updated);
    }

    public string GetJsonSerializedState()
    {
        return JsonConvert.SerializeObject(_synchronized, SerializerSettings);
    }
}
