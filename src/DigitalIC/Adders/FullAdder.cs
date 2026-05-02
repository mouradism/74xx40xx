namespace DigitalIC.Adders
{
    /// <summary>
    /// Full Adder
    /// Adds two 1-bit numbers and a carry-in, produces Sum and Carry-out
    /// Propagation delay: ~10ns
    /// </summary>
    public class FullAdder : DigitalIC
    {
        public FullAdder() : base("FullAdder", ICFamily.CMOS, 10.0)
        {
            _inputs["A"] = false;
            _inputs["B"] = false;
            _inputs["Cin"] = false;
            _outputs["Sum"] = false;
            _outputs["Cout"] = false;
        }

        public override void Update()
        {
            _outputs["Sum"] = _inputs["A"] ^ _inputs["B"] ^ _inputs["Cin"];
            _outputs["Cout"] = (_inputs["A"] && _inputs["B"]) || 
                                (_inputs["Cin"] && (_inputs["A"] ^ _inputs["B"]));
        }

        public override void Reset()
        {
            _inputs["A"] = false;
            _inputs["B"] = false;
            _inputs["Cin"] = false;
            _outputs["Sum"] = false;
            _outputs["Cout"] = false;
        }
    }
}
