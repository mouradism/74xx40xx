using NUnit.Framework;
using DigitalIC.Counters;

namespace DigitalIC.Tests.Counters
{
    [TestFixture]
    public class CounterTests
    {
        [Test]
        public void Counter74HC161_InitialState_IsZero()
        {
            var counter = new Counter74HC161();
            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0));
            Assert.That(counter.GetOutput("Q0"), Is.False);
            Assert.That(counter.GetOutput("TC"), Is.False);
        }

        [Test]
        public void Counter74HC161_CountSequence_Works()
        {
            var counter = new Counter74HC161();
            counter.SetInput("CEP", true);
            counter.SetInput("CET", true);

            for (int i = 0; i < 16; i++)
            {
                var state = counter.GetState();
                Assert.That(state.InternalState["count"], Is.EqualTo(i));

                counter.SetInput("CLK", false);
                counter.Update();
                counter.SetInput("CLK", true);
                counter.Update();
            }
        }

        [Test]
        public void Counter74HC161_AsynchronousClear_WorksImmediately()
        {
            var counter = new Counter74HC161();
            counter.SetInput("CEP", true);
            counter.SetInput("CET", true);
            
            // Count to 3
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();

            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(3));

            // Asynchronous clear (no clock needed)
            counter.SetInput("CLR_N", false);
            counter.Update();

            state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0));
        }

        [Test]
        public void Counter74HC161_ParallelLoad_LoadsData()
        {
            var counter = new Counter74HC161();
            counter.SetInput("D0", true);
            counter.SetInput("D1", false);
            counter.SetInput("D2", true);
            counter.SetInput("D3", true);
            counter.SetInput("LOAD_N", false);
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();

            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0b1101));
        }

        [Test]
        public void Counter74HC161_TerminalCount_ActivatesAt15()
        {
            var counter = new Counter74HC161();
            counter.SetInput("CEP", true);
            counter.SetInput("CET", true);

            // Count to 15
            for (int i = 0; i < 15; i++)
            {
                counter.SetInput("CLK", false);
                counter.Update();
                counter.SetInput("CLK", true);
                counter.Update();
            }

            counter.Update();
            Assert.That(counter.GetOutput("TC"), Is.True);
        }

        [Test]
        public void Counter74HC163_InitialState_IsZero()
        {
            var counter = new Counter74HC163();
            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0));
            Assert.That(counter.GetOutput("Q0"), Is.False);
            Assert.That(counter.GetOutput("TC"), Is.False);
        }

        [Test]
        public void Counter74HC163_SynchronousClear_WorksOnClockEdge()
        {
            var counter = new Counter74HC163();
            counter.SetInput("CEP", true);
            counter.SetInput("CET", true);
            
            // Count to 3
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();

            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(3));

            // Synchronous clear (needs clock)
            counter.SetInput("CLR_N", false);
            counter.Update();
            state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(3)); // Still 3

            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();
            state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0)); // Now cleared
        }
    }
}
