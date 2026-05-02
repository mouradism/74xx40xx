using System.Collections.Generic;

namespace DigitalIC
{
    /// <summary>
    /// Snapshot of digital IC state for testing/debugging
    /// </summary>
    public class DigitalICState
    {
        public string Name { get; set; }
        public Dictionary<string, bool> Inputs { get; set; }
        public Dictionary<string, bool> Outputs { get; set; }
        public Dictionary<string, object> InternalState { get; set; }
    }
}
