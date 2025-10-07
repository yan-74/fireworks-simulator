using DrawingLib.Graphics;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLibrary;
using System.Collections.Generic;

namespace FireworksSimulator;

public class FireworksSimulator : Game
{
    private GraphicsDeviceManager _graphics;
    private ShapesRenderer _shapesRenderer;
    private SpritesRenderer _spritesRenderer;
    private int _width;
    private int _height;
    private List<IShape> _shapes;
    private Color _backgroundColor;
    private ICircle _circle;
    private IRectangle _rectangle;

    private RenderTarget2D _renderTarget;
    private Screen _screen;
    private CustomMouse _customMouse;

    private MouseState _previous;
    private MouseState _current;

    public FireworksSimulator()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _width = 25;
        _height = 25;
        _previous = Mouse.GetState();
        _current = Mouse.GetState();
    }

    protected override void Initialize()
    {
        this.Window.AllowUserResizing = true;

        _shapes = new List<IShape>();

        _renderTarget = new RenderTarget2D(GraphicsDevice, 640, 480);
        _screen = new Screen(_renderTarget);

        _spritesRenderer = new SpritesRenderer(GraphicsDevice);

        _customMouse = CustomMouse.Instance;

        _backgroundColor = Color.White;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _shapesRenderer = new ShapesRenderer(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // MOUSE UPDATE
        var position = _customMouse.GetScreenPosition(_screen);
        if (_customMouse.IsLeftButtonClicked())
        {
            // Only add ball if position is valid
            if (position.HasValue)
            {
                _shapes.Add(ShapesFactory.CreateCircle(position.Value.X, position.Value.Y, 50, new Colour(0, 255, 0)));
            }
        }
        if (_customMouse.IsRightButtonClicked())
        {
            if (position.HasValue)
            {
                _shapes.Add(ShapesFactory.CreateRectangle(position.Value.X, position.Value.Y, 100, 100, new Colour(0, 0, 255)));
            }
        }
        if (_customMouse.IsMiddleButtonClicked())
        {
            _shapes.Clear();
        }

        base.Update(gameTime);
        _customMouse.Update();
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        GraphicsDevice.Clear(_backgroundColor);

        // TODO: Add your drawing code here
        foreach (IShape shape in _shapes)
        {
            _shapesRenderer.Begin();
            _shapesRenderer.DrawShape(shape, 2);
            _shapesRenderer.End();
            base.Draw(gameTime);
        }
        _screen.UnSet();
        _screen.Present(_spritesRenderer);
    }
}
