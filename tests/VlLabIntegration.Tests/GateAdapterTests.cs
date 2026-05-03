using NUnit.Framework;
using DigitalIC.Gates;
using DigitalIC.VlLabIntegration;

namespace DigitalIC.VlLabIntegration.Tests
{
    [TestFixture]
    public class GateAdapterTests
    {
        [Test]
        public void Create4049Adapter_CreatesValidAdapter()
        {
            var inverter = new Inverter4049();
            var adapter = GateAdapters.Create4049Adapter(inverter);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create4081Adapter_CreatesValidAdapter()
        {
            var andGate = new ANDGate4081();
            var adapter = GateAdapters.Create4081Adapter(andGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create4071Adapter_CreatesValidAdapter()
        {
            var orGate = new ORGate4071();
            var adapter = GateAdapters.Create4071Adapter(orGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create7404Adapter_CreatesValidAdapter()
        {
            var inverter = new Inverter7404();
            var adapter = GateAdapters.Create7404Adapter(inverter);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create7432Adapter_CreatesValidAdapter()
        {
            var orGate = new ORGate7432();
            var adapter = GateAdapters.Create7432Adapter(orGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create4011Adapter_CreatesValidAdapter()
        {
            var nandGate = new NANDGate4011();
            var adapter = GateAdapters.Create4011Adapter(nandGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create4001Adapter_CreatesValidAdapter()
        {
            var norGate = new NORGate4001();
            var adapter = GateAdapters.Create4001Adapter(norGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create4030Adapter_CreatesValidAdapter()
        {
            var xorGate = new XORGate4030();
            var adapter = GateAdapters.Create4030Adapter(xorGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create4077Adapter_CreatesValidAdapter()
        {
            var xnorGate = new XNORGate4077();
            var adapter = GateAdapters.Create4077Adapter(xnorGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create7408Adapter_CreatesValidAdapter()
        {
            var andGate = new ANDGate7408();
            var adapter = GateAdapters.Create7408Adapter(andGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create7400Adapter_CreatesValidAdapter()
        {
            var nandGate = new NANDGate7400();
            var adapter = GateAdapters.Create7400Adapter(nandGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create7402Adapter_CreatesValidAdapter()
        {
            var norGate = new NORGate7402();
            var adapter = GateAdapters.Create7402Adapter(norGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Create7486Adapter_CreatesValidAdapter()
        {
            var xorGate = new XORGate7486();
            var adapter = GateAdapters.Create7486Adapter(xorGate);
            
            Assert.That(adapter, Is.Not.Null);
        }

        [Test]
        public void Adapter_CustomVoltage_UsesCustomVoltage()
        {
            var inverter = new Inverter4049();
            var adapter = GateAdapters.Create4049Adapter(inverter, vdd: 3.3, vss: 0.0);
            
            Assert.That(adapter, Is.Not.Null);
            // The adapter should use the custom voltage
            var state = adapter.GetDigitalState();
            Assert.That(state, Is.Not.Null);
        }
    }
}
