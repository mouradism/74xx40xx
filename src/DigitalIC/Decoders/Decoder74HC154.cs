using System;
using DigitalIC;

namespace DigitalIC.Decoders
{
    /// <summary>
    /// 74HC154 4-to-16 Line Decoder
    /// 4 binary inputs select one of 16 outputs (active low)
    /// 2 enable inputs (both active low)
    /// </summary>
    public class Decoder74HC154 : DigitalIC
    {
        public Decoder74HC154() : base("74HC154", ICFamily.CMOS, 25.0)
        {
            // 4 binary inputs
            _inputs["A"] = false;
            _inputs["B"] = false;
            _inputs["C"] = false;
            _inputs["D"] = false;

            // 2 enable inputs (both active low)
            _inputs["E1_N"] = true;
            _inputs["E2_N"] = true;

            // 16 outputs (active low)
            for (int i = 0; i < 16; i++)
            {
                _outputs[$"Y{i}"] = true;
            }
        }

        public override void Update()
        {
            // Check if enabled: both enables must be LOW
            bool enabled = !_inputs["E1_N"] && !_inputs["E2_N"];

            // Calculate select index
            int selectIndex = 0;
            if (_inputs["A"]) selectIndex |= 1;
            if (_inputs["B"]) selectIndex |= 2;
            if (_inputs["C"]) selectIndex |= 4;
            if (_inputs["D"]) selectIndex |= 8;

            // Update outputs
            for (int i = 0; i < 16; i++)
            {
                if (enabled)
                {
                    // Selected output is LOW, others are HIGH
                    _outputs[$"Y{i}"] = (i != selectIndex);
                }
                else
                {
                    // All outputs are HIGH when disabled
                    _outputs[$"Y{i}"] = true;
                }
            }
        }

        public override void Reset()
        {
            _inputs["A"] = false;
            _inputs["B"] = false;
            _inputs["C"] = false;
            _inputs["D"] = false;
            _inputs["E1_N"] = true;
            _inputs["E2_N"] = true;
            for (int i = 0; i < 16; i++)
            {
                _outputs[$"Y{i}"] = true;
            }
        }
    }
}
