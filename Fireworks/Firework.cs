using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    internal class Firework : IFirework
    {
        public bool Exploded { get; private set; }

        public bool Finished { get => Exploded && Particles.Count == 0; } 

        public IParticle Launcher { get; }

        public List<IParticle> Particles { get; }

        private int _width;
        private int _height;
        private Colour _colour;
        private IExplosionPattern _explosionPattern;

        private bool _particlesNotCreated;
        private bool _hasLaunched = false;

        private Random _rand = new Random();

        public Firework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentException("Width and Height must be greater than 0");
            }
            _width = width;
            _height = height;
            _colour = colour;
            _explosionPattern = explosionPattern;

            _particlesNotCreated = true;

            Exploded = false;
            Launcher = ParticleFactory.CreateParticle(_rand.Next(0, width+1), height, _colour, explosionPattern.ExplosionLifespan);
            Particles = new List<IParticle>();
        }

        public Firework(int width, int height, float x, float y, Colour colour, IExplosionPattern explosionPattern)
        {
            if(width <= 0 || height <= 0)
            {
                throw new ArgumentException("Width and Height must be greater than 0");
            }
            if (x < 0 || x > width)
            {
                throw new ArgumentException("X must be within bounds of screen width");
            }
            if (y < 0 || y > height)
            {
                throw new ArgumentException("Y must be within bounds of screen height");
            }
            _width = width;
            _height = height;
            _colour = colour;
            _explosionPattern = explosionPattern;

            _particlesNotCreated = true;

            Exploded = false;
            Launcher = ParticleFactory.CreateParticle(x, y, colour, explosionPattern.ExplosionLifespan);
            Particles = new List<IParticle>();
        }

        public void Launch()
        {
            if (!_hasLaunched)
            {
                _hasLaunched = true;
                Launcher.ApplyGravity();
                Launcher.ApplyVelocity(_explosionPattern.LaunchVelocity);
            }
        }

        public void Update()
        {
            //only update firework if it has launched (for fireworks that are created but delayed before they launch)
            if (_hasLaunched)
            {
                if (Launcher.Done)
                {
                    //explode for the first time, creating and launching particles
                    if (_particlesNotCreated)
                    {
                        Exploded = true;
                        for (int i = 0; i < _explosionPattern.NumberOfParticles; i++)
                        {
                            IParticle explosionParticle = ParticleFactory.CreateParticle(Launcher.Position.X, Launcher.Position.Y, _colour, _explosionPattern.ExplosionLifespan);
                            Particles.Add(explosionParticle);
                            explosionParticle.ApplyGravity();
                            explosionParticle.ApplyVelocity(Launcher.Velocity + _explosionPattern.ExplosionVelocity);
                        }
                        _particlesNotCreated = false;
                    }
                    //update exploded particles
                    else
                    {
                        for (int i = 0; i < Particles.Count; i++)
                        {
                            IParticle particle = Particles[i];
                            if (particle.Done)
                            {
                                Particles.Remove(particle);
                            }
                            particle.Update();
                        }
                    }
                }
                else
                {
                    Launcher.Update();
                }
            }
        }
    }
}
