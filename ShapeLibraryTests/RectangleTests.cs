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
    public class RectangleTests
    {
        [TestMethod()]
        public void RectangleConstructorTest()
        {
            Rectangle test = new Rectangle(50, 50, 100, 100, new Colour(0, 0, 0));
            Assert.AreEqual(50, test.X);
            Assert.AreEqual(50, test.Y);
            Assert.AreEqual(100, test.Width);
            Assert.AreEqual(100, test.Height);
        }

        [TestMethod()]
        public void CalculateVerticesTest()
        {
            Rectangle test = new Rectangle(50, 50, 100, 100, new Colour(0, 0, 0));
            Assert.AreEqual(test.Vertices[0], new Vector(50, 50));
            Assert.AreEqual(test.Vertices[1], new Vector(150, 50));
            Assert.AreEqual(test.Vertices[2], new Vector(150, -50));
            Assert.AreEqual(test.Vertices[3], new Vector(50, -50));
        }
    }
}