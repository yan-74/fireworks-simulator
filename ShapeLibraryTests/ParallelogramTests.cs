using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary.Tests
{
    [TestClass()]
    public class ParallelogramTests
    {
        private Colour _colour = new Colour(0, 0, 0);
        [TestMethod()]
        public void ParallelogramConstructorTest()
        {
            Parallelogram test = new Parallelogram(50, 50, 45, 100, 100, _colour);
            float delta = 0.001f;
            Assert.AreEqual(50, test.X);
            Assert.AreEqual(50, test.Y);
            Assert.AreEqual(0.785, test.Angle, delta);
            Assert.AreEqual(100, test.SideWidth);
            Assert.AreEqual(100, test.SideHeight);
        }

        [TestMethod()]
        public void ParallelogramConstructorExceptionTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Parallelogram(50, 50, -45, 100, 100, _colour));
            Assert.ThrowsException<ArgumentException>(() => new Parallelogram(50, 50, 45, -100, 100, _colour));
            Assert.ThrowsException<ArgumentException>(() => new Parallelogram(50, 50, 45, 100, -100, _colour));
        }

        [TestMethod()]
        public void CalculateVerticesTest()
        {
            Parallelogram test = new Parallelogram(50, 50, 35f, 100f, 100f, _colour);
            float delta = 0.01f;
            Assert.AreEqual(50f, test.Vertices[0].X, delta);
            Assert.AreEqual(50f, test.Vertices[0].Y, delta);

            Assert.AreEqual(150f, test.Vertices[1].X, delta);
            Assert.AreEqual(50f, test.Vertices[1].Y, delta);

            Assert.AreEqual(181.91f, test.Vertices[2].X, delta);
            Assert.AreEqual(57.35f, test.Vertices[2].Y, delta);

            Assert.AreEqual(81.91f, test.Vertices[3].X, delta);
            Assert.AreEqual(57.35f, test.Vertices[3].Y, delta);
        }
    }
}