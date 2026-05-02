using System;
using DigitalIC;

namespace DigitalIC.ShiftRegisters
{
    /// <summary>
    /// 74HC164 8-bit Serial-In, Parallel-Out Shift Register
    /// Serial data enters through A and B inputs (ANDed together)
    /// Clock on positive edge, asynchronous clear
    /// </summary>
    public class ShiftRegister74HC164 : DigitalIC
    {
        private bool _lastClock;
        private bool[] _shiftRegister;

        public ShiftRegister74HC164() : base("74HC164", ICFamily.CMOS, 25.0)
        {
            // Serial inputs (ANDed together)
            _inputs["A"] = false;
            _inputs["B"] = false;

            // Control inputs
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;  // Active low clear

            // 8 parallel outputs
            for (int i = 0; i < 8; i++)
            {
                _outputs[$"Q{i}"] = false;
            }

            _lastClock = false;
            _shiftRegister = new bool[8];
        }

        public override void Update()
        {
            // Asynchronous clear (highest priority)
            if (!_inputs["CLR_N"])
            {
                for (int i = 0; i < 8; i++)
                {
                    _shiftRegister[i] = false;
                }
            }
            // Positive edge-triggered shift
            else if (_inputs["CLK"] && !_lastClock)
            {
                // Serial input is A AND B
                bool serialInput = _inputs["A"] && _inputs["B"];

                // Shift right: Q7 <- Q6 <- Q5 <- Q4 <- Q3 <- Q2 <- Q1 <- Q0 <- Serial Input
                for (int i = 7; i > 0; i--)
                {
                    _shiftRegister[i] = _shiftRegister[i - 1];
                }
                _shiftRegister[0] = serialInput;
            }

            // Update outputs
            for (int i = 0; i < 8; i++)
            {
                _outputs[$"Q{i}"] = _shiftRegister[i];
            }

            _lastClock = _inputs["CLK"];
        }

        public override void Reset()
        {
            _inputs["A"] = false;
            _inputs["B"] = false;
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;
            for (int i = 0; i < 8; i++)
            {
                _outputs[$"Q{i}"] = false;
                _shiftRegister[i] = false;
            }
            _lastClock = false;
        }

        public override DigitalICState GetState()
        {
            var state = base.GetState();
            state.InternalState["ShiftRegister"] = _shiftRegister;
            state.InternalState["LastClock"] = _lastClock;
            return state;
        }
    }
}
