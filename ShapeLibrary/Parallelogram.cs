using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    internal class Parallelogram : IParallelogram
    {
        public float X { get; }

        public float Y { get; }

        public float Angle { get; }

        public float SideWidth { get; }

        public float SideHeight { get; }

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

        public Colour Colour { get; }

        public Parallelogram(float x, float y, float angle, float sideWidth, float sideHeight, Colour colour)
        {
            if (angle < 0 || sideWidth < 0 || sideHeight < 0)
            {
                throw new ArgumentException("Angle, sideWidth or sideHeight cannot be less than 0");
            }
            X = x;
            Y = y;
            Angle = angle * (float)(Math.PI/180);
            SideWidth = sideWidth;
            SideHeight = sideHeight;
            Colour = colour;
        }

        public List<Vector> CalculateVertices()
        {
            List<Vector> vertices = new List<Vector>();
            Vector vertice1 = new Vector(X, Y);
            Vector vertice2 = new Vector(X + SideWidth, Y);

            float overallWidth = SideWidth + SideHeight * (float)Math.Cos(Angle);
            float overallHeight = SideHeight * (float)Math.Sin(Angle);

            Vector vertice3 = new Vector(overallWidth, overallHeight);
            Vector vertice4 = new Vector(overallWidth - SideWidth, overallHeight);
            vertices.Add(vertice1);
            vertices.Add(vertice2);
            vertices.Add(vertice3);
            vertices.Add(vertice4);
            return vertices;
        }
    }
}
