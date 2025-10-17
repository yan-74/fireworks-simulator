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

        public IParticle Launcher { get; }

        public List<IParticle> Particles { get; }

        private int _width;
        private int _height;
        private Colour _colour;
        private int _lifespan;
        private IExplosionPattern _explosionPattern;

        private bool _particlesNotCreated;

        public Firework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
        {
            Random rand = new Random();
            _width = width;
            _height = height;
            _colour = colour;
            //LIFESPAN SHOULD BE RANDOM
            _lifespan = 35;
            _explosionPattern = explosionPattern;

            _particlesNotCreated = true;

            Exploded = false;
            Launcher = ParticleFactory.CreateParticle(rand.Next(0, width+1), height, _colour, _lifespan);
            Particles = new List<IParticle>();
        }

        public Firework(int width, int height, float x, float y, Colour colour, int lifespan, IExplosionPattern explosionPattern)
        {
            _width = width;
            _height = height;
            _colour = colour;
            _lifespan = lifespan;
            _explosionPattern = explosionPattern;

            Exploded = false;
            Launcher = ParticleFactory.CreateParticle(x, y, colour, lifespan);
            Particles = new List<IParticle>();
        }

        public void Launch()
        {
            Launcher.ApplyGravity();
            Launcher.ApplyVelocity(_explosionPattern.LaunchVelocity);
        }

        public void Update()
        {
            if (Launcher.Done)
            {
                //explode for the first time, creating and launching particles
                if (_particlesNotCreated) {
                    Exploded = true;
                    for (int i = 0; i < _explosionPattern.NumberOfParticles; i++)
                    {
                        IParticle explosionParticle = ParticleFactory.CreateParticle(Launcher.Position.X, Launcher.Position.Y, _colour, _lifespan);
                        Particles.Add(explosionParticle);
                        explosionParticle.ApplyGravity();
                        explosionParticle.ApplyVelocity(Launcher.Velocity + _explosionPattern.ExplosionVelocity);
                    }
                    _particlesNotCreated = false;
                }
                //update exploded particles
                else
                {
                    foreach (IParticle particle in Particles)
                    {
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
