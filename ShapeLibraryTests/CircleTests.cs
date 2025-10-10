using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary.Tests
{
    [TestClass()]
    public class CircleTests
    {
        private Colour _color = new Colour(0, 0, 0);
        [TestMethod()]
        public void CircleConstructorTest()
        {
            Circle test = new Circle(200, 200, 50, _color);
            Assert.AreEqual(new Vector(200, 200), test.Center);
            Assert.AreEqual(50, test.Radius);
        }
        [TestMethod()]
        public void NegativeCircleConstructorTest()
        {
            Circle test = new Circle(-200, -200, 50, _color);
            Assert.AreEqual(new Vector(-200, -200), test.Center);
            Assert.AreEqual(50, test.Radius);
        }
        [TestMethod()]
        public void CircleConstructorNegativeRadiusTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Circle(200, 300, -50, _color));
            Assert.ThrowsException<ArgumentException>(() => new Circle(200, 300, 0, _color));
        }
        [TestMethod()]
        public void VerticesSameInstanceTest()
        {
            Circle test = new Circle(200, 200, 50, _color);
            var firstVertice = test.Vertices;
            var secondVertice = test.Vertices;
            Assert.AreSame(firstVertice, secondVertice);
        }

        [TestMethod()]
        public void CalculateVerticesTest()
        {
            Circle test = new Circle(200, 200, 50, _color);
            List<Vector> vertices = test.CalculateVertices();
            float delta = 0.001f;

            Assert.AreEqual(250f, vertices[0].X, delta);    
            Assert.AreEqual(200f, vertices[0].Y, delta);

            Assert.AreEqual(200f, vertices[45].X, delta);  
            Assert.AreEqual(250f, vertices[45].Y, delta);

            Assert.AreEqual(150f, vertices[90].X, delta);   
            Assert.AreEqual(200f, vertices[90].Y, delta);

            Assert.AreEqual(200f, vertices[135].X, delta);  
            Assert.AreEqual(150f, vertices[135].Y, delta);

        }
    }
}