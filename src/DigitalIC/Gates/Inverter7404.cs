namespace DigitalIC.Gates
{
    /// <summary>
    /// 7404 Hex Inverter (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class Inverter7404 : DigitalIC
    {
        public Inverter7404() : base("7404", ICFamily.TTL, 10.0)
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
