using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    internal class CustomExplosionPattern : IExplosionPattern
    {
        private Random _random = new Random();
        private Vector _launch;
        private int _lifespan;

        public CustomExplosionPattern(Vector launch, int lifespan)
        {
            if (launch.X <= 0 && launch.Y <= 0)
            {
                throw new ArgumentException("launch vector must be larger than 0");
            }
            if (lifespan <= 0)
            {
                throw new ArgumentException("lifespan must be larger than 0");
            }
            _launch = launch;
            _lifespan = lifespan;
        }
        public int NumberOfParticles
        {
            get
            {
                return _random.Next(60, 101);
            }
        }
        public Vector ExplosionVelocity
        {
            get
            {
                return new Vector((float)_random.NextDouble() * 4 - 2, (float)_random.NextDouble() * 4 - 2);
            }
        }
        public Vector LaunchVelocity
        {
            get
            {
                return _launch;
            }
        }
        public int ExplosionLifespan
        {
            get
            {
                return _lifespan;
            }
        }
    }
}
