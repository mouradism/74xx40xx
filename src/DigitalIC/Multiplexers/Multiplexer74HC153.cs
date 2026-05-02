using System;
using DigitalIC;

namespace DigitalIC.Multiplexers
{
    /// <summary>
    /// 74HC153 Dual 4:1 Data Selector/Multiplexer
    /// Two independent 4:1 multiplexers with shared select inputs
    /// Each has its own enable input
    /// </summary>
    public class Multiplexer74HC153 : DigitalIC
    {
        public Multiplexer74HC153() : base("74HC153", ICFamily.CMOS, 20.0)
        {
            // Multiplexer 1 inputs
            _inputs["D10"] = false;
            _inputs["D11"] = false;
            _inputs["D12"] = false;
            _inputs["D13"] = false;
            _inputs["E_N1"] = true;  // Enable 1 (active low)
            _outputs["Y1"] = false;

            // Multiplexer 2 inputs
            _inputs["D20"] = false;
            _inputs["D21"] = false;
            _inputs["D22"] = false;
            _inputs["D23"] = false;
            _inputs["E_N2"] = true;  // Enable 2 (active low)
            _outputs["Y2"] = false;

            // Shared select inputs
            _inputs["S0"] = false;
            _inputs["S1"] = false;
        }

        public override void Update()
        {
            // Calculate select index (shared)
            int selectIndex = 0;
            if (_inputs["S0"]) selectIndex |= 1;
            if (_inputs["S1"]) selectIndex |= 2;

            // Multiplexer 1
            if (!_inputs["E_N1"])
            {
                _outputs["Y1"] = false;
            }
            else
            {
                _outputs["Y1"] = selectIndex switch
                {
                    0 => _inputs["D10"],
                    1 => _inputs["D11"],
                    2 => _inputs["D12"],
                    3 => _inputs["D13"],
                    _ => false
                };
            }

            // Multiplexer 2
            if (!_inputs["E_N2"])
            {
                _outputs["Y2"] = false;
            }
            else
            {
                _outputs["Y2"] = selectIndex switch
                {
                    0 => _inputs["D20"],
                    1 => _inputs["D21"],
                    2 => _inputs["D22"],
                    3 => _inputs["D23"],
                    _ => false
                };
            }
        }

        public override void Reset()
        {
            _inputs["D10"] = false;
            _inputs["D11"] = false;
            _inputs["D12"] = false;
            _inputs["D13"] = false;
            _inputs["E_N1"] = true;
            _inputs["D20"] = false;
            _inputs["D21"] = false;
            _inputs["D22"] = false;
            _inputs["D23"] = false;
            _inputs["E_N2"] = true;
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _outputs["Y1"] = false;
            _outputs["Y2"] = false;
        }
    }
}
