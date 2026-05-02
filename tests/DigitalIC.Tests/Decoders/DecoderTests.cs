using NUnit.Framework;
using DigitalIC.Decoders;

namespace DigitalIC.Tests.Decoders
{
    [TestFixture]
    public class DecoderTests
    {
        [Test]
        public void Decoder74HC138_Disabled_AllOutputsHigh()
        {
            var decoder = new Decoder74HC138();
            decoder.SetInput("G1", false);
            decoder.Update();

            for (int i = 0; i < 8; i++)
            {
                Assert.That(decoder.GetOutput($"Y{i}"), Is.True);
            }
        }

        [Test]
        public void Decoder74HC138_Enabled_SelectsCorrectOutput()
        {
            var decoder = new Decoder74HC138();
            decoder.SetInput("G1", true);
            decoder.SetInput("G2A", false);
            decoder.SetInput("G2B", false);
            decoder.SetInput("A", true);
            decoder.SetInput("B", false);
            decoder.SetInput("C", false);
            decoder.Update();

            Assert.That(decoder.GetOutput("Y1"), Is.False);
            for (int i = 0; i < 8; i++)
            {
                if (i != 1)
                {
                    Assert.That(decoder.GetOutput($"Y{i}"), Is.True);
                }
            }
        }

        [Test]
        public void Decoder74HC138_AllOutputsTest()
        {
            var decoder = new Decoder74HC138();
            decoder.SetInput("G1", true);
            decoder.SetInput("G2A", false);
            decoder.SetInput("G2B", false);

            for (int i = 0; i < 8; i++)
            {
                decoder.SetInput("A", (i & 1) != 0);
                decoder.SetInput("B", (i & 2) != 0);
                decoder.SetInput("C", (i & 4) != 0);
                decoder.Update();

                Assert.That(decoder.GetOutput($"Y{i}"), Is.False, $"Failed for output Y{i}");
                for (int j = 0; j < 8; j++)
                {
                    if (j != i)
                    {
                        Assert.That(decoder.GetOutput($"Y{j}"), Is.True, $"Failed for output Y{j} when Y{i} should be low");
                    }
                }
            }
        }

        [Test]
        public void Decoder74HC139_Disabled_AllOutputsHigh()
        {
            var decoder = new Decoder74HC139();
            decoder.SetInput("E_N1", true);
            decoder.SetInput("E_N2", true);
            decoder.Update();

            for (int i = 0; i < 4; i++)
            {
                Assert.That(decoder.GetOutput($"Y1{i}"), Is.True);
                Assert.That(decoder.GetOutput($"Y2{i}"), Is.True);
            }
        }

        [Test]
        public void Decoder74HC139_Enabled_SelectsCorrectOutput_Mux1()
        {
            var decoder = new Decoder74HC139();
            decoder.SetInput("E_N1", false);
            decoder.SetInput("A1", true);
            decoder.SetInput("B1", false);
            decoder.Update();

            Assert.That(decoder.GetOutput("Y11"), Is.False);
            for (int i = 0; i < 4; i++)
            {
                if (i != 1)
                {
                    Assert.That(decoder.GetOutput($"Y1{i}"), Is.True);
                }
            }
        }

        [Test]
        public void Decoder74HC139_IndependentEnables()
        {
            var decoder = new Decoder74HC139();
            decoder.SetInput("E_N1", false);
            decoder.SetInput("E_N2", true);
            decoder.SetInput("A1", true);
            decoder.SetInput("B1", false);
            decoder.SetInput("A2", true);
            decoder.SetInput("B2", true);
            decoder.Update();

            Assert.That(decoder.GetOutput("Y11"), Is.False);
            Assert.That(decoder.GetOutput("Y23"), Is.True);

            decoder.SetInput("E_N2", false);
            decoder.Update();

            Assert.That(decoder.GetOutput("Y23"), Is.False);
        }

        [Test]
        public void Decoder74HC154_Disabled_AllOutputsHigh()
        {
            var decoder = new Decoder74HC154();
            decoder.SetInput("E1_N", true);
            decoder.Update();

            for (int i = 0; i < 16; i++)
            {
                Assert.That(decoder.GetOutput($"Y{i}"), Is.True);
            }
        }

        [Test]
        public void Decoder74HC154_Enabled_SelectsCorrectOutput()
        {
            var decoder = new Decoder74HC154();
            decoder.SetInput("E1_N", false);
            decoder.SetInput("E2_N", false);
            decoder.SetInput("A", true);
            decoder.SetInput("B", false);
            decoder.SetInput("C", false);
            decoder.SetInput("D", false);
            decoder.Update();

            Assert.That(decoder.GetOutput("Y1"), Is.False);
            for (int i = 0; i < 16; i++)
            {
                if (i != 1)
                {
                    Assert.That(decoder.GetOutput($"Y{i}"), Is.True);
                }
            }
        }

        [Test]
        public void Decoder74HC154_AllOutputsTest()
        {
            var decoder = new Decoder74HC154();
            decoder.SetInput("E1_N", false);
            decoder.SetInput("E2_N", false);

            for (int i = 0; i < 16; i++)
            {
                decoder.SetInput("A", (i & 1) != 0);
                decoder.SetInput("B", (i & 2) != 0);
                decoder.SetInput("C", (i & 4) != 0);
                decoder.SetInput("D", (i & 8) != 0);
                decoder.Update();

                Assert.That(decoder.GetOutput($"Y{i}"), Is.False, $"Failed for output Y{i}");
                for (int j = 0; j < 16; j++)
                {
                    if (j != i)
                    {
                        Assert.That(decoder.GetOutput($"Y{j}"), Is.True, $"Failed for output Y{j} when Y{i} should be low");
                    }
                }
            }
        }
    }
}
