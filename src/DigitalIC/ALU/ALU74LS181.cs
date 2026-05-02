namespace DigitalIC.ALU
{
    /// <summary>
    /// 74LS181 4-bit Arithmetic Logic Unit
    /// Propagation delay: ~20ns
    /// </summary>
    public class ALU74LS181 : DigitalIC
    {
        public ALU74LS181() : base("74LS181", ICFamily.TTL, 20.0)
        {
            // Initialize inputs
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
            }
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["S2"] = false;
            _inputs["S3"] = false;
            _inputs["M"] = false;      // Mode: 0=arithmetic, 1=logic
            _inputs["Cn"] = false;     // Carry in
            _inputs["OE"] = false;     // Output enable (active low)

            // Initialize outputs
            for (int i = 0; i < 4; i++)
            {
                _outputs[$"F{i}"] = false;
            }
            _outputs["Cn4"] = false;   // Carry out
            _outputs["A_EQ_B"] = false; // A equals B
            _outputs["P"] = false;     // Carry propagate
            _outputs["G"] = false;     // Carry generate
        }

        private int GetAValue()
        {
            int value = 0;
            for (int i = 0; i < 4; i++)
            {
                if (_inputs[$"A{i}"]) value |= (1 << i);
            }
            return value;
        }

        private int GetBValue()
        {
            int value = 0;
            for (int i = 0; i < 4; i++)
            {
                if (_inputs[$"B{i}"]) value |= (1 << i);
            }
            return value;
        }

        private (int result, bool carryOut) ArithmeticOperation(int a, int b, int s, bool cn)
        {
            int result = 0;
            bool carryOut = false;

            switch (s)
            {
                case 0b0000: result = a; break;
                case 0b0001: result = a + b; carryOut = (a + b) > 15; break;
                case 0b0010: result = a + (b ^ 0xF); break;
                case 0b0011: result = 0xF; break;
                case 0b0100: result = a + (a | b); break;
                case 0b0101: result = a + b; break;
                case 0b0110: result = a - b - 1; break;
                case 0b0111: result = a | b; break;
                case 0b1000: result = a + (a & b); break;
                case 0b1001: result = a + b; break;
                case 0b1010: result = a + (b ^ 0xF) + (a & b); break;
                case 0b1011: result = a | b; break;
                case 0b1100: result = a; break;
                case 0b1101: result = a + (a & b); break;
                case 0b1110: result = a + b; break;
                case 0b1111: result = a; break;
                default: result = 0; break;
            }

            result = result & 0xF;
            return (result, carryOut);
        }

        private int LogicOperation(int a, int b, int s)
        {
            switch (s)
            {
                case 0b0000: return (~a) & 0xF;
                case 0b0001: return ~(a | b) & 0xF;
                case 0b0010: return (~a) & b & 0xF;
                case 0b0011: return 0;
                case 0b0100: return ~(a & b) & 0xF;
                case 0b0101: return (~b) & 0xF;
                case 0b0110: return a ^ b;
                case 0b0111: return (a & (~b)) & 0xF;
                case 0b1000: return (~a) | b & 0xF;
                case 0b1001: return ~(a ^ b) & 0xF;
                case 0b1010: return b;
                case 0b1011: return (a | b) & 0xF;
                case 0b1100: return (~a) & 0xF;
                case 0b1101: return (a | (~b)) & 0xF;
                case 0b1110: return a | b;
                case 0b1111: return a;
                default: return 0;
            }
        }

        public override void Update()
        {
            if (_inputs["OE"])
            {
                return;
            }

            int a = GetAValue();
            int b = GetBValue();
            int s = 0;
            if (_inputs["S0"]) s |= 1;
            if (_inputs["S1"]) s |= 2;
            if (_inputs["S2"]) s |= 4;
            if (_inputs["S3"]) s |= 8;

            int result;
            bool carryOut;

            if (!_inputs["M"])
            {
                (result, carryOut) = ArithmeticOperation(a, b, s, _inputs["Cn"]);
                _outputs["Cn4"] = carryOut;
            }
            else
            {
                result = LogicOperation(a, b, s);
                _outputs["Cn4"] = false;
            }

            for (int i = 0; i < 4; i++)
            {
                _outputs[$"F{i}"] = (result & (1 << i)) != 0;
            }

            _outputs["A_EQ_B"] = a == b;
            _outputs["P"] = result != 0;
            _outputs["G"] = result == 0;
        }

        public override void Reset()
        {
            for (int i = 0; i < 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"F{i}"] = false;
            }
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["S2"] = false;
            _inputs["S3"] = false;
            _inputs["M"] = false;
            _inputs["Cn"] = false;
            _inputs["OE"] = false;
            _outputs["Cn4"] = false;
            _outputs["A_EQ_B"] = false;
            _outputs["P"] = false;
            _outputs["G"] = false;
        }
    }
}
