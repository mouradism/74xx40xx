using System;
using DigitalIC;

namespace DigitalIC.Sequential
{
    /// <summary>
    /// 74HC112 Dual JK Flip-Flop with Preset and Clear
    /// Negative edge-triggered JK flip-flop with asynchronous preset and clear
    /// Similar to 74HC76 but with different pin configuration
    /// </summary>
    public class JKFlipFlop74HC112 : DigitalIC
    {
        private bool _lastClock1;
        private bool _lastClock2;
        private bool _q1;
        private bool _q2;

        public JKFlipFlop74HC112() : base("74HC112", ICFamily.CMOS, 20.0)
        {
            // Flip-Flop 1
            _inputs["J1"] = false;
            _inputs["K1"] = false;
            _inputs["CLK1"] = false;
            _inputs["PRE_N1"] = true;  // Active low preset
            _inputs["CLR_N1"] = true;  // Active low clear
            _outputs["Q1"] = false;
            _outputs["Q_N1"] = true;

            // Flip-Flop 2
            _inputs["J2"] = false;
            _inputs["K2"] = false;
            _inputs["CLK2"] = false;
            _inputs["PRE_N2"] = true;
            _inputs["CLR_N2"] = true;
            _outputs["Q2"] = false;
            _outputs["Q_N2"] = true;

            _lastClock1 = false;
            _lastClock2 = false;
            _q1 = false;
            _q2 = false;
        }

        public override void Update()
        {
            // Flip-Flop 1
            // Asynchronous preset (highest priority)
            if (!_inputs["PRE_N1"])
            {
                _q1 = true;
            }
            // Asynchronous clear (second priority)
            else if (!_inputs["CLR_N1"])
            {
                _q1 = false;
            }
            // Negative edge-triggered JK input
            else if (!_inputs["CLK1"] && _lastClock1)
            {
                bool j = _inputs["J1"];
                bool k = _inputs["K1"];
                
                if (j && !k)
                    _q1 = true;
                else if (!j && k)
                    _q1 = false;
                else if (j && k)
                    _q1 = !_q1;
                // else (!j && !k): no change
            }

            _outputs["Q1"] = _q1;
            _outputs["Q_N1"] = !_q1;
            _lastClock1 = _inputs["CLK1"];

            // Flip-Flop 2
            // Asynchronous preset (highest priority)
            if (!_inputs["PRE_N2"])
            {
                _q2 = true;
            }
            // Asynchronous clear (second priority)
            else if (!_inputs["CLR_N2"])
            {
                _q2 = false;
            }
            // Negative edge-triggered JK input
            else if (!_inputs["CLK2"] && _lastClock2)
            {
                bool j = _inputs["J2"];
                bool k = _inputs["K2"];
                
                if (j && !k)
                    _q2 = true;
                else if (!j && k)
                    _q2 = false;
                else if (j && k)
                    _q2 = !_q2;
                // else (!j && !k): no change
            }

            _outputs["Q2"] = _q2;
            _outputs["Q_N2"] = !_q2;
            _lastClock2 = _inputs["CLK2"];
        }

        public override void Reset()
        {
            _inputs["J1"] = false;
            _inputs["K1"] = false;
            _inputs["CLK1"] = false;
            _inputs["PRE_N1"] = true;
            _inputs["CLR_N1"] = true;
            _inputs["J2"] = false;
            _inputs["K2"] = false;
            _inputs["CLK2"] = false;
            _inputs["PRE_N2"] = true;
            _inputs["CLR_N2"] = true;
            _outputs["Q1"] = false;
            _outputs["Q_N1"] = true;
            _outputs["Q2"] = false;
            _outputs["Q_N2"] = true;
            _lastClock1 = false;
            _lastClock2 = false;
            _q1 = false;
            _q2 = false;
        }

        public override DigitalICState GetState()
        {
            var state = base.GetState();
            state.InternalState["Q1"] = _q1;
            state.InternalState["Q2"] = _q2;
            state.InternalState["LastClock1"] = _lastClock1;
            state.InternalState["LastClock2"] = _lastClock2;
            return state;
        }
    }
}
