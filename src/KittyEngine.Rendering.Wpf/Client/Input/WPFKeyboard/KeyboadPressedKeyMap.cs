using KittyEngine.Contracts.Client.Input.Models;

namespace KittyEngine.Rendering.Wpf.Client.Input.WPFKeyboard
{
    public class KeyboadPressedKeyMap
    {
        protected HashSet<GameKey> _keyboardPressedKeys = new HashSet<GameKey>();

        public GameKey[] GetPressedKeys() => _keyboardPressedKeys.ToArray();

        public void RegisterKeyboardPressedKey(GameKey key)
        {
            if (!_keyboardPressedKeys.Contains(key))
            {
                _keyboardPressedKeys.Add(key);
            }
        }

        public void RemoveKeyboardPressedKey(GameKey key)
        {
            if (_keyboardPressedKeys.Contains(key))
            {
                _keyboardPressedKeys.Remove(key);
            }
        }

        public void Reset()
        {
            _keyboardPressedKeys.Clear();
        }
    }
}
