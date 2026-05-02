using NUnit.Framework;
using DigitalIC.Gates;

namespace DigitalIC.Tests.Gates
{
    [TestFixture]
    public class InverterTests
    {
        [Test]
        public void Inverter4049_InitialState_IsFalse()
        {
            var inverter = new Inverter4049();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
            Assert.That(inverter.GetOutput("Y2"), Is.False);
            Assert.That(inverter.GetOutput("Y3"), Is.False);
            Assert.That(inverter.GetOutput("Y4"), Is.False);
            Assert.That(inverter.GetOutput("Y5"), Is.False);
            Assert.That(inverter.GetOutput("Y6"), Is.False);
        }

        [Test]
        public void Inverter4049_InvertsInput()
        {
            var inverter = new Inverter4049();
            inverter.SetInput("A1", false);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.True);
            
            inverter.SetInput("A1", true);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void Inverter4049_Reset_RestoreInitialState()
        {
            var inverter = new Inverter4049();
            inverter.SetInput("A1", true);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
            
            inverter.Reset();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
            Assert.That(inverter.GetInput("A1"), Is.False);
        }

        [Test]
        public void Inverter7404_InitialState_IsFalse()
        {
            var inverter = new Inverter7404();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
            Assert.That(inverter.GetOutput("Y2"), Is.False);
            Assert.That(inverter.GetOutput("Y3"), Is.False);
            Assert.That(inverter.GetOutput("Y4"), Is.False);
            Assert.That(inverter.GetOutput("Y5"), Is.False);
            Assert.That(inverter.GetOutput("Y6"), Is.False);
        }

        [Test]
        public void Inverter7404_InvertsInput()
        {
            var inverter = new Inverter7404();
            inverter.SetInput("A1", false);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.True);
            
            inverter.SetInput("A1", true);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
        }
    }
}
