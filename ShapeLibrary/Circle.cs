using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    internal class Circle : ICircle
    {
        public float Radius { get; }

        public Vector Center {
            get => _center;
            set
            {
                _center = value;
                //reset vertices when center is changed
                _vertices = null;
            }
        }

        private Vector _center;

        public Colour Colour { get; }

        private List<Vector> _vertices = null;
        public List<Vector> Vertices
        {
            get
            {
                if (_vertices == null)
                {
                    _vertices = CalculateVertices();
                }
                return _vertices;
            }
        }

        public Circle(float X, float Y, float radius, Colour colour)
        {
            if (radius <= 0)
            {
                throw new ArgumentException("radius must be larger than 0");
            }
            if(colour == null)
            {
                throw new ArgumentNullException("colour must not be null");
            }
            Radius = radius;
            _center = new Vector(X, Y);
            Colour = colour;
        }

        public List<Vector> CalculateVertices()
        {
            List<Vector> vertices = new List<Vector>();
            int numPoints = 180;
            float angleBetween = (2 * (float)Math.PI) / numPoints;

            for (int i=0; i<numPoints; i++)
            {
                float angle = angleBetween * i;
                float X = _center.X + Radius * (float)Math.Cos(angle);
                float Y = _center.Y + Radius * (float)Math.Sin(angle);
                vertices.Add(new Vector(X, Y));
            }
            return vertices;
        }

    }
}
