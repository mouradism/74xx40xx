namespace DigitalIC.Gates
{
    /// <summary>
    /// 4049 Hex Inverter Buffer (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class Inverter4049 : DigitalIC
    {
        public Inverter4049() : base("4049", ICFamily.CMOS, 50.0)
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
                _outputs[$"Y{i}"] = !_inputs[$"A{i}"];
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
