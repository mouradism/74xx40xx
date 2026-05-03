using NUnit.Framework;
using DigitalIC.Gates;
using DigitalIC.VlLabIntegration;

namespace DigitalIC.VlLabIntegration.Tests
{
    [TestFixture]
    public class GateTruthTableTests
    {
        [Test]
        public void Inverter4049_TruthTable_Correct()
        {
            var inverter = new Inverter4049();
            
            // Test inversion: A -> NOT A
            inverter.SetInput("A1", false);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.True);
            
            inverter.SetInput("A1", true);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void ANDGate4081_TruthTable_Correct()
        {
            var andGate = new ANDGate4081();
            
            // Test AND truth table: A AND B
            andGate.SetInput("A1", false);
            andGate.SetInput("B1", false);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.False);
            
            andGate.SetInput("A1", false);
            andGate.SetInput("B1", true);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.False);
            
            andGate.SetInput("A1", true);
            andGate.SetInput("B1", false);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.False);
            
            andGate.SetInput("A1", true);
            andGate.SetInput("B1", true);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void ORGate4071_TruthTable_Correct()
        {
            var orGate = new ORGate4071();
            
            // Test OR truth table: A OR B
            orGate.SetInput("A1", false);
            orGate.SetInput("B1", false);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.False);
            
            orGate.SetInput("A1", false);
            orGate.SetInput("B1", true);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.True);
            
            orGate.SetInput("A1", true);
            orGate.SetInput("B1", false);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.True);
            
            orGate.SetInput("A1", true);
            orGate.SetInput("B1", true);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void NANDGate4011_TruthTable_Correct()
        {
            var nandGate = new NANDGate4011();
            
            // Test NAND truth table: NOT (A AND B)
            nandGate.SetInput("A1", false);
            nandGate.SetInput("B1", false);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.True);
            
            nandGate.SetInput("A1", false);
            nandGate.SetInput("B1", true);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.True);
            
            nandGate.SetInput("A1", true);
            nandGate.SetInput("B1", false);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.True);
            
            nandGate.SetInput("A1", true);
            nandGate.SetInput("B1", true);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void NORGate4001_TruthTable_Correct()
        {
            var norGate = new NORGate4001();
            
            // Test NOR truth table: NOT (A OR B)
            norGate.SetInput("A1", false);
            norGate.SetInput("B1", false);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.True);
            
            norGate.SetInput("A1", false);
            norGate.SetInput("B1", true);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.False);
            
            norGate.SetInput("A1", true);
            norGate.SetInput("B1", false);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.False);
            
            norGate.SetInput("A1", true);
            norGate.SetInput("B1", true);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void XORGate4030_TruthTable_Correct()
        {
            var xorGate = new XORGate4030();
            
            // Test XOR truth table: A XOR B
            xorGate.SetInput("A1", false);
            xorGate.SetInput("B1", false);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.False);
            
            xorGate.SetInput("A1", false);
            xorGate.SetInput("B1", true);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.True);
            
            xorGate.SetInput("A1", true);
            xorGate.SetInput("B1", false);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.True);
            
            xorGate.SetInput("A1", true);
            xorGate.SetInput("B1", true);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void XNORGate4077_TruthTable_Correct()
        {
            var xnorGate = new XNORGate4077();
            
            // Test XNOR truth table: NOT (A XOR B)
            xnorGate.SetInput("A1", false);
            xnorGate.SetInput("B1", false);
            xnorGate.Update();
            Assert.That(xnorGate.GetOutput("Y1"), Is.True);
            
            xnorGate.SetInput("A1", false);
            xnorGate.SetInput("B1", true);
            xnorGate.Update();
            Assert.That(xnorGate.GetOutput("Y1"), Is.False);
            
            xnorGate.SetInput("A1", true);
            xnorGate.SetInput("B1", false);
            xnorGate.Update();
            Assert.That(xnorGate.GetOutput("Y1"), Is.False);
            
            xnorGate.SetInput("A1", true);
            xnorGate.SetInput("B1", true);
            xnorGate.Update();
            Assert.That(xnorGate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void Inverter7404_TruthTable_Correct()
        {
            var inverter = new Inverter7404();
            
            // Test inversion (TTL version)
            inverter.SetInput("A1", false);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.True);
            
            inverter.SetInput("A1", true);
            inverter.Update();
            Assert.That(inverter.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void ORGate7432_TruthTable_Correct()
        {
            var orGate = new ORGate7432();
            
            // Test OR truth table (TTL version)
            orGate.SetInput("A1", false);
            orGate.SetInput("B1", false);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.False);
            
            orGate.SetInput("A1", false);
            orGate.SetInput("B1", true);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.True);
            
            orGate.SetInput("A1", true);
            orGate.SetInput("B1", false);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.True);
            
            orGate.SetInput("A1", true);
            orGate.SetInput("B1", true);
            orGate.Update();
            Assert.That(orGate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void ANDGate7408_TruthTable_Correct()
        {
            var andGate = new ANDGate7408();
            
            // Test AND truth table (TTL version)
            andGate.SetInput("A1", false);
            andGate.SetInput("B1", false);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.False);
            
            andGate.SetInput("A1", false);
            andGate.SetInput("B1", true);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.False);
            
            andGate.SetInput("A1", true);
            andGate.SetInput("B1", false);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.False);
            
            andGate.SetInput("A1", true);
            andGate.SetInput("B1", true);
            andGate.Update();
            Assert.That(andGate.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void NANDGate7400_TruthTable_Correct()
        {
            var nandGate = new NANDGate7400();
            
            // Test NAND truth table (TTL version)
            nandGate.SetInput("A1", false);
            nandGate.SetInput("B1", false);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.True);
            
            nandGate.SetInput("A1", false);
            nandGate.SetInput("B1", true);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.True);
            
            nandGate.SetInput("A1", true);
            nandGate.SetInput("B1", false);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.True);
            
            nandGate.SetInput("A1", true);
            nandGate.SetInput("B1", true);
            nandGate.Update();
            Assert.That(nandGate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void NORGate7402_TruthTable_Correct()
        {
            var norGate = new NORGate7402();
            
            // Test NOR truth table (TTL version)
            norGate.SetInput("A1", false);
            norGate.SetInput("B1", false);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.True);
            
            norGate.SetInput("A1", false);
            norGate.SetInput("B1", true);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.False);
            
            norGate.SetInput("A1", true);
            norGate.SetInput("B1", false);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.False);
            
            norGate.SetInput("A1", true);
            norGate.SetInput("B1", true);
            norGate.Update();
            Assert.That(norGate.GetOutput("Y1"), Is.False);
        }

        [Test]
        public void XORGate7486_TruthTable_Correct()
        {
            var xorGate = new XORGate7486();
            
            // Test XOR truth table (TTL version)
            xorGate.SetInput("A1", false);
            xorGate.SetInput("B1", false);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.False);
            
            xorGate.SetInput("A1", false);
            xorGate.SetInput("B1", true);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.True);
            
            xorGate.SetInput("A1", true);
            xorGate.SetInput("B1", false);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.True);
            
            xorGate.SetInput("A1", true);
            xorGate.SetInput("B1", true);
            xorGate.Update();
            Assert.That(xorGate.GetOutput("Y1"), Is.False);
        }
    }
}
