namespace DigitalIC.Gates
{
    /// <summary>
    /// 7420 Dual 4-Input NAND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class NANDGate7420 : DigitalIC
    {
        public NANDGate7420() : base("7420", ICFamily.TTL, 15.0)
        {
            for (int i = 1; i <= 2; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _inputs[$"D{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 2; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] && _inputs[$"B{i}"] && 
                                     _inputs[$"C{i}"] && _inputs[$"D{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 2; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _inputs[$"D{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
