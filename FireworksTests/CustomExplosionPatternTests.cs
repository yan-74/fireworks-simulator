using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeLibrary;

namespace Fireworks.Tests
{
    [TestClass()]
    public class CustomExplosionPatternTests
    {
        [TestMethod()]
        public void CustomExplosionPatternConstructorTest()
        {
            var pattern = new CustomExplosionPattern(new ShapeLibrary.Vector(0, 10), 30);

            Assert.IsTrue(pattern.NumberOfParticles >= 60 && pattern.NumberOfParticles <= 101);

            Assert.IsTrue(pattern.ExplosionVelocity.X >= -2 && pattern.ExplosionVelocity.X <= 2);
            Assert.IsTrue(pattern.ExplosionVelocity.Y >= -2 && pattern.ExplosionVelocity.Y <= 2);

            Assert.AreEqual(pattern.LaunchVelocity.X, 0);
            Assert.AreEqual(pattern.LaunchVelocity.Y, 10);

            Assert.AreEqual(pattern.ExplosionLifespan, 30);
        }
        [TestMethod()]
        public void ShapeExplosionPatternConstructorNullExceptionTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new CustomExplosionPattern(new Vector(-1, 0), 30));
            Assert.ThrowsException<ArgumentException>(() => new CustomExplosionPattern(new Vector(1, 0), -30));
        }
    }
}