namespace DigitalIC.Adders
{
    /// <summary>
    /// Half Adder
    /// Adds two 1-bit numbers, produces Sum and Carry
    /// Propagation delay: ~10ns
    /// </summary>
    public class HalfAdder : DigitalIC
    {
        public HalfAdder() : base("HalfAdder", ICFamily.CMOS, 10.0)
        {
            _inputs["A"] = false;
            _inputs["B"] = false;
            _outputs["Sum"] = false;
            _outputs["Carry"] = false;
        }

        public override void Update()
        {
            _outputs["Sum"] = _inputs["A"] ^ _inputs["B"];
            _outputs["Carry"] = _inputs["A"] && _inputs["B"];
        }

        public override void Reset()
        {
            _inputs["A"] = false;
            _inputs["B"] = false;
            _outputs["Sum"] = false;
            _outputs["Carry"] = false;
        }
    }
}
