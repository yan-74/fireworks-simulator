using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    internal class ExplosionPattern : IExplosionPattern
    {
        private Random _random = new Random();

        public int NumberOfParticles { 
            get {
                return _random.Next(60, 101);
            } 
        }

        public Vector ExplosionVelocity {
            get
            {
                return new Vector((float)_random.NextDouble() * 4 - 2, (float)_random.NextDouble() * 4 - 2);
            }
        }

        public Vector LaunchVelocity { 
            get 
            { 
                return new Vector(0, (float)_random.NextDouble() * 5 - 13); 
            } 
        }
        public int ExplosionLifespan
        {
            get
            {
                return _random.Next(10, 55);
            }
        }
    }
}
