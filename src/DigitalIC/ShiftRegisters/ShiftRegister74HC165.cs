using System;
using DigitalIC;

namespace DigitalIC.ShiftRegisters
{
    /// <summary>
    /// 74HC165 8-bit Parallel-In, Serial-Out Shift Register
    /// Parallel load or serial shift mode
    /// Clock on positive edge, asynchronous clear
    /// </summary>
    public class ShiftRegister74HC165 : DigitalIC
    {
        private bool _lastClock;
        private bool[] _shiftRegister;
        private bool _lastShiftLoad;

        public ShiftRegister74HC165() : base("74HC165", ICFamily.CMOS, 25.0)
        {
            // 8 parallel inputs
            for (int i = 0; i < 8; i++)
            {
                _inputs[$"D{i}"] = false;
            }

            // Control inputs
            _inputs["SER"] = false;      // Serial input
            _inputs["CLK"] = false;      // Clock
            _inputs["CLK_INH"] = false;  // Clock inhibit
            _inputs["SHIFT_N"] = true;   // Shift/Load (1=shift, 0=load)

            // Serial output
            _outputs["Q7"] = false;
            _outputs["Q7_N"] = true;     // Complementary output

            _lastClock = false;
            _lastShiftLoad = true;
            _shiftRegister = new bool[8];
        }

        public override void Update()
        {
            // Check for load operation (SHIFT_N goes from 1 to 0)
            bool currentShiftLoad = _inputs["SHIFT_N"];
            if (_lastShiftLoad && !currentShiftLoad)
            {
                // Load parallel inputs
                for (int i = 0; i < 8; i++)
                {
                    _shiftRegister[i] = _inputs[$"D{i}"];
                }
            }
            // Check for shift operation (positive clock edge when not inhibited and in shift mode)
            else if (_inputs["SHIFT_N"] && !_inputs["CLK_INH"] && _inputs["CLK"] && !_lastClock)
            {
                // Shift right: Q7 <- Q6 <- Q5 <- Q4 <- Q3 <- Q2 <- Q1 <- Q0 <- Serial Input
                for (int i = 7; i > 0; i--)
                {
                    _shiftRegister[i] = _shiftRegister[i - 1];
                }
                _shiftRegister[0] = _inputs["SER"];
            }

            // Update outputs
            _outputs["Q7"] = _shiftRegister[7];
            _outputs["Q7_N"] = !_shiftRegister[7];

            _lastClock = _inputs["CLK"];
            _lastShiftLoad = currentShiftLoad;
        }

        public override void Reset()
        {
            for (int i = 0; i < 8; i++)
            {
                _inputs[$"D{i}"] = false;
                _shiftRegister[i] = false;
            }
            _inputs["SER"] = false;
            _inputs["CLK"] = false;
            _inputs["CLK_INH"] = false;
            _inputs["SHIFT_N"] = true;
            _outputs["Q7"] = false;
            _outputs["Q7_N"] = true;
            _lastClock = false;
            _lastShiftLoad = true;
        }

        public override DigitalICState GetState()
        {
            var state = base.GetState();
            state.InternalState["ShiftRegister"] = _shiftRegister;
            state.InternalState["LastClock"] = _lastClock;
            state.InternalState["LastShiftLoad"] = _lastShiftLoad;
            return state;
        }
    }
}
