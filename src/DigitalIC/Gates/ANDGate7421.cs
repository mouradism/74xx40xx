namespace DigitalIC.Gates
{
    /// <summary>
    /// 7421 Dual 4-Input AND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class ANDGate7421 : DigitalIC
    {
        public ANDGate7421() : base("7421", ICFamily.TTL, 15.0)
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
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] && _inputs[$"B{i}"] && 
                                   _inputs[$"C{i}"] && _inputs[$"D{i}"];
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
