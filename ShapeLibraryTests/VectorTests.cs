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
    public class VectorTests
    {
        [TestMethod()]
        public void VectorConstructorTest()
        {
            Vector test = new Vector(2, 5);
            Assert.AreEqual(2, test.X);
            Assert.AreEqual(5, test.Y);
        }

        [TestMethod()]
        public void VectorConstructorTest2()
        {
            Vector v = new Vector(2, 5);
            Vector test = new Vector(v);
            Assert.AreEqual(2, test.X);
            Assert.AreEqual(5, test.Y);
        }

        [TestMethod()]
        public void VectorAdditionTest()
        {
            Vector test = new Vector(2, 5);
            Vector test2 = new Vector(1, 3);
            Vector result = test + test2;
            Assert.AreEqual(3, result.X);
            Assert.AreEqual(8, result.Y);
        }

        [TestMethod()]
        public void VectorNegativeAdditionTest()
        {
            Vector test = new Vector(-2, -5);
            Vector test2 = new Vector(1, 3);
            Vector result = test + test2;
            Assert.AreEqual(-1, result.X);
            Assert.AreEqual(-2, result.Y);
        }

        [TestMethod()]
        public void VectorSubtractionTest()
        {
            Vector test = new Vector(2, 5);
            Vector test2 = new Vector(1, 3);
            Vector result = test - test2;
            Assert.AreEqual(1, result.X);
            Assert.AreEqual(2, result.Y);
        }

        [TestMethod()]
        public void VectorNegativeSubtractionTest()
        {
            Vector test = new Vector(-2, -5);
            Vector test2 = new Vector(1, 3);
            Vector result = test - test2;
            Assert.AreEqual(-3, result.X);
            Assert.AreEqual(-8, result.Y);
        }

        [TestMethod()]
        public void VectorMultiplicationTest()
        {
            Vector test = new Vector(2, 5);
            int scalar = 3;
            Vector result = test * scalar;
            Assert.AreEqual(6, result.X);
            Assert.AreEqual(15, result.Y);
        }

        [TestMethod()]
        public void VectorDivisionTest()
        {
            Vector test = new Vector(2, 6);
            int scalar = 4;
            Vector result = test / scalar;
            Assert.AreEqual(0.5, result.X);
            Assert.AreEqual(1.5, result.Y);
        }

        [TestMethod()]
        public void MagnitudeTest()
        {
            Vector test = new Vector(3, 4);
            Assert.AreEqual(5, Vector.Magnitude(test));
        }

        [TestMethod()]
        public void NegativeMagnitudeTest()
        {
            Vector test = new Vector(-3, -4);
            Assert.AreNotEqual(-5, Vector.Magnitude(test));
            Assert.AreEqual(5, Vector.Magnitude(test));
        }

        [TestMethod()]
        public void NormalizeTest()
        {
            Vector test = new Vector(3, 4);
            Assert.AreEqual(new Vector(0.6F, 0.8F), Vector.Normalize(test));
        }

        [TestMethod()]
        public void NormalizeZeroTest()
        {
            Vector zero = new Vector(0,0);
            Assert.AreNotEqual(new Vector(float.NaN, float.NaN), Vector.Normalize(zero));
            Assert.AreEqual(zero, Vector.Normalize(zero));
        }

        [TestMethod()]
        public void VectorToStringTest()
        {
            Vector test = new Vector(3, 4);
            Assert.AreEqual("Component X: 3, Component Y: 4", test.ToString());
        }
    }
}