using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace DrawingLibrary.Graphics
{
    public class Screen :  IScreen
    {
        private GraphicsDevice _graphicsDevice;
        private RenderTarget2D _renderTarget;

        private bool _isSet;
        private bool _isDisposed;

        public int Width => _renderTarget.Width;
        public int Height => _renderTarget.Height;

        private Microsoft.Xna.Framework.Color _backgroundColor ;

        public Screen(GraphicsDevice graphicsDevice, int width, int height)
        {
            _backgroundColor = Microsoft.Xna.Framework.Color.CornflowerBlue;
            _graphicsDevice = graphicsDevice ?? throw new ArgumentNullException(nameof(graphicsDevice));

            if (width <= 0) throw new ArgumentException("Width must be positive.", nameof(width));
            if (height <= 0) throw new ArgumentException("Height must be positive.", nameof(height));
            _renderTarget = new RenderTarget2D(
                _graphicsDevice,
                width,
                height
            );

            _isSet = false;
            _isDisposed = false;
        }

        public void SetColor(Microsoft.Xna.Framework.Color color)
        {
            _backgroundColor = color;
        }
        public void Set()
        {
            if (_isSet)
                throw new Exception("Screen is already set.");
            _graphicsDevice.SetRenderTarget(_renderTarget);
            _graphicsDevice.Clear(_backgroundColor);
            _isSet = true;
        }


        public void UnSet()
        {
            if (!_isSet)
                throw new Exception("Screen is not set.");

            _graphicsDevice.SetRenderTarget(null);
            _isSet = false;
        }
        public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
        {
            if (spritesRenderer == null)
                throw new ArgumentNullException(nameof(spritesRenderer));

            Microsoft.Xna.Framework.Rectangle destRect = CalculateDestinationRectangle();

            spritesRenderer.Begin(textureFiltering);
            spritesRenderer.Draw(_renderTarget, destRect, Microsoft.Xna.Framework.Color.White);
            spritesRenderer.End();
        }

        public Microsoft.Xna.Framework.Rectangle CalculateDestinationRectangle()
        {
            Viewport viewport = _graphicsDevice.Viewport;
            float targetAspect = (float)Width / Height;
            float windowAspect = (float)viewport.Width / viewport.Height;

            int destWidth, destHeight;
            int destX, destY;
            if (windowAspect > targetAspect)
            {
                destHeight = viewport.Height;
                destWidth = (int)(destHeight * targetAspect);
                destX = (viewport.Width - destWidth) / 2;
                destY = 0;
            }
            else
            {
                destWidth = viewport.Width;
                destHeight = (int)(destWidth / targetAspect);
                destX = 0;
                destY = (viewport.Height - destHeight) / 2;
            }

            return new Microsoft.Xna.Framework.Rectangle(destX, destY, destWidth, destHeight);
        }
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _renderTarget?.Dispose();
            _isDisposed = true;
        }
    }
}
