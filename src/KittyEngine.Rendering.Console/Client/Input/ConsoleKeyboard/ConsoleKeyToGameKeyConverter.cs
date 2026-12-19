using KittyEngine.Contracts.Client.Input.Models;

namespace KittyEngine.Rendering.Console.Client.Input.ConsoleKeyboard;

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

    public GameKey? Convert(ConsoleKey consoleKey)
    {
        return _consoleKeyToGameKeyMap.TryGetValue(consoleKey, out var gameKey) ? gameKey : null;
    }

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

    public ConsoleKey? Convert(GameKey gameKey)
    {
        return _gameKeyToConsoleKeyMap.TryGetValue(gameKey, out var consoleKey) ? consoleKey : null;
    }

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

        for (char c = 'A'; c <= 'Z'; c++)
        {
            var consoleKey = (ConsoleKey)Enum.Parse(typeof(ConsoleKey), c.ToString());
            var gameKey = (GameKey)Enum.Parse(typeof(GameKey), c.ToString());
            AddMapping(consoleKey, gameKey);
        }

        for (int i = 0; i <= 9; i++)
        {
            var consoleKey = (ConsoleKey)Enum.Parse(typeof(ConsoleKey), $"D{i}");
            var gameKey = (GameKey)Enum.Parse(typeof(GameKey), $"D{i}");
            AddMapping(consoleKey, gameKey);
        }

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
