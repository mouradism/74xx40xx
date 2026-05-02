using NUnit.Framework;
using DigitalIC.ShiftRegisters;

namespace DigitalIC.Tests.ShiftRegisters
{
    [TestFixture]
    public class ShiftRegisterTests
    {
        [Test]
        public void ShiftRegister74HC164_InitialState_IsZero()
        {
            var sr = new ShiftRegister74HC164();
            for (int i = 0; i < 8; i++)
            {
                Assert.That(sr.GetOutput($"Q{i}"), Is.False);
            }
        }

        [Test]
        public void ShiftRegister74HC164_SerialShift_Works()
        {
            var sr = new ShiftRegister74HC164();
            sr.SetInput("A", true);
            sr.SetInput("B", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q0"), Is.True);
            Assert.That(sr.GetOutput("Q1"), Is.False);

            // Shift again
            sr.SetInput("A", false);
            sr.SetInput("B", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q0"), Is.False);
            Assert.That(sr.GetOutput("Q1"), Is.True);
        }

        [Test]
        public void ShiftRegister74HC164_AsyncClear_Works()
        {
            var sr = new ShiftRegister74HC164();
            sr.SetInput("A", true);
            sr.SetInput("B", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();
            Assert.That(sr.GetOutput("Q0"), Is.True);

            sr.SetInput("CLR_N", false);
            sr.Update();
            for (int i = 0; i < 8; i++)
            {
                Assert.That(sr.GetOutput($"Q{i}"), Is.False);
            }
        }

        [Test]
        public void ShiftRegister74HC164_SerialInputs_ANDed()
        {
            var sr = new ShiftRegister74HC164();
            sr.SetInput("A", true);
            sr.SetInput("B", false);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q0"), Is.False);
        }

        [Test]
        public void ShiftRegister74HC165_ParallelLoad_Works()
        {
            var sr = new ShiftRegister74HC165();
            for (int i = 0; i < 8; i++)
            {
                sr.SetInput($"D{i}", (i % 2) == 0);
            }
            sr.SetInput("SHIFT_N", true);
            sr.Update();
            sr.SetInput("SHIFT_N", false);
            sr.Update();

            Assert.That(sr.GetOutput("Q7"), Is.EqualTo((7 % 2) == 0));
        }

        [Test]
        public void ShiftRegister74HC165_SerialShift_Works()
        {
            var sr = new ShiftRegister74HC165();
            sr.SetInput("SER", true);
            sr.SetInput("SHIFT_N", true);
            sr.SetInput("CLK_INH", false);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q7"), Is.False);
        }

        [Test]
        public void ShiftRegister74HC165_ClockInhibit_Works()
        {
            var sr = new ShiftRegister74HC165();
            sr.SetInput("SER", true);
            sr.SetInput("SHIFT_N", true);
            sr.SetInput("CLK_INH", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q7"), Is.False);
        }

        [Test]
        public void ShiftRegister74HC194_HoldMode_Works()
        {
            var sr = new ShiftRegister74HC194();
            sr.SetInput("S0", false);
            sr.SetInput("S1", false);
            sr.SetInput("D0", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q0"), Is.False);
        }

        [Test]
        public void ShiftRegister74HC194_ShiftRight_Works()
        {
            var sr = new ShiftRegister74HC194();
            sr.SetInput("S0", true);
            sr.SetInput("S1", false);
            sr.SetInput("SR", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q0"), Is.True);
        }

        [Test]
        public void ShiftRegister74HC194_ShiftLeft_Works()
        {
            var sr = new ShiftRegister74HC194();
            sr.SetInput("S0", false);
            sr.SetInput("S1", true);
            sr.SetInput("SL", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q3"), Is.True);
        }

        [Test]
        public void ShiftRegister74HC194_ParallelLoad_Works()
        {
            var sr = new ShiftRegister74HC194();
            sr.SetInput("S0", true);
            sr.SetInput("S1", true);
            sr.SetInput("D0", true);
            sr.SetInput("D1", false);
            sr.SetInput("D2", true);
            sr.SetInput("D3", false);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();

            Assert.That(sr.GetOutput("Q0"), Is.True);
            Assert.That(sr.GetOutput("Q1"), Is.False);
            Assert.That(sr.GetOutput("Q2"), Is.True);
            Assert.That(sr.GetOutput("Q3"), Is.False);
        }

        [Test]
        public void ShiftRegister74HC194_AsyncClear_Works()
        {
            var sr = new ShiftRegister74HC194();
            sr.SetInput("S0", true);
            sr.SetInput("S1", true);
            sr.SetInput("D0", true);
            sr.SetInput("CLK", false);
            sr.Update();
            sr.SetInput("CLK", true);
            sr.Update();
            Assert.That(sr.GetOutput("Q0"), Is.True);

            sr.SetInput("CLR_N", false);
            sr.Update();
            for (int i = 0; i < 4; i++)
            {
                Assert.That(sr.GetOutput($"Q{i}"), Is.False);
            }
        }
    }
}
