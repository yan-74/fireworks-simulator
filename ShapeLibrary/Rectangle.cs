using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    internal class Rectangle : IRectangle
    {
        public float X { get; }

        public float Y { get; }

        public float Width { get; }

        public float Height { get; }

        private List<Vector> _vertices = null;
        public List<Vector> Vertices
        {
            get
            {
                if(_vertices == null)
                {
                    _vertices = CalculateVertices();
                }
                return _vertices;
            }
        }

        public Colour Colour { get; }

        public Rectangle(float x, float y, float width, float height, Colour colour)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Colour = colour;
        }

        public List<Vector> CalculateVertices()
        {
            List<Vector> vertices = new List<Vector>();
            Vector vertice1 = new Vector(X, Y);
            Vector vertice2 = new Vector(X + Width, Y);
            Vector vertice3 = new Vector(X + Width, Y + Height);
            Vector vertice4 = new Vector(X, Y + Height);
            vertices.Add(vertice1);
            vertices.Add(vertice2);
            vertices.Add(vertice3);
            vertices.Add(vertice4);
            return vertices;
        }
    }
}
