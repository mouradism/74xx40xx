using System;
using DigitalIC;

namespace DigitalIC.Multiplexers
{
    /// <summary>
    /// 74HC151 8:1 Data Selector/Multiplexer
    /// 8 data inputs, 3 select inputs, enable input
    /// Outputs Y (selected) and Y_N (complementary)
    /// </summary>
    public class Multiplexer74HC151 : DigitalIC
    {
        public Multiplexer74HC151() : base("74HC151", ICFamily.CMOS, 20.0)
        {
            // 8 data inputs
            for (int i = 0; i < 8; i++)
            {
                _inputs[$"D{i}"] = false;
            }

            // 3 select inputs
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["S2"] = false;

            // Enable input (active low)
            _inputs["E_N"] = true;

            // Outputs
            _outputs["Y"] = false;
            _outputs["Y_N"] = true;
        }

        public override void Update()
        {
            // If disabled, Y=0, Y_N=1
            if (!_inputs["E_N"])
            {
                _outputs["Y"] = false;
                _outputs["Y_N"] = true;
                return;
            }

            // Calculate select index
            int selectIndex = 0;
            if (_inputs["S0"]) selectIndex |= 1;
            if (_inputs["S1"]) selectIndex |= 2;
            if (_inputs["S2"]) selectIndex |= 4;

            // Select data input
            bool selectedInput = _inputs[$"D{selectIndex}"];
            _outputs["Y"] = selectedInput;
            _outputs["Y_N"] = !selectedInput;
        }

        public override void Reset()
        {
            for (int i = 0; i < 8; i++)
            {
                _inputs[$"D{i}"] = false;
            }
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["S2"] = false;
            _inputs["E_N"] = true;
            _outputs["Y"] = false;
            _outputs["Y_N"] = true;
        }
    }
}
