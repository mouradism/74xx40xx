using NUnit.Framework;
using DigitalIC.ALU;

namespace DigitalIC.Tests.ALU
{
    [TestFixture]
    public class ALUTests
    {
        [Test]
        public void ALU74LS181_ArithmeticAdd_Works()
        {
            var alu = new ALU74LS181();
            alu.SetInput("A0", true);
            alu.SetInput("A1", false);
            alu.SetInput("A2", false);
            alu.SetInput("A3", false);  // 1
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", false);
            alu.SetInput("B3", false);  // 1
            alu.SetInput("S0", true);
            alu.SetInput("S1", false);
            alu.SetInput("S2", false);
            alu.SetInput("S3", false);  // Add operation
            alu.SetInput("M", false);  // Arithmetic mode
            alu.Update();

            // 1 + 1 = 2
            Assert.That(alu.GetOutput("F0"), Is.False);
            Assert.That(alu.GetOutput("F1"), Is.True);
            Assert.That(alu.GetOutput("F2"), Is.False);
            Assert.That(alu.GetOutput("F3"), Is.False);
        }

        [Test]
        public void ALU74LS181_LogicAnd_Works()
        {
            var alu = new ALU74LS181();
            alu.SetInput("A0", true);
            alu.SetInput("A1", true);
            alu.SetInput("A2", false);
            alu.SetInput("A3", false);
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", false);
            alu.SetInput("B3", false);
            alu.SetInput("S0", false);
            alu.SetInput("S1", true);
            alu.SetInput("S2", true);
            alu.SetInput("S3", true);  // AND operation
            alu.SetInput("M", true);  // Logic mode
            alu.Update();

            // 1 AND 1 = 1, 1 AND 0 = 0
            Assert.That(alu.GetOutput("F0"), Is.True);
            Assert.That(alu.GetOutput("F1"), Is.True);
        }

        [Test]
        public void ALU74LS181_Comparator_AEqualsB()
        {
            var alu = new ALU74LS181();
            alu.SetInput("A0", true);
            alu.SetInput("A1", false);
            alu.SetInput("A2", true);
            alu.SetInput("A3", false);  // 5
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", true);
            alu.SetInput("B3", false);  // 5
            alu.SetInput("M", true);  // Logic mode
            alu.Update();

            Assert.That(alu.GetOutput("A_EQ_B"), Is.True);
        }

        [Test]
        public void ALU74LS181_Comparator_ANotEqualsB()
        {
            var alu = new ALU74LS181();
            alu.SetInput("A0", true);
            alu.SetInput("A1", false);
            alu.SetInput("A2", false);
            alu.SetInput("A3", false);  // 1
            alu.SetInput("B0", false);
            alu.SetInput("B1", true);
            alu.SetInput("B2", false);
            alu.SetInput("B3", false);  // 2
            alu.SetInput("M", true);  // Logic mode
            alu.Update();

            Assert.That(alu.GetOutput("A_EQ_B"), Is.False);
        }
    }
}
