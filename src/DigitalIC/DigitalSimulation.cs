using System;
using System.Collections.Generic;

namespace DigitalIC
{
    /// <summary>
    /// Digital simulation engine for managing and simulating digital IC devices.
    /// </summary>
    public class DigitalSimulation
    {
        private readonly List<DigitalIC> _devices;
        private double _currentTime;

        public DigitalSimulation()
        {
            _devices = new List<DigitalIC>();
            _currentTime = 0.0;
        }

        /// <summary>
        /// Current simulation time in nanoseconds
        /// </summary>
        public double CurrentTime => _currentTime;

        /// <summary>
        /// Number of devices in the simulation
        /// </summary>
        public int DeviceCount => _devices.Count;

        /// <summary>
        /// Add a device to the simulation
        /// </summary>
        public void AddDevice(DigitalIC device)
        {
            if (device == null)
                throw new ArgumentNullException(nameof(device));
            _devices.Add(device);
        }

        /// <summary>
        /// Remove a device from the simulation
        /// </summary>
        public bool RemoveDevice(DigitalIC device)
        {
            return _devices.Remove(device);
        }

        /// <summary>
        /// Get a device by name
        /// </summary>
        public DigitalIC GetDevice(string name)
        {
            foreach (var device in _devices)
            {
                var state = device.GetState();
                if (state.Name == name)
                    return device;
            }
            return null;
        }

        /// <summary>
        /// Get all devices
        /// </summary>
        public IReadOnlyList<DigitalIC> GetDevices()
        {
            return _devices.AsReadOnly();
        }

        /// <summary>
        /// Execute a single simulation step
        /// Updates all devices once
        /// </summary>
        public void Step()
        {
            // Update all devices
            foreach (var device in _devices)
            {
                device.Update();
            }
        }

        /// <summary>
        /// Run simulation for N steps
        /// </summary>
        public void Run(int steps)
        {
            if (steps < 0)
                throw new ArgumentException("Steps must be non-negative", nameof(steps));

            for (int i = 0; i < steps; i++)
            {
                Step();
            }
        }

        /// <summary>
        /// Reset all devices to initial state
        /// </summary>
        public void Reset()
        {
            foreach (var device in _devices)
            {
                device.Reset();
            }
            _currentTime = 0.0;
        }
    }
}
