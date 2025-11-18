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
            if (shape==null)
            {
                throw new ArgumentNullException("Shape must not be null");
            }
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
                //save vertice as a new object because counter will be updated
                Vector vertice = new Vector(_shape.Vertices[_counter]);

                float magnitude = Vector.Magnitude(vertice);
                float randMagnitude = magnitude * 0.2f;

                //technically its (randMagnitude - 0) + 0, min 0 max randMagnitude
                Vector randomValue = new Vector((float)_random.NextDouble() * randMagnitude,
                                                (float)_random.NextDouble() * randMagnitude);
                _counter++;

                return new Vector(vertice + randomValue);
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
