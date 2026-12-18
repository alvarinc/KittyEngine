using System.Diagnostics;

namespace KittyEngine.Infrastructure.Services
{
    public class GameTime
    {
        private Stopwatch _totalStopwatch;
        private Stopwatch _deltaStopwatch;

        public TimeSpan? FixedDeltaTime { get; set; }

        public GameTime()
        {
            _totalStopwatch = new Stopwatch();
            _deltaStopwatch = new Stopwatch();
        }

        public void Reset()
        {
            _totalStopwatch.Reset();
            _deltaStopwatch.Reset();
            Tick = 0;
        }

        public void Restart()
        {
            _totalStopwatch.Restart();
            _deltaStopwatch.Restart();
        }

        public void Pause()
        {
            _totalStopwatch.Stop();
            _deltaStopwatch.Stop();
        }

        public void Start()
        {
            _totalStopwatch.Start();
            _deltaStopwatch.Start();
        }

        public void Mark()
        {
            _deltaStopwatch.Restart();
        }

        public void AdvanceTick()
        {
            Tick++;
        }

        public long Tick { get; private set; }
        public TimeSpan DeltaTime => FixedDeltaTime ?? _deltaStopwatch.Elapsed;
        public TimeSpan TotalTime => _totalStopwatch.Elapsed;
    }
}
