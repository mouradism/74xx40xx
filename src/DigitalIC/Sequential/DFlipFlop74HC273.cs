using System;
using DigitalIC;

namespace DigitalIC.Sequential
{
    /// <summary>
    /// 74HC273 Octal D Flip-Flop with Clear
    /// 8 D flip-flops with common clock and asynchronous clear
    /// </summary>
    public class DFlipFlop74HC273 : DigitalIC
    {
        private bool _lastClock;
        private bool[] _q;

        public DFlipFlop74HC273() : base("74HC273", ICFamily.CMOS, 20.0)
        {
            // 8 D inputs
            for (int i = 0; i < 8; i++)
            {
                _inputs[$"D{i}"] = false;
            }

            // Common clock and clear
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;  // Active low clear

            // 8 Q outputs
            for (int i = 0; i < 8; i++)
            {
                _outputs[$"Q{i}"] = false;
            }

            _lastClock = false;
            _q = new bool[8];
        }

        public override void Update()
        {
            // Asynchronous clear (highest priority)
            if (!_inputs["CLR_N"])
            {
                for (int i = 0; i < 8; i++)
                {
                    _q[i] = false;
                }
            }
            // Positive edge-triggered D input
            else if (_inputs["CLK"] && !_lastClock)
            {
                for (int i = 0; i < 8; i++)
                {
                    _q[i] = _inputs[$"D{i}"];
                }
            }

            // Update outputs
            for (int i = 0; i < 8; i++)
            {
                _outputs[$"Q{i}"] = _q[i];
            }

            _lastClock = _inputs["CLK"];
        }

        public override void Reset()
        {
            for (int i = 0; i < 8; i++)
            {
                _inputs[$"D{i}"] = false;
                _outputs[$"Q{i}"] = false;
                _q[i] = false;
            }
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;
            _lastClock = false;
        }

        public override DigitalICState GetState()
        {
            var state = base.GetState();
            state.InternalState["Q"] = _q;
            state.InternalState["LastClock"] = _lastClock;
            return state;
        }
    }
}
