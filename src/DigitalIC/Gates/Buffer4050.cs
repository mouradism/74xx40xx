namespace DigitalIC.Gates
{
    /// <summary>
    /// 4050 Hex Buffer (Non-Inverting) (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class Buffer4050 : DigitalIC
    {
        public Buffer4050() : base("4050", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 6; i++)
            {
                _inputs[$"A{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 6; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 6; i++)
            {
                _inputs[$"A{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
