using System;
using System.Collections.Generic;

namespace DigitalIC
{
    /// <summary>
    /// Base class for all digital IC devices.
    /// Digital devices operate on discrete logic levels (0/1) rather than continuous analog voltages.
    /// </summary>
    public abstract class DigitalIC
    {
        protected readonly string _name;
        protected readonly Dictionary<string, bool> _inputs;
        protected readonly Dictionary<string, bool> _outputs;
        protected readonly Dictionary<string, object> _internalState;

        /// <summary>
        /// IC family type (CMOS or TTL)
        /// </summary>
        public enum ICFamily { CMOS, TTL }
        public ICFamily Family { get; protected set; }

        /// <summary>
        /// Propagation delay in nanoseconds
        /// </summary>
        public double PropagationDelayNs { get; protected set; }

        protected DigitalIC(string name, ICFamily family, double propagationDelayNs)
        {
            _name = name;
            Family = family;
            PropagationDelayNs = propagationDelayNs;
            _inputs = new Dictionary<string, bool>();
            _outputs = new Dictionary<string, bool>();
            _internalState = new Dictionary<string, object>();
        }

        /// <summary>
        /// Update outputs based on inputs and internal state.
        /// Called during digital simulation step.
        /// </summary>
        public abstract void Update();

        /// <summary>
        /// Reset device to initial state.
        /// </summary>
        public abstract void Reset();

        /// <summary>
        /// Get input pin value
        /// </summary>
        public bool GetInput(string pinName)
        {
            return _inputs.TryGetValue(pinName, out var value) ? value : false;
        }

        /// <summary>
        /// Set input pin value
        /// </summary>
        public void SetInput(string pinName, bool value)
        {
            _inputs[pinName] = value;
        }

        /// <summary>
        /// Get output pin value
        /// </summary>
        public bool GetOutput(string pinName)
        {
            return _outputs.TryGetValue(pinName, out var value) ? value : false;
        }

        /// <summary>
        /// Return current state for debugging/testing
        /// </summary>
        public virtual DigitalICState GetState()
        {
            return new DigitalICState
            {
                Name = _name,
                Inputs = new Dictionary<string, bool>(_inputs),
                Outputs = new Dictionary<string, bool>(_outputs),
                InternalState = new Dictionary<string, object>(_internalState)
            };
        }

        /// <summary>
        /// Get all input pin names
        /// </summary>
        public IEnumerable<string> GetInputPins() => _inputs.Keys;

        /// <summary>
        /// Get all output pin names
        /// </summary>
        public IEnumerable<string> GetOutputPins() => _outputs.Keys;
    }
}
