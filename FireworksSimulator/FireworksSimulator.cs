using DrawingLib.Graphics;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Fireworks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLibrary;
using System;
using System.Collections.Generic;

namespace FireworksSimulator;

public class FireworksSimulator : Game
{
    private GraphicsDeviceManager _graphics;
    private ShapesRenderer _shapesRenderer;
    private SpritesRenderer _spritesRenderer;
    private int _width;
    private int _height;
    private List<IParticle> _particles;
    private Color _backgroundColor;
    private Random _rand;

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

        _particles = new List<IParticle>();

        _rand = new Random();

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
                IParticle newParticle = ParticleFactory.CreateParticle(position.Value.X, position.Value.Y, new Colour(0, 255, 0), 20);
                newParticle.ApplyGravity();
                newParticle.ApplyVelocity(new Vector(0, (float)_rand.NextDouble() * -20 - 10));

                _particles.Add(newParticle);
            }
        }
        /*
        if (_customMouse.IsRightButtonClicked())
        {
            if (position.HasValue)
            {
                _shapes.Add(ShapesFactory.CreateRectangle(position.Value.X, position.Value.Y, 10, 10, new Colour(0, 0, 255)));
            }
        }
        if (_customMouse.IsMiddleButtonClicked())
        {
            _shapes.Clear();
        }*/

        base.Update(gameTime);
        _customMouse.Update();
        foreach (IParticle p in _particles)
        {
            p.Update();
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        GraphicsDevice.Clear(_backgroundColor);

        // TODO: Add your drawing code here
        foreach (IParticle p in _particles)
        {
            if (p.Done)
            {
                continue;
            }

            _shapesRenderer.Begin();
            _shapesRenderer.DrawShape(p.Circle, 2);
            _shapesRenderer.End();
            base.Draw(gameTime);
        }
        _screen.UnSet();
        _screen.Present(_spritesRenderer);
    }
}
