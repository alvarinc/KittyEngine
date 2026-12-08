namespace KittyEngine.Core.Server
{
    public class GameCommandInput
    {
        public const string Join = "join";
        public const string Joined = "joined";
        public const string Exit = "exit";
        public const string Move = "move";
        public const string Move3D = "move3d";
        public const string Jump = "jump";
        public const string Rotate3D = "rotate3d";
        public const string LoadMap = "loadmap";
        public const string Synchronize = "sync";

        public string Command { get; set; } = string.Empty;
        public Dictionary<string, string> Args { get; set; } = new();
        public long CommandSequence { get; set; }
        public long ClientTick { get; set; }

        public GameCommandInput()
        {

        }

        public GameCommandInput(string commandName)
        {
            Command = commandName ?? throw new ArgumentNullException(nameof(commandName));
        }

        public GameCommandInput WithArgument(string key, string value)
        {
            Args[key] = value;
            return this;
        }

        public bool TryGetArgument(string key, out string value)
        {
            return Args.TryGetValue(key, out value!);
        }
    }
}
