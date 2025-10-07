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
    public class CircleTests
    {
        [TestMethod()]
        public void CircleConstructorTest()
        {
            Circle test = new Circle(200, 200, 50, new Colour(0, 0, 0));
            Assert.AreEqual(new Vector(200, 200), test.Center);
            Assert.AreEqual(50, test.Radius);
        }

        [TestMethod()]
        public void CalculateVerticesTest()
        {
            Circle test = new Circle(200, 200, 50, new Colour(0, 0, 0)); 
            Assert.AreEqual(new Vector(250, 200), test.Vertices[0]);
            Assert.AreEqual(test.Vertices[1], new Vector(225, (float)243.30127));
            Assert.AreEqual(test.Vertices[2], new Vector(175, (float)243.30127));
            Assert.AreEqual(test.Vertices[3], new Vector(150, 200));
            Assert.AreEqual(test.Vertices[4], new Vector(175, (float)156.69873));
            Assert.AreEqual(test.Vertices[5], new Vector(225, (float)156.69873)); 
        }
    }
}