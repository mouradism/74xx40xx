using NUnit.Framework;
using DigitalIC.Gates;

namespace DigitalIC.Tests.Gates
{
    [TestFixture]
    public class ANDGateTests
    {
        [Test]
        public void ANDGate4081_InitialState_IsFalse()
        {
            var gate = new ANDGate4081();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            Assert.That(gate.GetOutput("Y2"), Is.False);
            Assert.That(gate.GetOutput("Y3"), Is.False);
            Assert.That(gate.GetOutput("Y4"), Is.False);
        }

        [Test]
        public void ANDGate4081_TruthTable_Works()
        {
            var gate = new ANDGate4081();
            
            // Test gate 1
            gate.SetInput("A1", false);
            gate.SetInput("B1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            
            gate.SetInput("A1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            
            gate.SetInput("B1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void ANDGate4081_Reset_RestoreInitialState()
        {
            var gate = new ANDGate4081();
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
            
            gate.Reset();
            Assert.That(gate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void ANDGate7411_InitialState_IsFalse()
        {
            var gate = new ANDGate7411();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            Assert.That(gate.GetOutput("Y2"), Is.False);
            Assert.That(gate.GetOutput("Y3"), Is.False);
        }

        [Test]
        public void ANDGate7411_ThreeInput_Works()
        {
            var gate = new ANDGate7411();
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.SetInput("C1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            
            gate.SetInput("C1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void ANDGate7421_InitialState_IsFalse()
        {
            var gate = new ANDGate7421();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            Assert.That(gate.GetOutput("Y2"), Is.False);
        }

        [Test]
        public void ANDGate7421_FourInput_Works()
        {
            var gate = new ANDGate7421();
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.SetInput("C1", true);
            gate.SetInput("D1", false);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.False);
            
            gate.SetInput("D1", true);
            gate.Update();
            Assert.That(gate.GetOutput("Y1"), Is.True);
        }
    }
}
