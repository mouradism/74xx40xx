namespace DigitalIC.Gates
{
    /// <summary>
    /// 7407 Hex Buffer (Non-Inverting) (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class Buffer7407 : DigitalIC
    {
        public Buffer7407() : base("7407", ICFamily.TTL, 10.0)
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
