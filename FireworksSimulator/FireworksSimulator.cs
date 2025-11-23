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
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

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
    private CustomMouse _customMouse;

    private Texture2D _fadeTexture;

    private bool _shootingMode;
    private Vector _modeLaunchVelocity;

    private SpriteBatch _spriteBatch;
    private SpriteFont _spriteFont;

    private List<IShape> _trajectoryPoints;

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

        _customMouse = CustomMouse.Instance;

        _backgroundColor = Color.White;

        _shootingMode = false;
        _modeLaunchVelocity = new Vector(0, -10);

        _trajectoryPoints = new List<IShape>();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _shapesRenderer = new ShapesRenderer(GraphicsDevice);

        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);

        _fadeTexture.SetData(new[] { Color.White });

        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _spriteFont = Content.Load<SpriteFont>("font1");
    }

    protected override void Update(GameTime gameTime)
    {
        Colour fireworkColor = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        /* -------------- SHOOTING MODE -------------- */

        if (_customKeyboard.IsKeyClicked(Keys.Enter))
        {
            //toggle mode
            _shootingMode = !_shootingMode;
        }

        if (_shootingMode)
        {
            //get list of circles that represent the trajectory of firework with given launch velocity
            _trajectoryPoints = CalculateTrajectory(new Vector(_screen.Width / 2, _screen.Height), _modeLaunchVelocity);

            if (_customKeyboard.IsKeyDown(Keys.Left))
            {
                if(_modeLaunchVelocity.X >= -5.0f)
                {
                    _modeLaunchVelocity = new Vector((float)Math.Round(_modeLaunchVelocity.X - 0.2f, 1), _modeLaunchVelocity.Y);
                }
            }
            if (_customKeyboard.IsKeyDown(Keys.Right))
            {
                if(_modeLaunchVelocity.X <= 5.0f)
                {
                    _modeLaunchVelocity = new Vector((float)Math.Round(_modeLaunchVelocity.X + 0.2f, 1), _modeLaunchVelocity.Y);
                }
            }

            float scrollChange = (float)Math.Round(_customMouse.GetDeltaScroll() * 0.001f, 1);
            float newVelocity = (float)Math.Round(_modeLaunchVelocity.Y, 1) + scrollChange;
            
            //max velocity is 13
            if (newVelocity >= -13 && newVelocity <= -7)
            {
                _modeLaunchVelocity = new Vector(_modeLaunchVelocity.X, newVelocity);
            }

            if (_customKeyboard.IsKeyClicked(Keys.Space))
            {
                Debug.WriteLine(scrollChange);
                Debug.WriteLine(_modeLaunchVelocity);
                //launch firework from middle of screen
                IFirework f = FireworkFactory.CreateCustomFirework(
                    _screen.Width, _screen.Height, 
                    _screen.Width/2, _screen.Height, 
                    fireworkColor, _modeLaunchVelocity, 50);
                _fireworkEnvironment.AddFirework(f, true);
            }
        }
        /* -------------- REGULAR MODE -------------- */
        else
        {
            if (_customKeyboard.IsKeyClicked(Keys.Space))
            {
                IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, fireworkColor);
                _fireworkEnvironment.AddFirework(f, true);
            }

            if (_customKeyboard.IsKeyClicked(Keys.R))
            {
                IShape r = ShapesFactory.CreateRectangle(0, 0, 5, 5, fireworkColor);
                IFirework f = FireworkFactory.CreateShapeFirework(_screen.Width, _screen.Height, fireworkColor, r);
                _fireworkEnvironment.AddFirework(f, true);
            }

            if (_customKeyboard.IsKeyClicked(Keys.C))
            {
                IShape c = ShapesFactory.CreateCircle(0, 0, 2, fireworkColor);
                IFirework f = FireworkFactory.CreateShapeFirework(_screen.Width, _screen.Height, fireworkColor, c);
                _fireworkEnvironment.AddFirework(f, true);
            }

            if (_customKeyboard.IsKeyClicked(Keys.H))
            {
                IShape p = ShapesFactory.CreateParallelogram(0, 0, 45, 5, 5, fireworkColor);
                IFirework f = FireworkFactory.CreateShapeFirework(_screen.Width, _screen.Height, fireworkColor, p);
                _fireworkEnvironment.AddFirework(f, true);
            }

            //needs custom explosion pattern to have the same launch velocity
            if (_customKeyboard.IsKeyClicked(Keys.L))
            {
                int screenSplit = _screen.Width / 5;
                //reset game time in environment
                _fireworkEnvironment.Reset();

                //Group 1: regular fireworks that go up
                IFirework[] group1 = {
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, 0, _screen.Height, fireworkColor, new Vector(0, -9), 30),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width, _screen.Height, fireworkColor, new Vector(0, -9), 30),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit, _screen.Height, fireworkColor, new Vector(0, -11), 45),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width - screenSplit, _screen.Height, fireworkColor, new Vector(0, -11), 45),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit * 2, _screen.Height, fireworkColor, new Vector(0, -13), 60),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width - screenSplit * 2, _screen.Height, fireworkColor, new Vector(0, -13), 60),
            };

                //Group 2: fireworks that launch to the left
                IFirework[] group2 =
                {
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, 0, _screen.Height, fireworkColor, new Vector(2, -9), 30),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit, _screen.Height, fireworkColor, new Vector(4, -9), 30),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, screenSplit * 2, _screen.Height, fireworkColor, new Vector(6, -9), 45)
            };

                //Group 3: fireworks that launch to the right
                IFirework[] group3 = {
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width, _screen.Height, fireworkColor, new Vector(-2, -9), 30),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width - screenSplit, _screen.Height, fireworkColor, new Vector(-4, -9), 30),
                FireworkFactory.CreateCustomFirework(_screen.Width, _screen.Height, _screen.Width - screenSplit * 2, _screen.Height, fireworkColor, new Vector(-6, -9), 45)
            };

                //launch group 1 immediately, the others update after a delay in fireworksEnvironment
                foreach (var firework in group1)
                {
                    _fireworkEnvironment.AddFirework(firework, true, 1);
                }
                foreach (var firework in group2)
                {
                    _fireworkEnvironment.AddFirework(firework, false, 2);
                }
                foreach (var firework in group3)
                {
                    _fireworkEnvironment.AddFirework(firework, false, 3);
                }
            }
        }

        base.Update(gameTime);
        _customKeyboard.Update();
        _customMouse.Update();

        //https://docs.monogame.net/api/Microsoft.Xna.Framework.GameTime.html#Microsoft_Xna_Framework_GameTime_ElapsedGameTime
        //game time logic taken from: https://community.monogame.net/t/gametime/17280 
        
        _fireworkEnvironment.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
        _fireworkEnvironment.Clear();
    }

    private List<IShape> CalculateTrajectory(Vector initialPosition, Vector launchVelocity, int frames=60)
    {
        Colour white = new Colour(255, 255, 255);

        //reuse particle to get trajectory of a launcher with same start pos and launch velocity
        IParticle temp = ParticleFactory.CreateParticle(initialPosition.X, initialPosition.Y, white, 9999);
        temp.ApplyGravity();
        temp.ApplyVelocity(launchVelocity);

        //list of circles that will get drawn later for the trajectory
        List<IShape> points = new List<IShape>();

        for(int i=0; i<frames; i++)
        {
            temp.Update();
            points.Add(ShapesFactory.CreateCircle(temp.Position.X, temp.Position.Y, 1.0f, white));
        }

        return points;
    } 

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();

        _shapesRenderer.Begin();

        //draw list of circles to represent trajectory
        if (_shootingMode)
        {
            foreach (IShape point in _trajectoryPoints)
            {
                _shapesRenderer.DrawShape(point, 0.5f);
            }
        }
        // TODO: Add your drawing code here
        foreach (IFirework f in _fireworkEnvironment.Fireworks)
        {
            //draw explosion particles if exploded
            if (f.Exploded)
            {
                foreach(IParticle p in f.Particles)
                {
                    _shapesRenderer.DrawShape(p.Circle, 2 );
                }
            }
            //draw launcher particle if not exploded
            else
            {
                _shapesRenderer.DrawShape(f.Launcher.Circle, 1);
            }     
        }

        _shapesRenderer.End();

        _spritesRenderer.Begin(true);
        _spritesRenderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);
        _spritesRenderer.End();

        if (_shootingMode)
        {
            _spriteBatch.Begin();
            _spriteBatch.DrawString(_spriteFont, _modeLaunchVelocity.ToString(), new Vector2(325, 450), Color.White);
            _spriteBatch.DrawString(_spriteFont, "--[SHOOTING MODE ENABLED]--", new Vector2(0, 0), Color.Red);
            _spriteBatch.End();
        }

        _screen.UnSet();
        _screen.Present(_spritesRenderer);
        base.Draw(gameTime);
    }
}
