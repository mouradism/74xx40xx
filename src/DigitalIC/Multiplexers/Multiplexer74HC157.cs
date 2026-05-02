using System;
using DigitalIC;

namespace DigitalIC.Multiplexers
{
    /// <summary>
    /// 74HC157 Quad 2:1 Data Selector/Multiplexer
    /// Four independent 2:1 multiplexers with shared select and enable
    /// </summary>
    public class Multiplexer74HC157 : DigitalIC
    {
        public Multiplexer74HC157() : base("74HC157", ICFamily.CMOS, 15.0)
        {
            // 4 pairs of data inputs
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"A{i}"] = false;  // Input 0
                _inputs[$"B{i}"] = false;  // Input 1
                _outputs[$"Y{i}"] = false;
            }

            // Shared control inputs
            _inputs["S"] = false;   // Select (0=A, 1=B)
            _inputs["E_N"] = true;  // Enable (active low)
        }

        public override void Update()
        {
            // If disabled, all outputs are 0
            if (!_inputs["E_N"])
            {
                for (int i = 0; i < 4; i++)
                {
                    _outputs[$"Y{i}"] = false;
                }
                return;
            }

            // Select A or B based on select input
            bool selectB = _inputs["S"];
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"Y{i}"] = selectB ? _inputs[$"B{i}"] : _inputs[$"A{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
            _inputs["S"] = false;
            _inputs["E_N"] = true;
        }
    }
}
