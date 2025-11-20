using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public static class FireworkFactory
    {
        public static IFirework CreateFirework(int width, int height, Colour colour)
        {
            ExplosionPattern pattern = new ExplosionPattern();
            return new Firework(width, height, colour, pattern);
        }

        public static IFirework CreateShapeFirework(int width, int height, Colour colour, IShape shape)
        {
            ShapeExplosionPattern pattern = new ShapeExplosionPattern(shape);
            return new Firework(width, height, colour, pattern);
        }

        public static IFirework CreateCustomFirework(int width, int height, float x, float y, Colour colour, Vector launch, int lifespan)
        {
            CustomExplosionPattern pattern = new CustomExplosionPattern(launch, lifespan);
            return new Firework(width, height, x, y, colour, pattern);
        }
    }
}
