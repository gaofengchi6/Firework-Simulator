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

        private GravityWell _gravityWell;
        private SequenceRecorder _sequenceRecorder;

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
            _gravityWell = new GravityWell();
            _sequenceRecorder = new SequenceRecorder(_fireworkEnvironment, _gravityWell);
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
            _sequenceRecorder.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
            HandleGravityWell();
            HandleSequenceRecording();

            if (_customKeyboard.IsKeyClicked(Keys.Space))
            {
                var firework = FireworkFactory.CreateFirework(_gravityWell);
                _fireworkEnvironment.AddFirework(firework);
            }
            if (_customKeyboard.IsKeyClicked(Keys.C))
            {
                var firework = FireworkFactory.CreateCircleFirework(_gravityWell);
                _fireworkEnvironment.AddFirework(firework);
            }
            if (_customKeyboard.IsKeyClicked(Keys.R))
            {
                var firework = FireworkFactory.CreateRectangleFirework(_gravityWell);
                _fireworkEnvironment.AddFirework(firework);
            }
            if(_customKeyboard.IsKeyClicked(Keys.Q))
            {
                var firework = FireworkFactory.CreateStarFirework(_gravityWell);
                _fireworkEnvironment.AddFirework(firework);
            }
            if(_customKeyboard.IsKeyClicked(Keys.T))
            {
                var firework = FireworkFactory.CreateSpiralExplosionFirework(_gravityWell);
                _fireworkEnvironment.AddFirework(firework);
            }

            _fireworkEnvironment.Update();

            base.Update(gameTime);
        }
        private void HandleGravityWell()
        {
            Microsoft.Xna.Framework.Vector2? mousePos = _customMouse.GetScreenPosition(_screen);

            if (_customMouse.IsLeftButtonDown())
            {
                _gravityWell.IsActive = true;

                if (mousePos.HasValue)
                {
                    var pos = new ShapeLibrary.Vector(mousePos.Value.X, mousePos.Value.Y);
                    _gravityWell.UpdatePosition(pos);
                }
            }
            else
            {
                _gravityWell.IsActive = false;
            }
        }
        private void HandleSequenceRecording()
        {
            if (_customKeyboard.IsKeyClicked(Keys.P))
            {
                if (_sequenceRecorder.IsRecording)
                    _sequenceRecorder.StopRecording();
                else if (!_sequenceRecorder.IsPlaying)
                    _sequenceRecorder.StartRecording();
            }
            if (_customKeyboard.IsKeyClicked(Keys.Enter))
            {
                if (_sequenceRecorder.IsPlaying)
                    _sequenceRecorder.StopPlayback();
                else if (!_sequenceRecorder.IsRecording)
                    _sequenceRecorder.StartPlayback();
            }
            if (_sequenceRecorder.IsRecording)
            {
                if (_customKeyboard.IsKeyClicked(Keys.C)) _sequenceRecorder.AddEvent("circle");
                if (_customKeyboard.IsKeyClicked(Keys.S)) _sequenceRecorder.AddEvent("star");
                if (_customKeyboard.IsKeyClicked(Keys.R)) _sequenceRecorder.AddEvent("rectangle");
                if (_customKeyboard.IsKeyClicked(Keys.T)) _sequenceRecorder.AddEvent("spiral");
            }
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
            if (_gravityWell.IsActive)
            {
                _shapesRenderer.DrawShape(_gravityWell.Circle, 2.0f);
                var effectCircle = ShapesFactory.CreateCircle(
                    _gravityWell.Position.X,
                    _gravityWell.Position.Y,
                    _gravityWell.Radius,
                    Colour.RandomColour(),
                    32
                );
                _shapesRenderer.DrawShape(effectCircle, 1.0f);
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
