namespace DigitalIC.Adders
{
    /// <summary>
    /// 74HC283 4-bit Binary Full Adder with Fast Carry Look-Ahead
    /// Propagation delay: ~20ns
    /// </summary>
    public class Adder74HC283 : DigitalIC
    {
        public Adder74HC283() : base("74HC283", ICFamily.CMOS, 20.0)
        {
            // Initialize inputs
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
            }
            _inputs["C0"] = false; // Carry in

            // Initialize outputs
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"S{i}"] = false;
            }
            _outputs["C4"] = false; // Carry out
        }

        public override void Update()
        {
            // Get input values
            int a = 0;
            int b = 0;
            for (int i = 0; i < 4; i++)
            {
                if (_inputs[$"A{i}"]) a |= (1 << i);
                if (_inputs[$"B{i}"]) b |= (1 << i);
            }
            bool cin = _inputs["C0"];

            // Perform addition
            int sum = a + b + (cin ? 1 : 0);

            // Set outputs
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"S{i}"] = (sum & (1 << i)) != 0;
            }
            _outputs["C4"] = sum > 15; // Carry out if result exceeds 4 bits
        }

        public override void Reset()
        {
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"S{i}"] = false;
            }
            _inputs["C0"] = false;
            _outputs["C4"] = false;
        }
    }
}
