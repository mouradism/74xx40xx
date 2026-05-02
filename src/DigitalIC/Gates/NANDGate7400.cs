namespace DigitalIC.Gates
{
    /// <summary>
    /// 7400 Quad 2-Input NAND Gate (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class NANDGate7400 : DigitalIC
    {
        public NANDGate7400() : base("7400", ICFamily.TTL, 10.0)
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
