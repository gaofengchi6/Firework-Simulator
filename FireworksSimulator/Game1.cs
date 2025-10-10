using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using DrawingLibrary.Input;
using DrawingLibrary.Graphics;
using DrawingLibrary;
using ShapeLibrary;
using System.Diagnostics;
using System.Collections.Generic;
using Fireworks;
namespace FireworksSimulator;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private List<IShape> _shapes;
    private List<IParticle> _particles;

    private ICustomMouse _customMouse;
    private IScreen _screen;
    private ISpritesRenderer _spritesRenderer;
    private IShapesRenderer _shapesRenderer;


    public Game1()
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
        _shapes = new List<IShape>();
        _particles = new List<IParticle>();
        _customMouse = CustomMouse.Instance;
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _spritesRenderer = new SpritesRenderer(GraphicsDevice);
        _shapesRenderer = new ShapesRenderer(GraphicsDevice);

        _screen = new Screen(GraphicsDevice, 1280, 720);
    }

    protected override void Update(GameTime gameTime)
    {
        _customMouse.Update();
        if (_customMouse.IsLeftButtonClicked())
        {
            Vector2? pos = _customMouse.GetScreenPosition(_screen);
            if (pos.HasValue)
            {
                Vector2 p = pos.Value;
                Colour colour = new Colour(110, 110, 100);
                _particles.Add(ParticleFactory.Create(p.X, p.Y, colour));
            }
        }
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            _particles[i].Update();
            if (_particles[i].Done)
                _particles.RemoveAt(i);
        }


        if (_customMouse.IsRightButtonClicked())
        {
            Vector2? pos = _customMouse.GetScreenPosition(_screen);
            if (pos.HasValue) 
            {
                Vector2 p = pos.Value;
                Colour colour = new Colour(110, 110, 100);
                var rectangle = ShapesFactory.CreateRectangle(p.X, p.Y, 50f, 80f, colour);
                _shapes.Add(rectangle);
            }
        }


        if (_customMouse.IsMiddleButtonClicked()) 
        {
            _shapes.Clear();
        }
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        _shapesRenderer.Begin();
        foreach (var shape in _shapes) 
        {
   
            _shapesRenderer.DrawShape(shape, 3.0f);
        }
        foreach (var particle in _particles)
            _shapesRenderer.DrawShape(particle.Circle, 3.0f);


        _shapesRenderer.End();
        _screen.UnSet();
        _screen.Present(_spritesRenderer, textureFiltering: true);

        base.Draw(gameTime);
    }
}
