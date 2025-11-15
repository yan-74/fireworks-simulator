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
    private Color _backgroundColor;
    private Random _rand;
    private FireworkEnvironment _fireworkEnvironment;
    private RenderTarget2D _renderTarget;
    private Screen _screen;
    private CustomKeyboard _customKeyboard;
    private Texture2D _fadeTexture;

    public FireworksSimulator()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        this.Window.AllowUserResizing = true;

        _fireworkEnvironment = new FireworkEnvironment();

        _rand = new Random();

        _renderTarget = new RenderTarget2D(GraphicsDevice, 640, 480, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
        _screen = new Screen(_renderTarget);

        _spritesRenderer = new SpritesRenderer(GraphicsDevice);

        _customKeyboard = CustomKeyboard.Instance;

        _backgroundColor = Color.White;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _shapesRenderer = new ShapesRenderer(GraphicsDevice);

        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);

        _fadeTexture.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        Colour fireworkColor = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (_customKeyboard.IsKeyClicked(Keys.R))
        {
            IShape r = ShapesFactory.CreateRectangle(0, 0, 5, 5, fireworkColor);
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, fireworkColor, r);
            _fireworkEnvironment.AddFirework(f);
        }
        
        if (_customKeyboard.IsKeyClicked(Keys.C))
        {
            IShape c = ShapesFactory.CreateCircle(0, 0, 2, fireworkColor);
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, fireworkColor, c);
            _fireworkEnvironment.AddFirework(f);
        }

        if (_customKeyboard.IsKeyClicked(Keys.H))
        {
            IShape p = ShapesFactory.CreateParallelogram(0, 0, 45, 5, 5, fireworkColor);
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, fireworkColor, p);
            _fireworkEnvironment.AddFirework(f);
        }

        //needs custom explosion pattern to have the same launch velocity
        if (_customKeyboard.IsKeyClicked(Keys.L))
        {
            int screenSplit = _screen.Width / 5;
            IFirework f1 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, 0, _screen.Height, fireworkColor, new Vector(0, -9), 30);
            IFirework f2 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width, _screen.Height, fireworkColor, new Vector(0, -9), 30);
            IFirework f3 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit, _screen.Height, fireworkColor, new Vector(0, -11), 45);
            IFirework f4 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width-screenSplit, _screen.Height, fireworkColor, new Vector(0, -11), 45);
            IFirework f5 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit*2, _screen.Height, fireworkColor, new Vector(0, -13), 60);
            IFirework f6 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width - screenSplit*2, _screen.Height, fireworkColor, new Vector(0, -13), 60);
            
            IFirework f7 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, 0, _screen.Height, fireworkColor, new Vector(2, -7), 15);
            IFirework f8 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit, _screen.Height, fireworkColor, new Vector(4, -9), 30);
            IFirework f9 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit * 2, _screen.Height, fireworkColor, new Vector(6, -9), 45);

            IFirework f10 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width, _screen.Height, fireworkColor, new Vector(-2, -7), 15);
            IFirework f11 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width - screenSplit, _screen.Height, fireworkColor, new Vector(-4, -9), 30);
            IFirework f12 = FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width - screenSplit * 2, _screen.Height, fireworkColor, new Vector(-6, -9), 45);


            _fireworkEnvironment.AddFirework(f1);
            _fireworkEnvironment.AddFirework(f2);
            _fireworkEnvironment.AddFirework(f3);
            _fireworkEnvironment.AddFirework(f4);
            _fireworkEnvironment.AddFirework(f5);
            _fireworkEnvironment.AddFirework(f6);

            _fireworkEnvironment.AddFirework(f7);
            _fireworkEnvironment.AddFirework(f8);
            _fireworkEnvironment.AddFirework(f9);

            _fireworkEnvironment.AddFirework(f10);
            _fireworkEnvironment.AddFirework(f11);
            _fireworkEnvironment.AddFirework(f12);
        }

        base.Update(gameTime);
        _customKeyboard.Update();
        _fireworkEnvironment.Update();
        _fireworkEnvironment.Clear();
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        //GraphicsDevice.Clear(_backgroundColor);

        // TODO: Add your drawing code here
        foreach (IFirework f in _fireworkEnvironment.Fireworks)
        {
            //draw explosion particles if exploded
            if (f.Exploded)
            {
                foreach(IParticle p in f.Particles)
                {
                    _shapesRenderer.Begin();
                    _shapesRenderer.DrawShape(p.Circle, 2 );
                    _shapesRenderer.End();
                }
            }
            //draw launcher particle if not exploded
            else
            {
                _shapesRenderer.Begin();
                _shapesRenderer.DrawShape(f.Launcher.Circle, 1);
                _shapesRenderer.End();
            }     
        }
        _spritesRenderer.Begin(true);
        _spritesRenderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);
        _spritesRenderer.End();
        _screen.UnSet();
        _screen.Present(_spritesRenderer);
        base.Draw(gameTime);
    }
}
