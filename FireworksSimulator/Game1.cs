using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using DrawingLibrary.Input;
using DrawingLibrary.Graphics;
using DrawingLibrary;
using ShapeLibrary;
using System.Collections.Generic;
namespace FireworksSimulator;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private List<IShape> _circles;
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
        // TODO: Add your initialization logic here
        _circles = new List<IShape>();
        _customMouse = CustomMouse.Instance;
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _spritesRenderer = new SpritesRenderer(GraphicsDevice);
        _shapesRenderer = new ShapesRenderer(GraphicsDevice);

        _screen = new Screen(GraphicsDevice, 1280, 720);

        // TODO: use this.Content to load your game content here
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
                Colour colour = new Colour(100, 150, 200);
                _circles.Add(ShapesFactory.CreateCircle(p.X, p.Y, 100f, colour, 6));
            }
        }
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        _shapesRenderer.Begin();
        foreach (var circle in _circles) 
        {
            _shapesRenderer.DrawShape(circle, 0.8f);
        }
        _shapesRenderer.End();
        _screen.UnSet();
        _screen.Present(_spritesRenderer, textureFiltering: true);
       


        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
