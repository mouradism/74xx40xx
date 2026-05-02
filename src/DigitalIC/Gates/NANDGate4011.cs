namespace DigitalIC.Gates
{
    /// <summary>
    /// 4011 Quad 2-Input NAND Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class NANDGate4011 : DigitalIC
    {
        public NANDGate4011() : base("4011", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] && _inputs[$"B{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
