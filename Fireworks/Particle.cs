using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeLibrary;

namespace Fireworks
{
    public class Particle : IParticle
    {
        public Vector Acceleration { get; private set; }

        public Vector Velocity { get; private set; }

        public Vector Position { get; private set; }

        public ICircle Circle { get; private set;  }

        public Colour Colour { get; }

        private int _lifespan;

        public bool Done { 
            get 
            {
                return _lifespan <= 0;
            } 
        }

        public Particle(float X, float Y, Colour colour, int lifespan)
        {
            if (lifespan <= 0)
            {
                throw new ArgumentException("lifespan must be larger than 0");
            }
            if (colour == null)
            {
                throw new ArgumentNullException("colour must not be null");
            }
            Position = new Vector(X, Y);
            Colour = colour;
            _lifespan = lifespan;

            Velocity = new Vector(0, 0);
            Acceleration = new Vector(0, 0);

            Circle = ShapesFactory.CreateCircle(X, Y, 2.0f, colour);
        }

        public void ApplyGravity()
        {
            Vector gravity = new Vector(0, 0.75f);
            Acceleration = gravity;
        }

        public void ApplyVelocity(Vector velocity)
        {
            Velocity += velocity;
        }

        public void Update()
        {
            Position += Velocity;
            Velocity += Acceleration;
            Acceleration = Acceleration;

            Circle = ShapesFactory.CreateCircle(Position.X, Position.Y, Circle.Radius, Circle.Colour);

            _lifespan--;
        }
    }
}
