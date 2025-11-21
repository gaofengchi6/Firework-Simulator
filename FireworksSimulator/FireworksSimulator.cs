using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using DrawingLibrary.Input;
using DrawingLibrary.Graphics;
using DrawingLibrary;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using Fireworks;
using System.Diagnostics;

namespace FireworksSimulator
{
    public class FireworksSimulator : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private ICustomKeyboard _customKeyboard;
        private ICustomMouse _customMouse;
        private IScreen _screen;
        private ISpritesRenderer _spritesRenderer;
        private IShapesRenderer _shapesRenderer;
        private FireworkEnvironment _fireworkEnvironment;
        private List<IShape> _stars;

        private RenderTarget2D _renderTarget;
        private Texture2D _fadeTexture;

        private readonly Random _random = new Random();

        public FireworksSimulator()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            Window.AllowUserResizing = true;

        }

        protected override void Initialize()
        {
            _stars = new List<IShape>();
            _customKeyboard = CustomKeyboard.Instance;
            _customMouse = CustomMouse.Instance;
            _fireworkEnvironment = new FireworkEnvironment();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _spritesRenderer = new SpritesRenderer(GraphicsDevice);
            _shapesRenderer = new ShapesRenderer(GraphicsDevice);
            _screen = new Screen(GraphicsDevice, 1280, 720);

            _renderTarget = new RenderTarget2D(
                GraphicsDevice,
                1280,
                720,
                false,
                SurfaceFormat.Color,
                DepthFormat.None,
                0,
                RenderTargetUsage.PreserveContents
            );


            _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);
            _fadeTexture.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            _customKeyboard.Update();
            _customMouse.Update();
            if (_customMouse.IsLeftButtonClicked())
            {
                Vector2? pos = _customMouse.GetScreenPosition(_screen);
                if (pos.HasValue)
                {
                    Vector2 p = pos.Value;
                    _stars.Add(ShapesFactory.CreateStar(p.X, p.Y, 50f, 15f, Colour.RandomColour()));
                }
            } // To test star shape


            if (_customKeyboard.IsKeyClicked(Keys.Space))
            {
                var firework = FireworkFactory.CreateFirework();
                _fireworkEnvironment.AddFirework(firework);
            }
            if (_customKeyboard.IsKeyClicked(Keys.C))
            {
                var firework = FireworkFactory.CreateCircleFirework();
                _fireworkEnvironment.AddFirework(firework);
            }
            if (_customKeyboard.IsKeyClicked(Keys.R))
            {
                var firework = FireworkFactory.CreateRectangleFireWork();
                _fireworkEnvironment.AddFirework(firework);
            }
            if(_customKeyboard.IsKeyClicked(Keys.Q))
            {
                var firework = FireworkFactory.CreateStarFirework();
                _fireworkEnvironment.AddFirework(firework);
            }
            if(_customKeyboard.IsKeyClicked(Keys.T))
            {
                var firework = FireworkFactory.CreateSpiralExplosionFirework();
                _fireworkEnvironment.AddFirework(firework);
            }

            _fireworkEnvironment.Update();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.SetRenderTarget(_renderTarget);
            _spritesRenderer.Begin(true);
            _spritesRenderer.Draw(
                _fadeTexture,
                new Rectangle(0, 0, _screen.Width, _screen.Height),
                Color.Black * 0.1f
            );
            _spritesRenderer.End();

            _shapesRenderer.Begin();

            foreach (var f in _fireworkEnvironment.ActiveFireworks)
            {
                if (!f.Exploded)
                {
                    _shapesRenderer.DrawShape(f.Launcher.Circle, 2.0f);
                }
                else
                {
                    foreach (var p in f.Particles)
                    {
                        _shapesRenderer.DrawShape(p.Circle, 1.0f);
                    }
                }
            }
            foreach (var star in _stars)
            {
                _shapesRenderer.DrawShape(star, 0.8f);
            }

            _shapesRenderer.End();
            _screen.Set();
            GraphicsDevice.Clear(Color.Black);
            _spritesRenderer.Begin(true);
            _spritesRenderer.Draw(
                _renderTarget,
                new Rectangle(0, 0, _screen.Width, _screen.Height),
                Color.White
            );
            _spritesRenderer.End();

            _screen.UnSet();
            _screen.Present(_spritesRenderer, true);

            base.Draw(gameTime);
        }
    }
}
