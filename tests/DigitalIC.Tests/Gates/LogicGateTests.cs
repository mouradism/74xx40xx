using NUnit.Framework;
using DigitalIC.Gates;

namespace DigitalIC.Tests.Gates
{
    [TestFixture]
    public class LogicGateTests
    {
        [Test]
        public void ORGate4071_InitialState_IsFalse()
        {
            var gate = new ORGate4071();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void ORGate4071_TruthTable_Works()
        {
            var gate = new ORGate4071();
            gate.SetInput("A1", false);
            gate.SetInput("B1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            
            gate.SetInput("A1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
            
            gate.SetInput("A1", false);
            gate.SetInput("B1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void NANDGate4011_InitialState_IsTrue()
        {
            var gate = new NANDGate4011();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void NANDGate4011_TruthTable_Works()
        {
            var gate = new NANDGate4011();
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            
            gate.SetInput("A1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void NORGate4001_InitialState_IsTrue()
        {
            var gate = new NORGate4001();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void NORGate4001_TruthTable_Works()
        {
            var gate = new NORGate4001();
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            
            gate.SetInput("A1", false);
            gate.SetInput("B1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void XORGate4030_InitialState_IsFalse()
        {
            var gate = new XORGate4030();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void XORGate4030_TruthTable_Works()
        {
            var gate = new XORGate4030();
            gate.SetInput("A1", true);
            gate.SetInput("B1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
            
            gate.SetInput("B1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void XNORGate4077_InitialState_IsTrue()
        {
            var gate = new XNORGate4077();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void XNORGate4077_TruthTable_Works()
        {
            var gate = new XNORGate4077();
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
            
            gate.SetInput("A1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void Buffer4050_PassesInput()
        {
            var buffer = new Buffer4050();
            buffer.SetInput("A1", true);
            buffer.Update();
            Assert.That(buffer.GetOutput("Y1"), Is.True);
            
            buffer.SetInput("A1", false);
            buffer.Update();
            Assert.That(buffer.GetOutput("Y1"), Is.False);
        }
    }
}
