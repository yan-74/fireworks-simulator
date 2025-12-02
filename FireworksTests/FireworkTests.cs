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
    internal class DummyExplosionPattern: IExplosionPattern
    {
        public int NumberOfParticles { get; set; } = 60;
        public Vector ExplosionVelocity { get; set; } = new Vector(-2f, -2f);
        public Vector LaunchVelocity { get; set; } = new Vector(0, -10);
        public int ExplosionLifespan { get; set; } = 2;
    }

    [TestClass()]
    public class FireworkTests
    {
        private Colour _color = new Colour(255, 255, 0);

        [TestMethod()]
        public void FireworkConstructorTest()
        {
            IExplosionPattern pattern = new DummyExplosionPattern();
            Firework test = new Firework(640, 480, 100, 200, _color, pattern);
            Assert.AreEqual(100f, test.Launcher.Position.X);
            Assert.AreEqual(200f, test.Launcher.Position.Y);
            Assert.AreEqual(false, test.Exploded);
            Assert.AreEqual(false, test.Finished);
            Assert.AreEqual(0, test.Particles.Count);
        }
        [TestMethod()]
        public void FireworkConstructorExceptionTest()
        {
            IExplosionPattern pattern = new DummyExplosionPattern();
            //negative width/height
            Assert.ThrowsException<ArgumentException>(() => new Firework(640, -480, 100f, 200f, _color, pattern));
            //negative x value
            Assert.ThrowsException<ArgumentException>(() => new Firework(640, 480, -100f, 200f, _color, pattern));
            //y value out of bounds
            Assert.ThrowsException<ArgumentException>(() => new Firework(640, 480, 100f, 700f, _color, pattern));
        }
        [TestMethod()]
        public void LaunchTest()
        {
            IExplosionPattern pattern = new DummyExplosionPattern();
            Firework test = new Firework(100, 200, _color, pattern);
            Vector before = test.Launcher.Velocity;
            test.Launch();

            //test if acceleration got applied
            Assert.AreEqual(0.20, test.Launcher.Acceleration.Y, 0.01);
            //test if velocity was added
            Assert.AreEqual(pattern.LaunchVelocity.Y, test.Launcher.Velocity.Y);
            Assert.AreNotEqual(before, test.Launcher.Velocity);
        }
        [TestMethod()]
        public void LauncherDoneTest()
        {
            IExplosionPattern pattern = new DummyExplosionPattern();
            Firework test = new Firework(100, 200, _color, pattern);
            test.Launch();
            test.Update();
            test.Update();
            test.Update();
            Assert.AreEqual(true, test.Exploded);
        }
        [TestMethod()]
        public void ExplosionParticlesCreatedTest()
        {
            IExplosionPattern pattern = new DummyExplosionPattern();
            Firework test = new Firework(100, 200, _color, pattern);
            test.Launch();
            test.Update();
            test.Update();
            test.Update();
            Assert.AreEqual(pattern.NumberOfParticles, test.Particles.Count);
            Assert.AreEqual(test.Particles[0].Velocity, test.Launcher.Velocity + pattern.ExplosionVelocity);
        }
        [TestMethod()]
        public void ExplosionParticlesUpdatedTest()
        {
            IExplosionPattern pattern = new DummyExplosionPattern();
            Firework test = new Firework(100, 200, _color, pattern);
            test.Launch();

            test.Update();
            //particles are created
            test.Update();
            //update particles for the first time
            test.Update();

            Vector initialPosition = test.Particles[0].Position;
            Vector initialVelocity = test.Particles[0].Velocity;

            //update particles again
            test.Update();

            //check if particle got updated
            //not sure how to test if particle gets removed since its a rand number
            Assert.AreNotEqual(initialPosition, test.Particles[0].Position);
            Assert.AreNotEqual(initialVelocity, test.Particles[0].Velocity);
            Assert.AreEqual(false, test.Finished);
        }
    }
}