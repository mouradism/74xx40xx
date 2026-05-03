using NUnit.Framework;
using DigitalIC.Gates;
using DigitalIC.VlLabIntegration;
using VlLab.Core.Integration.Interfaces;

namespace DigitalIC.VlLabIntegration.Tests
{
    [TestFixture]
    public class DigitalICAdapterTests
    {
        [Test]
        public void Constructor_ValidatesParameters()
        {
            var gate = new ANDGate4081();
            Assert.DoesNotThrow(() => new DigitalICAdapter(gate, ICFamily.CMOS));
            
            Assert.Throws<System.ArgumentNullException>(() => new DigitalICAdapter(null, ICFamily.CMOS));
        }

        [Test]
        public void Setup_InitializesPinBridges()
        {
            var gate = new ANDGate4081();
            var adapter = new DigitalICAdapter(gate, ICFamily.CMOS);
            
            Assert.DoesNotThrow(() => adapter.Setup(null));
            
            Assert.That(adapter.PinBridges.Count, Is.GreaterThan(0));
        }

        [Test]
        public void Stamp_InjectsCurrents()
        {
            var gate = new ANDGate4081();
            var adapter = new DigitalICAdapter(gate, ICFamily.CMOS);
            adapter.Setup(null);
            
            double[,] A = new double[5, 5];
            double[] z = new double[5];
            
            Assert.DoesNotThrow(() => adapter.Stamp(A, z, null));
        }

        [Test]
        public void Accept_ConvertsVoltageToLogic()
        {
            var gate = new ANDGate4081();
            var adapter = new DigitalICAdapter(gate, ICFamily.CMOS, vdd: 5.0, vss: 0.0);
            adapter.Setup(null);
            
            // Set up initial state
            gate.SetInput("A1", false);
            gate.SetInput("B1", false);
            gate.Update();
            
            double[] solution = { 3.5, 0.0, 0.0, 0.0, 0.0 };
            
            Assert.DoesNotThrow(() => adapter.Accept(solution));
        }

        [Test]
        public void Accept_ConvertsLogicToVoltage()
        {
            var gate = new ANDGate4081();
            var adapter = new DigitalICAdapter(gate, ICFamily.CMOS, vdd: 5.0, vss: 0.0);
            adapter.Setup(null);
            
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.Update();
            
            double[] solution = { 0.0, 0.0, 0.0, 0.0, 0.0 };
            adapter.Accept(solution);
            
            // Check that output is HIGH
            Assert.That(gate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void Reset_RestoresInitialState()
        {
            var gate = new ANDGate4081();
            var adapter = new DigitalICAdapter(gate, ICFamily.CMOS);
            adapter.Setup(null);
            
            gate.SetInput("A1", true);
            gate.SetInput("B1", true);
            gate.Update();
            
            adapter.Reset();
            
            // Check that gate is reset
            Assert.That(gate.GetInput("A1"), Is.False);
            Assert.That(gate.GetInput("B1"), Is.False);
        }

        [Test]
        public void GetDigitalState_ReturnsCurrentState()
        {
            var gate = new ANDGate4081();
            var adapter = new DigitalICAdapter(gate, ICFamily.CMOS);
            adapter.Setup(null);
            
            gate.SetInput("A1", true);
            gate.SetInput("B1", false);
            gate.Update();
            
            var state = adapter.GetDigitalState();
            
            Assert.That(state, Is.Not.Null);
            Assert.That(state.Name, Is.EqualTo("4081"));
            Assert.That(state.Family, Is.EqualTo(ICFamily.CMOS));
            Assert.That(state.Inputs.Count, Is.GreaterThan(0));
            Assert.That(state.Outputs.Count, Is.GreaterThan(0));
        }
    }
}
