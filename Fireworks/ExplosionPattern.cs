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
        public int NumberOfParticles { get; }

        public Vector ExplosionVelocity { get; }

        public Vector LaunchVelocity { get; }

        public ExplosionPattern()
        {
            Random rnd = new Random();
            NumberOfParticles = rnd.Next(60, 101);
            ExplosionVelocity = new Vector(rnd.Next(1, 11), rnd.Next(1, 11));
            LaunchVelocity = new Vector(0, 10);
        }
    }
}
