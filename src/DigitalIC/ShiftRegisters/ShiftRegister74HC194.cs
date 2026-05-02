using System;
using DigitalIC;

namespace DigitalIC.ShiftRegisters
{
    /// <summary>
    /// 74HC194 4-bit Universal Shift Register
    /// Can shift left, shift right, parallel load, or hold
    /// Mode select (S0, S1) determines operation
    /// </summary>
    public class ShiftRegister74HC194 : DigitalIC
    {
        private bool _lastClock;
        private bool[] _shiftRegister;

        public ShiftRegister74HC194() : base("74HC194", ICFamily.CMOS, 25.0)
        {
            // 4 parallel inputs/outputs
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"D{i}"] = false;
                _outputs[$"Q{i}"] = false;
            }

            // Serial inputs
            _inputs["SR"] = false;  // Serial right input
            _inputs["SL"] = false;  // Serial left input

            // Control inputs
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;  // Active low clear

            _lastClock = false;
            _shiftRegister = new bool[4];
        }

        public override void Update()
        {
            // Asynchronous clear (highest priority)
            if (!_inputs["CLR_N"])
            {
                for (int i = 0; i < 4; i++)
                {
                    _shiftRegister[i] = false;
                }
            }
            // Positive edge-triggered operation
            else if (_inputs["CLK"] && !_lastClock)
            {
                bool s0 = _inputs["S0"];
                bool s1 = _inputs["S1"];

                // Mode selection
                if (!s0 && !s1)
                {
                    // Hold - no change
                }
                else if (!s0 && s1)
                {
                    // Shift left: Q0 <- SL <- Q3 <- Q2 <- Q1
                    _shiftRegister[0] = _shiftRegister[1];
                    _shiftRegister[1] = _shiftRegister[2];
                    _shiftRegister[2] = _shiftRegister[3];
                    _shiftRegister[3] = _inputs["SL"];
                }
                else if (s0 && !s1)
                {
                    // Shift right: Q3 <- SR <- Q0 <- Q1 <- Q2
                    _shiftRegister[3] = _shiftRegister[2];
                    _shiftRegister[2] = _shiftRegister[1];
                    _shiftRegister[1] = _shiftRegister[0];
                    _shiftRegister[0] = _inputs["SR"];
                }
                else if (s0 && s1)
                {
                    // Parallel load
                    for (int i = 0; i < 4; i++)
                    {
                        _shiftRegister[i] = _inputs[$"D{i}"];
                    }
                }
            }

            // Update outputs
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"Q{i}"] = _shiftRegister[i];
            }

            _lastClock = _inputs["CLK"];
        }

        public override void Reset()
        {
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"D{i}"] = false;
                _outputs[$"Q{i}"] = false;
                _shiftRegister[i] = false;
            }
            _inputs["SR"] = false;
            _inputs["SL"] = false;
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;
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
