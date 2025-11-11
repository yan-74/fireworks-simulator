using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    internal class ShapeExplosionPattern : IExplosionPattern
    {
        private Random _random = new Random();
        private IShape _shape;
        private int _counter = 0;
        public ShapeExplosionPattern(IShape shape)
        {
            _shape = shape;
        }
        public int NumberOfParticles
        {
            get
            {
                return _shape.Vertices.Count();
            }
        }
        public Vector ExplosionVelocity
        {
            get
            {
                if (_counter >= _shape.Vertices.Count)
                {
                    _counter = 0;
                }
                float X = _shape.Vertices[_counter].X;
                float Y = _shape.Vertices[_counter].Y;
                float randomValue = (float)_random.NextDouble() * 2 - 1;
                _counter++;

                float jitterX = (float)(_random.NextDouble() * 0.2f - 0.1f);
                float jitterY = (float)(_random.NextDouble() * 0.2f - 0.1f);

                return new Vector(X + randomValue + jitterX, Y + randomValue + jitterY);
            }
        }

        public Vector LaunchVelocity
        {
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
