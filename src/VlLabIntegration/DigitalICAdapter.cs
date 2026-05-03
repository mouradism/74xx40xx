using System;
using System.Collections.Generic;
using VlLab.Core.Integration.Bridges;
using VlLab.Core.Integration.Interfaces;

namespace DigitalIC.VlLabIntegration
{
    /// <summary>
    /// Adapter for integrating digital IC devices with VlLab's MNA solver
    /// Bridges between VlLab's analog simulation and digital IC logic simulation
    /// </summary>
    public class DigitalICAdapter : ICircuitElement
    {
        private readonly IDigitalIC _digitalDevice;
        private readonly Dictionary<string, PinBridge> _pinBridges;
        private readonly ICFamily _family;
        private double _vdd;
        private double _vss;

        /// <summary>
        /// Creates a new digital IC adapter
        /// </summary>
        /// <param name="device">Digital IC device to adapt</param>
        /// <param name="family">IC family (TTL, CMOS, etc.)</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        public DigitalICAdapter(
            IDigitalIC device,
            ICFamily family,
            double vdd = 5.0,
            double vss = 0.0)
        {
            _digitalDevice = device ?? throw new ArgumentNullException(nameof(device));
            _family = family;
            _vdd = vdd;
            _vss = vss;
            _pinBridges = new Dictionary<string, PinBridge>();
        }

        /// <summary>
        /// Get all pin bridges
        /// </summary>
        public IReadOnlyDictionary<string, PinBridge> PinBridges => _pinBridges;

        /// <summary>
        /// Setup the adapter with the circuit model
        /// Creates pin bridges for all digital IC pins
        /// </summary>
        /// <param name="model">Circuit model</param>
        public void Setup(object model)
        {
            // Create pin bridges for each input pin
            foreach (var pin in _digitalDevice.InputPins)
            {
                var bridge = new PinBridge(pin, PinDirection.Input);
                _pinBridges[pin] = bridge;
            }

            // Create pin bridges for each output pin
            foreach (var pin in _digitalDevice.OutputPins)
            {
                var bridge = new PinBridge(pin, PinDirection.Output);
                _pinBridges[pin] = bridge;
            }
        }

        /// <summary>
        /// Stamp the adapter into the MNA matrix
        /// Stamps voltage sources for output pins
        /// </summary>
        /// <param name="A">Conductance matrix</param>
        /// <param name="z">RHS vector</param>
        /// <param name="ctx">Solver context</param>
        public void Stamp(double[,] A, double[] z, object ctx)
        {
            // Stamp voltage sources for output pins
            foreach (var bridge in _pinBridges.Values)
            {
                if (bridge.Direction == PinDirection.Output)
                {
                    bridge.StampAsVoltageSource(A, z, A.GetLength(0), z.Length);
                }
            }
        }

        /// <summary>
        /// Accept simulation results and update digital device state
        /// Converts node voltages to digital logic levels and updates digital outputs
        /// </summary>
        /// <param name="solution">Solution vector from MNA solver</param>
        public void Accept(double[] solution)
        {
            // Update digital device state from circuit voltages
            foreach (var bridge in _pinBridges.Values)
            {
                if (bridge.Direction == PinDirection.Input)
                {
                    double voltage = bridge.GetVoltage(solution);
                    bool logicLevel = ConvertVoltageToLogic(voltage);
                    _digitalDevice.SetInput(bridge.PinName, logicLevel);
                }
            }

            // Update digital device
            _digitalDevice.Update();

            // Update output pin voltages from digital state
            foreach (var bridge in _pinBridges.Values)
            {
                if (bridge.Direction == PinDirection.Output)
                {
                    bool logicLevel = _digitalDevice.GetOutput(bridge.PinName);
                    bridge.SetTargetVoltage(ConvertLogicToVoltage(logicLevel));
                }
            }
        }

        /// <summary>
        /// Reset the adapter and digital device to initial state
        /// </summary>
        public void Reset()
        {
            _digitalDevice.Reset();
            foreach (var bridge in _pinBridges.Values)
            {
                bridge.Reset();
            }
        }

        /// <summary>
        /// Convert voltage to digital logic level based on IC family thresholds
        /// </summary>
        /// <param name="voltage">Input voltage</param>
        /// <returns>Logic level (true = HIGH, false = LOW)</returns>
        private bool ConvertVoltageToLogic(double voltage)
        {
            if (_family == ICFamily.TTL)
            {
                return voltage > 2.0; // TTL threshold: 2.0V
            }
            else if (_family == ICFamily.CMOS)
            {
                return voltage > 0.7 * _vdd; // CMOS threshold: 70% of Vdd
            }
            else
            {
                // Default to CMOS-like behavior
                return voltage > 0.7 * _vdd;
            }
        }

        /// <summary>
        /// Convert digital logic level to voltage
        /// </summary>
        /// <param name="logicLevel">Logic level</param>
        /// <returns>Output voltage</returns>
        private double ConvertLogicToVoltage(bool logicLevel)
        {
            return logicLevel ? _vdd : _vss;
        }

        /// <summary>
        /// Get the current digital state of the device
        /// </summary>
        /// <returns>Digital IC state</returns>
        public DigitalICState GetDigitalState()
        {
            var state = new DigitalICState
            {
                Name = _digitalDevice.Name,
                Family = _family
            };

            foreach (var pin in _digitalDevice.InputPins)
            {
                state.Inputs[pin] = _digitalDevice.GetInput(pin);
            }

            foreach (var pin in _digitalDevice.OutputPins)
            {
                state.Outputs[pin] = _digitalDevice.GetOutput(pin);
            }

            return state;
        }
    }

    /// <summary>
    /// Digital IC state representation
    /// </summary>
    public class DigitalICState
    {
        public string Name { get; set; }
        public ICFamily Family { get; set; }
        public Dictionary<string, bool> Inputs { get; set; } = new Dictionary<string, bool>();
        public Dictionary<string, bool> Outputs { get; set; } = new Dictionary<string, bool>();
    }
}
