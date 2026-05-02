using NUnit.Framework;
using DigitalIC.Adders;

namespace DigitalIC.Tests.Adders
{
    [TestFixture]
    public class AdderTests
    {
        [Test]
        public void HalfAdder_TruthTable_AllCases()
        {
            var adder = new HalfAdder();
            
            adder.SetInput("A", false);
            adder.SetInput("B", false);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.False);
            Assert.That(adder.GetOutput("Carry"), Is.False);
            
            adder.SetInput("A", false);
            adder.SetInput("B", true);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.True);
            Assert.That(adder.GetOutput("Carry"), Is.False);
            
            adder.SetInput("A", true);
            adder.SetInput("B", false);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.True);
            Assert.That(adder.GetOutput("Carry"), Is.False);
            
            adder.SetInput("A", true);
            adder.SetInput("B", true);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.False);
            Assert.That(adder.GetOutput("Carry"), Is.True);
        }

        [Test]
        public void FullAdder_TruthTable_AllCases()
        {
            var adder = new FullAdder();
            
            // 0 + 0 + 0 = 0, carry 0
            adder.SetInput("A", false);
            adder.SetInput("B", false);
            adder.SetInput("Cin", false);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.False);
            Assert.That(adder.GetOutput("Cout"), Is.False);
            
            // 1 + 0 + 0 = 1, carry 0
            adder.SetInput("A", true);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.True);
            Assert.That(adder.GetOutput("Cout"), Is.False);
            
            // 1 + 1 + 0 = 0, carry 1
            adder.SetInput("B", true);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.False);
            Assert.That(adder.GetOutput("Cout"), Is.True);
            
            // 1 + 1 + 1 = 1, carry 1
            adder.SetInput("Cin", true);
            adder.Update();
            Assert.That(adder.GetOutput("Sum"), Is.True);
            Assert.That(adder.GetOutput("Cout"), Is.True);
        }

        [Test]
        public void Adder74HC283_AdditionWithoutCarry_Works()
        {
            var adder = new Adder74HC283();
            adder.SetInput("A0", true);
            adder.SetInput("A1", false);
            adder.SetInput("A2", true);
            adder.SetInput("A3", false);  // 5
            adder.SetInput("B0", false);
            adder.SetInput("B1", true);
            adder.SetInput("B2", false);
            adder.SetInput("B3", true);  // 10
            adder.SetInput("C0", false);
            adder.Update();

            // 5 + 10 = 15
            Assert.That(adder.GetOutput("S0"), Is.True);
            Assert.That(adder.GetOutput("S1"), Is.True);
            Assert.That(adder.GetOutput("S2"), Is.True);
            Assert.That(adder.GetOutput("S3"), Is.True);
            Assert.That(adder.GetOutput("C4"), Is.False);
        }

        [Test]
        public void Adder74HC283_AdditionWithCarry_Overflow()
        {
            var adder = new Adder74HC283();
            adder.SetInput("A0", true);
            adder.SetInput("A1", true);
            adder.SetInput("A2", true);
            adder.SetInput("A3", true);  // 15
            adder.SetInput("B0", true);
            adder.SetInput("B1", false);
            adder.SetInput("B2", false);
            adder.SetInput("B3", false);  // 1
            adder.SetInput("C0", false);
            adder.Update();

            // 15 + 1 = 16 (overflow)
            Assert.That(adder.GetOutput("S0"), Is.False);
            Assert.That(adder.GetOutput("S1"), Is.False);
            Assert.That(adder.GetOutput("S2"), Is.False);
            Assert.That(adder.GetOutput("S3"), Is.False);
            Assert.That(adder.GetOutput("C4"), Is.True);
        }
    }
}
