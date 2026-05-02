namespace DigitalIC.Gates
{
    /// <summary>
    /// 7486 Quad 2-Input XOR Gate (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class XORGate7486 : DigitalIC
    {
        public XORGate7486() : base("7486", ICFamily.TTL, 10.0)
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
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] ^ _inputs[$"B{i}"];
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
