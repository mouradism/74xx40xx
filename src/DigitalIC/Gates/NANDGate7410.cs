namespace DigitalIC.Gates
{
    /// <summary>
    /// 7410 Triple 3-Input NAND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class NANDGate7410 : DigitalIC
    {
        public NANDGate7410() : base("7410", ICFamily.TTL, 15.0)
        {
            for (int i = 1; i <= 3; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 3; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] && _inputs[$"B{i}"] && _inputs[$"C{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 3; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
