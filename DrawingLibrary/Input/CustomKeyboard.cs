using DrawingLibrary.Input;
using DrawingLibrary.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;

namespace DrawingLibrary.Input
{
    public class CustomKeyboard: ICustomKeyboard
    {
        private KeyboardState _previous;
        private KeyboardState _current;
        private static readonly CustomKeyboard _instance = new CustomKeyboard();
        public static CustomKeyboard Instance => _instance;
        private CustomKeyboard()
        {
            this._current = Keyboard.GetState();
            this._previous = _current;
        }

        public bool IsKeyClicked(Keys key)
        {
            return _previous.IsKeyUp(key) && _current.IsKeyDown(key);
        }
        
        public bool IsKeyDown(Keys key)
        {
            return _current.IsKeyDown(key);
        }


        public void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }
    }
}