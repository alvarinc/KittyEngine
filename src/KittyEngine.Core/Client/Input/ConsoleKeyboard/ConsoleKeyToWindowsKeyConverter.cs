using KittyEngine.Core.Client.Input.Models;

namespace KittyEngine.Core.Client.Input.ConsoleKeyboard
{
    public class ConsoleKeyToGameKeyConverter
    {
        private readonly Dictionary<ConsoleKey, GameKey> _consoleKeyToGameKeyMap;
        private readonly Dictionary<GameKey, ConsoleKey> _gameKeyToConsoleKeyMap;

        public ConsoleKeyToGameKeyConverter()
        {
            _consoleKeyToGameKeyMap = new Dictionary<ConsoleKey, GameKey>();
            _gameKeyToConsoleKeyMap = new Dictionary<GameKey, ConsoleKey>();

            PopulateMappings();
        }

        /// <summary>
        /// Converts a ConsoleKey to a Game Key.
        /// </summary>
        public GameKey? Convert(ConsoleKey consoleKey)
        {
            if (_consoleKeyToGameKeyMap.TryGetValue(consoleKey, out var gameKey))
            {
                return gameKey;
            }
            return null;
        }

        /// <summary>
        /// Converts a set of ConsoleKey to a set of Game Key.
        /// </summary>
        public List<GameKey> Convert(IEnumerable<ConsoleKey> consoleKeys)
        {
            var keys = new List<GameKey>();

            foreach (var consoleKey in consoleKeys)
            {
                var key = Convert(consoleKey);
                if (key.HasValue)
                {
                    keys.Add(key.Value);
                }
            }

            return keys;
        }

        /// <summary>
        /// Converts a Game Key to a ConsoleKey.
        /// </summary>
        public ConsoleKey? Convert(GameKey gameKey)
        {
            if (_gameKeyToConsoleKeyMap.TryGetValue(gameKey, out var consoleKey))
            {
                return consoleKey;
            }
            return null;
        }

        /// <summary>
        /// Converts a set of Game Key to a set of ConsoleKey.
        /// </summary>
        public List<ConsoleKey> Convert(IEnumerable<GameKey> keys)
        {
            var consoleKeys = new List<ConsoleKey>();

            foreach (var key in keys)
            {
                var consoleKey = Convert(key);
                if (consoleKey.HasValue)
                {
                    consoleKeys.Add(consoleKey.Value);
                }
            }

            return consoleKeys;
        }

        private void PopulateMappings()
        {
            AddMapping(ConsoleKey.None, GameKey.None);

            // Letters (A-Z)
            for (char c = 'A'; c <= 'Z'; c++)
            {
                var consoleKey = (ConsoleKey)Enum.Parse(typeof(ConsoleKey), c.ToString());
                var gameKey = (GameKey)Enum.Parse(typeof(GameKey), c.ToString());
                AddMapping(consoleKey, gameKey);
            }

            // Digits (0-9)
            for (int i = 0; i <= 9; i++)
            {
                var consoleKey = (ConsoleKey)Enum.Parse(typeof(ConsoleKey), $"D{i}");
                var gameKey = (GameKey)Enum.Parse(typeof(GameKey), $"D{i}");
                AddMapping(consoleKey, gameKey);
            }

            // Special Keys
            AddMapping(ConsoleKey.Enter, GameKey.Enter);
            AddMapping(ConsoleKey.Escape, GameKey.Escape);
            AddMapping(ConsoleKey.Spacebar, GameKey.Space);
            AddMapping(ConsoleKey.LeftArrow, GameKey.Left);
            AddMapping(ConsoleKey.UpArrow, GameKey.Up);
            AddMapping(ConsoleKey.RightArrow, GameKey.Right);
            AddMapping(ConsoleKey.DownArrow, GameKey.Down);
            AddMapping(ConsoleKey.LeftWindows, GameKey.LeftShift);
            AddMapping(ConsoleKey.RightWindows, GameKey.RightShift);
        }

        private void AddMapping(ConsoleKey consoleKey, GameKey gameKey)
        {
            _consoleKeyToGameKeyMap[consoleKey] = gameKey;
            _gameKeyToConsoleKeyMap[gameKey] = consoleKey;
        }
    }
}
