using NUnit.Framework;
using DigitalIC.Multiplexers;

namespace DigitalIC.Tests.Multiplexers
{
    [TestFixture]
    public class MultiplexerTests
    {
        [Test]
        public void Multiplexer74HC151_Disabled_OutputsZero()
        {
            var mux = new Multiplexer74HC151();
            mux.SetInput("E_N", false);
            mux.Update();

            Assert.That(mux.GetOutput("Y"), Is.False);
            Assert.That(mux.GetOutput("Y_N"), Is.True);
        }

        [Test]
        public void Multiplexer74HC151_SelectsCorrectInput()
        {
            var mux = new Multiplexer74HC151();
            
            // Set all inputs to false
            for (int i = 0; i < 8; i++)
            {
                mux.SetInput($"D{i}", false);
            }
            mux.SetInput("D3", true);
            mux.SetInput("S0", true);
            mux.SetInput("S1", true);
            mux.SetInput("S2", false);
            mux.Update();

            Assert.That(mux.GetOutput("Y"), Is.True);
            Assert.That(mux.GetOutput("Y_N"), Is.False);
        }

        [Test]
        public void Multiplexer74HC151_AllInputsTest()
        {
            var mux = new Multiplexer74HC151();

            for (int i = 0; i < 8; i++)
            {
                // Clear all inputs
                for (int j = 0; j < 8; j++)
                {
                    mux.SetInput($"D{j}", false);
                }
                mux.SetInput($"D{i}", true);

                // Set select to i
                mux.SetInput("S0", (i & 1) != 0);
                mux.SetInput("S1", (i & 2) != 0);
                mux.SetInput("S2", (i & 4) != 0);
                mux.Update();

                Assert.That(mux.GetOutput("Y"), Is.True, $"Failed for input D{i}");
                Assert.That(mux.GetOutput("Y_N"), Is.False, $"Failed for input D{i}");
            }
        }

        [Test]
        public void Multiplexer74HC153_Disabled_OutputsZero()
        {
            var mux = new Multiplexer74HC153();
            mux.SetInput("E_N1", false);
            mux.SetInput("E_N2", false);
            mux.Update();

            Assert.That(mux.GetOutput("Y1"), Is.False);
            Assert.That(mux.GetOutput("Y2"), Is.False);
        }

        [Test]
        public void Multiplexer74HC153_SelectsCorrectInput_Mux1()
        {
            var mux = new Multiplexer74HC153();
            mux.SetInput("D10", true);
            mux.SetInput("D11", false);
            mux.SetInput("D12", false);
            mux.SetInput("D13", false);
            mux.SetInput("E_N1", true);
            mux.SetInput("S0", false);
            mux.SetInput("S1", false);
            mux.Update();

            Assert.That(mux.GetOutput("Y1"), Is.True);
        }

        [Test]
        public void Multiplexer74HC153_SelectsCorrectInput_Mux2()
        {
            var mux = new Multiplexer74HC153();
            mux.SetInput("D20", false);
            mux.SetInput("D21", false);
            mux.SetInput("D22", false);
            mux.SetInput("D23", true);
            mux.SetInput("E_N2", true);
            mux.SetInput("S0", true);
            mux.SetInput("S1", true);
            mux.Update();

            Assert.That(mux.GetOutput("Y2"), Is.True);
        }

        [Test]
        public void Multiplexer74HC153_IndependentSelects()
        {
            var mux = new Multiplexer74HC153();
            mux.SetInput("D10", true);
            mux.SetInput("D23", true);
            mux.SetInput("E_N1", true);
            mux.SetInput("E_N2", true);
            mux.SetInput("S0", false);
            mux.SetInput("S1", false);
            mux.Update();

            Assert.That(mux.GetOutput("Y1"), Is.True);
            Assert.That(mux.GetOutput("Y2"), Is.False);

            mux.SetInput("S0", true);
            mux.SetInput("S1", true);
            mux.Update();

            Assert.That(mux.GetOutput("Y1"), Is.False);
            Assert.That(mux.GetOutput("Y2"), Is.True);
        }

        [Test]
        public void Multiplexer74HC157_Disabled_OutputsZero()
        {
            var mux = new Multiplexer74HC157();
            mux.SetInput("E_N", false);
            mux.Update();

            for (int i = 0; i < 4; i++)
            {
                Assert.That(mux.GetOutput($"Y{i}"), Is.False);
            }
        }

        [Test]
        public void Multiplexer74HC157_SelectsA_WhenSFalse()
        {
            var mux = new Multiplexer74HC157();
            mux.SetInput("A0", true);
            mux.SetInput("B0", false);
            mux.SetInput("A1", true);
            mux.SetInput("B1", false);
            mux.SetInput("A2", true);
            mux.SetInput("B2", false);
            mux.SetInput("A3", true);
            mux.SetInput("B3", false);
            mux.SetInput("S", false);
            mux.Update();

            for (int i = 0; i < 4; i++)
            {
                Assert.That(mux.GetOutput($"Y{i}"), Is.True);
            }
        }

        [Test]
        public void Multiplexer74HC157_SelectsB_WhenSTrue()
        {
            var mux = new Multiplexer74HC157();
            mux.SetInput("A0", false);
            mux.SetInput("B0", true);
            mux.SetInput("A1", false);
            mux.SetInput("B1", true);
            mux.SetInput("A2", false);
            mux.SetInput("B2", true);
            mux.SetInput("A3", false);
            mux.SetInput("B3", true);
            mux.SetInput("S", true);
            mux.Update();

            for (int i = 0; i < 4; i++)
            {
                Assert.That(mux.GetOutput($"Y{i}"), Is.True);
            }
        }
    }
}
