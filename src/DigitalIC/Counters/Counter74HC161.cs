namespace DigitalIC.Counters
{
    /// <summary>
    /// 74HC161 4-bit Synchronous Binary Counter with Asynchronous Clear
    /// Propagation delay: ~20ns
    /// </summary>
    public class Counter74HC161 : DigitalIC
    {
        private int _count;
        private bool _lastClk;

        public Counter74HC161() : base("74HC161", ICFamily.CMOS, 20.0)
        {
            // Initialize inputs
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;  // Active low clear
            _inputs["LOAD_N"] = true; // Active low load
            _inputs["CEP"] = false;   // Count enable P
            _inputs["CET"] = false;   // Count enable T
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"D{i}"] = false;
            }

            // Initialize outputs
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"Q{i}"] = false;
            }
            _outputs["TC"] = false; // Terminal count

            // Initialize internal state
            _count = 0;
            _lastClk = false;
            _internalState["count"] = 0;
        }

        public override void Update()
        {
            bool clkRising = _inputs["CLK"] && !_lastClk;

            // Asynchronous clear (highest priority)
            if (!_inputs["CLR_N"])
            {
                _count = 0;
            }
            else if (clkRising)
            {
                // Synchronous operations
                if (!_inputs["LOAD_N"])
                {
                    // Parallel load
                    _count = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        if (_inputs[$"D{i}"])
                            _count |= (1 << i);
                    }
                }
                else if (_inputs["CEP"] && _inputs["CET"])
                {
                    // Count up
                    _count = (_count + 1) & 0xF;
                }
            }

            // Update outputs
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"Q{i}"] = (_count & (1 << i)) != 0;
            }

            // Terminal count (TC = 1 when count = 15 and CET = 1)
            _outputs["TC"] = (_count == 15) && _inputs["CET"];

            // Update internal state
            _internalState["count"] = _count;
            _lastClk = _inputs["CLK"];
        }

        public override void Reset()
        {
            _count = 0;
            _lastClk = false;
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;
            _inputs["LOAD_N"] = true;
            _inputs["CEP"] = false;
            _inputs["CET"] = false;
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"D{i}"] = false;
                _outputs[$"Q{i}"] = false;
            }
            _outputs["TC"] = false;
            _internalState["count"] = 0;
        }
    }
}
