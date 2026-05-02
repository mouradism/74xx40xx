using System;
using DigitalIC;

namespace DigitalIC.Decoders
{
    /// <summary>
    /// 74HC139 Dual 2-to-4 Line Decoder
    /// Two independent 2-to-4 decoders with active low outputs
    /// Each decoder has its own enable input (active low)
    /// </summary>
    public class Decoder74HC139 : DigitalIC
    {
        public Decoder74HC139() : base("74HC139", ICFamily.CMOS, 20.0)
        {
            // Decoder 1
            _inputs["A1"] = false;
            _inputs["B1"] = false;
            _inputs["E_N1"] = true;  // Enable 1 (active low)
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"Y1{i}"] = true;
            }

            // Decoder 2
            _inputs["A2"] = false;
            _inputs["B2"] = false;
            _inputs["E_N2"] = true;  // Enable 2 (active low)
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"Y2{i}"] = true;
            }
        }

        public override void Update()
        {
            // Decoder 1
            bool enabled1 = !_inputs["E_N1"];
            int selectIndex1 = 0;
            if (_inputs["A1"]) selectIndex1 |= 1;
            if (_inputs["B1"]) selectIndex1 |= 2;

            for (int i = 0; i < 4; i++)
            {
                if (enabled1)
                {
                    _outputs[$"Y1{i}"] = (i != selectIndex1);
                }
                else
                {
                    _outputs[$"Y1{i}"] = true;
                }
            }

            // Decoder 2
            bool enabled2 = !_inputs["E_N2"];
            int selectIndex2 = 0;
            if (_inputs["A2"]) selectIndex2 |= 1;
            if (_inputs["B2"]) selectIndex2 |= 2;

            for (int i = 0; i < 4; i++)
            {
                if (enabled2)
                {
                    _outputs[$"Y2{i}"] = (i != selectIndex2);
                }
                else
                {
                    _outputs[$"Y2{i}"] = true;
                }
            }
        }

        public override void Reset()
        {
            _inputs["A1"] = false;
            _inputs["B1"] = false;
            _inputs["E_N1"] = true;
            _inputs["A2"] = false;
            _inputs["B2"] = false;
            _inputs["E_N2"] = true;
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"Y1{i}"] = true;
                _outputs[$"Y2{i}"] = true;
            }
        }
    }
}
