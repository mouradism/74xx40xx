namespace DigitalIC.Gates
{
    /// <summary>
    /// 7411 Triple 3-Input AND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class ANDGate7411 : DigitalIC
    {
        public ANDGate7411() : base("7411", ICFamily.TTL, 15.0)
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
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] && _inputs[$"B{i}"] && _inputs[$"C{i}"];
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
