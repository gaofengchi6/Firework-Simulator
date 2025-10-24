using DrawingLibrary.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using DrawingLibrary.Graphics;

namespace DrawingLibrary.Input
{
    public class CustomMouse : ICustomMouse
    {
        private MouseState _previous;
        private MouseState _current;
        private static readonly CustomMouse _instance = new CustomMouse();
        public static CustomMouse Instance => _instance;


        private CustomMouse()
        {
            this._current = Mouse.GetState();
            this._previous = _current;
        }

        /// <summary>
        /// Current mouse position with respect to the window
        /// </summary>
        public Point WindowPosition 
        {
            get { return _current.Position; }
        }

        /// <summary>
        /// Converts the current mouse position to its relative position in the provided screen.
        /// Note, if the position is outside the area of the screen, the method returns null
        /// </summary>
        /// <param name="screen">The screen whose coordinate system the point must be converted to.</param>
        /// <returns>The converted point with respect to the screens coordinate system</returns>
        public Vector2? GetScreenPosition(IScreen screen)
        {
            Rectangle destRect = screen.CalculateDestinationRectangle();
            if (!destRect.Contains(_current.Position))
                return null;
            float normX = (_current.X - destRect.X) / (float)destRect.Width;
            float normY = (_current.Y - destRect.Y) / (float)destRect.Height;
            float virtualX = normX * screen.Width;
            float virtualY = normY * screen.Height;
            return new Vector2(virtualX, virtualY);

        }


        public bool IsLeftButtonClicked() 
        { 
            return _current.LeftButton != ButtonState.Pressed && _previous.LeftButton == ButtonState.Pressed; 
        }
        public bool IsLeftButtonDown()
        {
            return _current.LeftButton == ButtonState.Pressed;
        }
        public bool IsLeftButtonUp()
        {
            return _current.LeftButton != ButtonState.Pressed;
        }
        public bool IsMiddleButtonClicked()
        {
            return _current.MiddleButton != ButtonState.Pressed && _previous.MiddleButton == ButtonState.Pressed;
        }
        public bool IsRightButtonClicked()
        {
            return _current.RightButton != ButtonState.Pressed && _previous.RightButton == ButtonState.Pressed;
        }
        public bool IsRightButtonDown()
        {
            return _current.RightButton == ButtonState.Pressed;
        }
        public bool IsMiddleButtonDown()
        {
            return _current.MiddleButton == ButtonState.Pressed;
        }

        /// <summary>
        /// Updates the states of the mouse. Needs to be called in an update loop
        /// </summary>
        public void Update()
        {
            _previous = _current;
            _current = Mouse.GetState();
        }
    }
}