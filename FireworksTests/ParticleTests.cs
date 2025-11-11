using Fireworks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks.Tests
{
    [TestClass()]
    public class ParticleTests
    {
        private Colour _color = new Colour(0, 0, 0);

        [TestMethod()]
        public void ParticleConstructorTest()
        {
            Particle test = new Particle(200, 200, _color, 10);
            Assert.AreEqual(new Vector(200, 200), test.Position);
        }
        [TestMethod()]
        public void NegativeParticleConstructorTest()
        {
            Particle test = new Particle(-200, -200, _color, 10);
            Assert.AreEqual(new Vector(-200, -200), test.Position);
        }
        [TestMethod()]
        public void CircleConstructorNegativeRadiusTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Particle(200, 300, _color, -10));
            Assert.ThrowsException<ArgumentException>(() => new Particle(200, 300, _color, 0));
        }
        [TestMethod()]
        public void LifespanDecreasesTest()
        {
            Particle test = new Particle(200, 200, _color, 3);
            test.Update();
            test.Update();
            test.Update();
            Assert.AreEqual(true, test.Done);
        }
        [TestMethod()]
        public void ParticleDoneTest()
        {
            Particle posTest = new Particle(-200, -200, _color, 10);
            Particle negTest = new Particle(-200, -200, _color, 1);
            negTest.Update();
            Assert.AreEqual(false, posTest.Done);
            Assert.AreEqual(true, negTest.Done);
        }
        
        [TestMethod()]
        public void ApplyGravityTest()
        {
            Particle test = new Particle(200, 200, _color, 10);
            test.ApplyGravity();
            Assert.AreEqual(new Vector(0, 0.20f), test.Acceleration);
        }
        [TestMethod()]
        public void ApplyVelocityTest()
        {
            Particle test = new Particle(200, 200, _color, 10);
            test.ApplyVelocity(new Vector(0, 4.8f));
            Assert.AreEqual(new Vector(0, 4.8f), test.Velocity);
            test.ApplyVelocity(new Vector(0, 4.8f));
            Assert.AreEqual(new Vector(0, 9.6f), test.Velocity);
        }

        [TestMethod()]
        public void UpdateTest()
        {
            //Position (200, 200)
            Particle test = new Particle(200, 200, _color, 10);
            //Acceleration = 0.20f
            test.ApplyGravity();
            //Velocity = 4.80f
            test.ApplyVelocity(new Vector(0, 4.80f));
            //Position (200, 204.80f)
            //Velocity 5.0f
            //Circle = (200, 204.80f, 2.0f, colour)
            test.Update();

            Assert.AreEqual(new Vector(200, 204.80f), test.Position);
            Assert.AreEqual(new Vector(0, 5.0f), test.Velocity);

            Assert.AreEqual(200, test.Circle.Center.X);
            Assert.AreEqual(204.80f, test.Circle.Center.Y);
        }
    }
}