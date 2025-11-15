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
    internal class DummyShape : IShape
    {
        public List<Vector> Vertices { get; set; } = 
            new List<Vector> { new Vector(10, 0), new Vector(0, 2)};
        public Colour Colour { get; set; } = new Colour(0, 0, 0);
    }

    [TestClass()]
    public class ShapeExplosionPatternTests
    {
        [TestMethod()]
        public void ShapeExplosionPatternConstructorTest()
        {
            var shape = new DummyShape();
            var pattern = new ShapeExplosionPattern(shape);

            Assert.AreEqual(2, pattern.NumberOfParticles);
            //check lifespan and launch velocities are within range of random
            Assert.IsTrue(pattern.ExplosionLifespan >= 10 && pattern.ExplosionLifespan <= 54);
            Assert.IsTrue(pattern.LaunchVelocity.Y >= -13f && pattern.LaunchVelocity.Y <= -8f);
        }
        [TestMethod()]
        public void ShapeExplosionPatternConstructorNullExceptionTest()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new ShapeExplosionPattern(null));
        }
        [TestMethod()]
        public void ExplosionVelocityTest()
        {
            var shape = new DummyShape();
            var pattern = new ShapeExplosionPattern(shape);

            //get explosion velocity of vertex[0]
            Vector ev1 = pattern.ExplosionVelocity;
            float maxOffset1 = Vector.Magnitude(shape.Vertices[0]) * 0.2f;

            Assert.IsTrue(ev1.X >= shape.Vertices[0].X);
            Assert.IsTrue(ev1.Y >= shape.Vertices[0].Y);
            //check that resulting explosion velocity is not greater than the original vertice + max random offset
            //max offset of vertice 1 should be 10 (magnitude) * 0.2 = 2, so explosionVelocity should not be greater than 12
            Assert.IsTrue(ev1.X <= shape.Vertices[0].X + maxOffset1 + 0.0001f);
            Assert.IsTrue(ev1.Y <= shape.Vertices[0].X + maxOffset1 + 0.0001f);

            //get explosion evlocity of vertex[1]
            Vector ev2 = pattern.ExplosionVelocity;
            float maxOffset2 = Vector.Magnitude(shape.Vertices[1]) * 0.2f;

            Assert.IsTrue(ev2.X >= shape.Vertices[1].X);
            Assert.IsTrue(ev2.Y >= shape.Vertices[1].Y);

            Assert.IsTrue(ev2.X <= shape.Vertices[0].X + maxOffset1 + 0.0001f);
            Assert.IsTrue(ev2.Y <= shape.Vertices[0].X + maxOffset1 + 0.0001f);
        }
    }
}


