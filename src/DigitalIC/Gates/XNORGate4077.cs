namespace DigitalIC.Gates
{
    /// <summary>
    /// 4077 Quad 2-Input XNOR Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class XNORGate4077 : DigitalIC
    {
        public XNORGate4077() : base("4077", ICFamily.CMOS, 50.0)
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
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] ^ _inputs[$"B{i}"]);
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
