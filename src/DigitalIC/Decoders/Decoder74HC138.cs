using System;
using DigitalIC;

namespace DigitalIC.Decoders
{
    /// <summary>
    /// 74HC138 3-to-8 Line Decoder
    /// 3 binary inputs select one of 8 outputs (active low)
    /// 3 enable inputs: G1 (active high), G2A and G2B (active low)
    /// </summary>
    public class Decoder74HC138 : DigitalIC
    {
        public Decoder74HC138() : base("74HC138", ICFamily.CMOS, 20.0)
        {
            // 3 binary inputs
            _inputs["A"] = false;
            _inputs["B"] = false;
            _inputs["C"] = false;

            // 3 enable inputs
            _inputs["G1"] = false;     // Active high
            _inputs["G2A"] = true;     // Active low
            _inputs["G2B"] = true;     // Active low

            // 8 outputs (active low)
            for (int i = 0; i < 8; i++)
            {
                _outputs[$"Y{i}"] = true;
            }
        }

        public override void Update()
        {
            // Check if enabled: G1 must be HIGH, G2A and G2B must be LOW
            bool enabled = _inputs["G1"] && !_inputs["G2A"] && !_inputs["G2B"];

            // Calculate select index
            int selectIndex = 0;
            if (_inputs["A"]) selectIndex |= 1;
            if (_inputs["B"]) selectIndex |= 2;
            if (_inputs["C"]) selectIndex |= 4;

            // Update outputs
            for (int i = 0; i < 8; i++)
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
            _inputs["G1"] = false;
            _inputs["G2A"] = true;
            _inputs["G2B"] = true;
            for (int i = 0; i < 8; i++)
            {
                _outputs[$"Y{i}"] = true;
            }
        }
    }
}
