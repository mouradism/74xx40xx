using System;
using DigitalIC;

namespace DigitalIC.Sequential
{
    /// <summary>
    /// 74HC74 Dual D Flip-Flop with Preset and Clear
    /// Positive edge-triggered D flip-flop with asynchronous preset and clear
    /// </summary>
    public class DFlipFlop74HC74 : DigitalIC
    {
        private bool _lastClock1;
        private bool _lastClock2;
        private bool _q1;
        private bool _q2;

        public DFlipFlop74HC74() : base("74HC74", ICFamily.CMOS, 20.0)
        {
            // Flip-Flop 1
            _inputs["D1"] = false;
            _inputs["CLK1"] = false;
            _inputs["PRE_N1"] = true;  // Active low preset
            _inputs["CLR_N1"] = true;  // Active low clear
            _outputs["Q1"] = false;
            _outputs["Q_N1"] = true;

            // Flip-Flop 2
            _inputs["D2"] = false;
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
            // Positive edge-triggered D input
            else if (_inputs["CLK1"] && !_lastClock1)
            {
                _q1 = _inputs["D1"];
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
            // Positive edge-triggered D input
            else if (_inputs["CLK2"] && !_lastClock2)
            {
                _q2 = _inputs["D2"];
            }

            _outputs["Q2"] = _q2;
            _outputs["Q_N2"] = !_q2;
            _lastClock2 = _inputs["CLK2"];
        }

        public override void Reset()
        {
            _inputs["D1"] = false;
            _inputs["CLK1"] = false;
            _inputs["PRE_N1"] = true;
            _inputs["CLR_N1"] = true;
            _inputs["D2"] = false;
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
