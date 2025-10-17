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
        public int NumberOfParticles { 
            get {
                Random rand = new Random();
                return rand.Next(60, 101);
            } 
        }

        public Vector ExplosionVelocity {
            get
            {
                Random rand = new Random();
                return new Vector(rand.Next(1, 11), rand.Next(1, 11));
            }
        }

        public Vector LaunchVelocity { get { return new Vector(0, 10); } }
    }
}
