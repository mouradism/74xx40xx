using NUnit.Framework;
using DigitalIC.Sequential;

namespace DigitalIC.Tests.Sequential
{
    [TestFixture]
    public class SequentialLogicTests
    {
        [Test]
        public void DFlipFlop74HC74_InitialState_IsZero()
        {
            var ff = new DFlipFlop74HC74();
            Assert.That(ff.GetOutput("Q1"), Is.False);
            Assert.That(ff.GetOutput("Q_N1"), Is.True);
            Assert.That(ff.GetOutput("Q2"), Is.False);
            Assert.That(ff.GetOutput("Q_N2"), Is.True);
        }

        [Test]
        public void DFlipFlop74HC74_PositiveEdgeTrigger_Works()
        {
            var ff = new DFlipFlop74HC74();
            ff.SetInput("D1", true);
            ff.SetInput("CLK1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.False);

            ff.SetInput("CLK1", true);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.True);
        }

        [Test]
        public void DFlipFlop74HC74_AsyncClear_WorksImmediately()
        {
            var ff = new DFlipFlop74HC74();
            ff.SetInput("D1", true);
            ff.SetInput("CLK1", false);
            ff.Update();
            ff.SetInput("CLK1", true);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.True);

            ff.SetInput("CLR_N1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.False);
        }

        [Test]
        public void DFlipFlop74HC74_AsyncPreset_WorksImmediately()
        {
            var ff = new DFlipFlop74HC74();
            ff.SetInput("PRE_N1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.True);
        }

        [Test]
        public void DFlipFlop74HC273_InitialStates_AreZero()
        {
            var ff = new DFlipFlop74HC273();
            for (int i = 0; i < 8; i++)
            {
                Assert.That(ff.GetOutput($"Q{i}"), Is.False);
            }
        }

        [Test]
        public void DFlipFlop74HC273_ParallelLoad_Works()
        {
            var ff = new DFlipFlop74HC273();
            for (int i = 0; i < 8; i++)
            {
                ff.SetInput($"D{i}", (i % 2) == 0);
            }
            ff.SetInput("CLK", false);
            ff.Update();
            ff.SetInput("CLK", true);
            ff.Update();

            for (int i = 0; i < 8; i++)
            {
                Assert.That(ff.GetOutput($"Q{i}"), Is.EqualTo((i % 2) == 0));
            }
        }

        [Test]
        public void JKFlipFlop74HC76_TruthTable_Works()
        {
            var ff = new JKFlipFlop74HC76();
            ff.SetInput("PRE_N1", true);
            ff.SetInput("CLR_N1", true);

            // J=0, K=0: No change
            ff.SetInput("J1", false);
            ff.SetInput("K1", false);
            ff.SetInput("CLK1", false);
            ff.Update();
            ff.SetInput("CLK1", true);
            ff.Update();
            ff.SetInput("CLK1", false);
            ff.Update();
            bool qBefore = ff.GetOutput("Q1");

            // J=1, K=0: Set
            ff.SetInput("J1", true);
            ff.SetInput("K1", false);
            ff.SetInput("CLK1", true);
            ff.Update();
            ff.SetInput("CLK1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.True);

            // J=0, K=1: Reset
            ff.SetInput("J1", false);
            ff.SetInput("K1", true);
            ff.SetInput("CLK1", true);
            ff.Update();
            ff.SetInput("CLK1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.False);

            // J=1, K=1: Toggle
            ff.SetInput("J1", true);
            ff.SetInput("K1", true);
            ff.SetInput("CLK1", true);
            ff.Update();
            ff.SetInput("CLK1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.True);
        }

        [Test]
        public void JKFlipFlop74HC76_NegativeEdgeTrigger_Works()
        {
            var ff = new JKFlipFlop74HC76();
            ff.SetInput("J1", true);
            ff.SetInput("K1", false);
            ff.SetInput("CLK1", true);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.False);

            ff.SetInput("CLK1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.True);
        }

        [Test]
        public void JKFlipFlop74HC112_TruthTable_Works()
        {
            var ff = new JKFlipFlop74HC112();
            ff.SetInput("PRE_N1", true);
            ff.SetInput("CLR_N1", true);

            // J=1, K=0: Set on negative edge
            ff.SetInput("J1", true);
            ff.SetInput("K1", false);
            ff.SetInput("CLK1", true);
            ff.Update();
            ff.SetInput("CLK1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.True);

            // J=0, K=1: Reset on negative edge
            ff.SetInput("J1", false);
            ff.SetInput("K1", true);
            ff.SetInput("CLK1", true);
            ff.Update();
            ff.SetInput("CLK1", false);
            ff.Update();
            Assert.That(ff.GetOutput("Q1"), Is.False);
        }
    }
}
