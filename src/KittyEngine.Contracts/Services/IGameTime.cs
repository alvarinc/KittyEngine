
namespace KittyEngine.Contracts.Services
{
    public interface IGameTime
    {
        TimeSpan DeltaTime { get; }
        TimeSpan TotalTime { get; }
        long Tick { get; }
        TimeSpan? FixedDeltaTime { get; set; }
        void Reset();
        void Restart();
        void Pause();
        void Start();
        void AdvanceTick();
    }
}
