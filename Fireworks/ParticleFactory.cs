using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public static class ParticleFactory
    {
        public static IParticle CreateParticle(float X, float Y, Colour colour, int lifespan)
        {
            return new Particle(X, Y, colour, lifespan);
        }
    }
}
