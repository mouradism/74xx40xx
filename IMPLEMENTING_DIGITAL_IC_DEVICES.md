# Implementing Digital IC Devices in VlLab

This document discusses the implementation strategy for digital IC devices in VlLab, including counters, adders, ALUs, and basic logic gates for both 40xx (CMOS) and 74xx (TTL) families, along with comprehensive unit testing.

## VlLab Architecture Overview

VlLab is a SPICE-like circuit simulator using Modified Nodal Analysis (MNA) for analog circuit simulation. The core architecture is:

- **Language**: C# (.NET Standard 2.0, C# 9.0)
- **Namespace**: `Core.Circuit`
- **Base Interface**: `ICircuitElement` with Setup, Stamp, Accept, Reset methods
- **Simulation**: Analog continuous voltage/current simulation using MNA matrix solver

**Key Challenge**: Digital ICs operate on discrete logic levels (0/1) with timing characteristics, while VlLab simulates continuous analog voltages. We have two approaches:

1. **Pure Digital Simulation Layer**: Separate event-driven logic simulator
2. **Hybrid Analog/Digital**: Model digital ICs as analog components with threshold behavior

This document presents **Approach 1** - a dedicated digital simulation layer that can integrate with VlLab's analog solver through interface converters.

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Basic Logic Gates (40xx & 74xx Families)](#basic-logic-gates)
3. [Counter Devices](#counter-devices)
4. [Adder Devices](#adder-devices)
5. [ALU Device](#alu-device)
6. [Unit Testing Strategy](#unit-testing-strategy)
7. [Project Structure](#project-structure)

---

## Architecture Overview

### Design Principles
- **Modular Design**: Each IC device should be implemented as an independent module
- **Standard Interface**: All devices should follow a consistent interface pattern
- **Simulation Accuracy**: Implement behavior matching datasheet specifications
- **Testability**: Each device should be easily testable in isolation

### Base Device Interface

```csharp
namespace Core.Digital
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
        public DigitalICState GetState()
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
```

---

## Basic Logic Gates (40xx & 74xx Families)

This section covers the implementation of basic logic gates for both CMOS (40xx) and TTL (74xx) families. While the logic functionality is identical, the electrical characteristics differ, which should be reflected in the simulation parameters.

### Family Characteristics

**40xx Series (CMOS):**
- Wide supply voltage range (3V-15V)
- Low power consumption
- High input impedance
- Propagation delay: ~50-100ns
- Fan-out: ~50 (at 5V)

**74xx Series (TTL):**
- Fixed supply voltage (5V ±0.25V)
- Higher power consumption
- Low input impedance
- Propagation delay: ~10-20ns
- Fan-out: ~10

### NOT Gates (Inverters)

#### 4049 / 74HC4049 - Hex Inverter Buffer

**Pin Configuration:**
- 6 independent inverters
- Inputs: A1-A6
- Outputs: Y1-Y6

**Implementation:**
```csharp
namespace Core.Digital.Gates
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
```

#### 7404 / 74LS04 - Hex Inverter

**Implementation:**
```csharp
namespace Core.Digital.Gates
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
```

### AND Gates

#### 4081 / 74HC08 - Quad 2-Input AND Gate

**Truth Table:**
| A | B | Y |
|---|---|---|
| 0 | 0 | 0 |
| 0 | 1 | 0 |
| 1 | 0 | 0 |
| 1 | 1 | 1 |

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 4081 Quad 2-Input AND Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class ANDGate4081 : DigitalIC
    {
        public ANDGate4081() : base("4081", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] && _inputs[$"B{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7411 / 74LS11 - Triple 3-Input AND Gate

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7411 Triple 3-Input AND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class ANDGate7411 : DigitalIC
    {
        public ANDGate7411() : base("7411", ICFamily.TTL, 15.0)
        {
            for (int i = 1; i <= 3; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 3; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] && _inputs[$"B{i}"] && _inputs[$"C{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 3; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7421 / 74LS21 - Dual 4-Input AND Gate

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7421 Dual 4-Input AND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class ANDGate7421 : DigitalIC
    {
        public ANDGate7421() : base("7421", ICFamily.TTL, 15.0)
        {
            for (int i = 1; i <= 2; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _inputs[$"D{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 2; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] && _inputs[$"B{i}"] && 
                                   _inputs[$"C{i}"] && _inputs[$"D{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 2; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _inputs[$"D{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

### OR Gates

#### 4071 / 74HC32 - Quad 2-Input OR Gate

**Truth Table:**
| A | B | Y |
|---|---|---|
| 0 | 0 | 0 |
| 0 | 1 | 1 |
| 1 | 0 | 1 |
| 1 | 1 | 1 |

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 4071 Quad 2-Input OR Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class ORGate4071 : DigitalIC
    {
        public ORGate4071() : base("4071", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] || _inputs[$"B{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7432 / 74LS32 - Quad 2-Input OR Gate (TTL)

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7432 Quad 2-Input OR Gate (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class ORGate7432 : DigitalIC
    {
        public ORGate7432() : base("7432", ICFamily.TTL, 10.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] || _inputs[$"B{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

### NAND Gates

#### 4011 / 74HC00 - Quad 2-Input NAND Gate

**Truth Table:**
| A | B | Y |
|---|---|---|
| 0 | 0 | 1 |
| 0 | 1 | 1 |
| 1 | 0 | 1 |
| 1 | 1 | 0 |

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 4011 Quad 2-Input NAND Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class NANDGate4011 : DigitalIC
    {
        public NANDGate4011() : base("4011", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] && _inputs[$"B{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7400 / 74LS00 - Quad 2-Input NAND Gate (TTL)

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7400 Quad 2-Input NAND Gate (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class NANDGate7400 : DigitalIC
    {
        public NANDGate7400() : base("7400", ICFamily.TTL, 10.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] && _inputs[$"B{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7410 / 74LS10 - Triple 3-Input NAND Gate

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7410 Triple 3-Input NAND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class NANDGate7410 : DigitalIC
    {
        public NANDGate7410() : base("7410", ICFamily.TTL, 15.0)
        {
            for (int i = 1; i <= 3; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 3; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] && _inputs[$"B{i}"] && _inputs[$"C{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 3; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7420 / 74LS20 - Dual 4-Input NAND Gate

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7420 Dual 4-Input NAND Gate (TTL)
    /// Propagation delay: ~15ns
    /// </summary>
    public class NANDGate7420 : DigitalIC
    {
        public NANDGate7420() : base("7420", ICFamily.TTL, 15.0)
        {
            for (int i = 1; i <= 2; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _inputs[$"D{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 2; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] && _inputs[$"B{i}"] && 
                                     _inputs[$"C{i}"] && _inputs[$"D{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 2; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _inputs[$"C{i}"] = false;
                _inputs[$"D{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

### NOR Gates

#### 4001 / 74HC02 - Quad 2-Input NOR Gate

**Truth Table:**
| A | B | Y |
|---|---|---|
| 0 | 0 | 1 |
| 0 | 1 | 0 |
| 1 | 0 | 0 |
| 1 | 1 | 0 |

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 4001 Quad 2-Input NOR Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class NORGate4001 : DigitalIC
    {
        public NORGate4001() : base("4001", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] || _inputs[$"B{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7402 / 74LS02 - Quad 2-Input NOR Gate (TTL)

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7402 Quad 2-Input NOR Gate (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class NORGate7402 : DigitalIC
    {
        public NORGate7402() : base("7402", ICFamily.TTL, 10.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = !(_inputs[$"A{i}"] || _inputs[$"B{i}"]);
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

### XOR Gates

#### 4030 / 74HC86 - Quad 2-Input XOR Gate

**Truth Table:**
| A | B | Y |
|---|---|---|
| 0 | 0 | 0 |
| 0 | 1 | 1 |
| 1 | 0 | 1 |
| 1 | 1 | 0 |

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 4030 Quad 2-Input XOR Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class XORGate4030 : DigitalIC
    {
        public XORGate4030() : base("4030", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] ^ _inputs[$"B{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 7486 / 74LS86 - Quad 2-Input XOR Gate (TTL)

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7486 Quad 2-Input XOR Gate (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class XORGate7486 : DigitalIC
    {
        public XORGate7486() : base("7486", ICFamily.TTL, 10.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] ^ _inputs[$"B{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

### XNOR Gates

#### 4077 / 74HC266 - Quad 2-Input XNOR Gate

**Truth Table:**
| A | B | Y |
|---|---|---|
| 0 | 0 | 1 |
| 0 | 1 | 0 |
| 1 | 0 | 0 |
| 1 | 1 | 1 |

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 4077 Quad 2-Input XNOR Gate (CMOS)
    /// Propagation delay: ~50ns
    /// </summary>
    public class XNORGate4077 : DigitalIC
    {
        public XNORGate4077() : base("4077", ICFamily.CMOS, 50.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] == _inputs[$"B{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

#### 74266 / 74LS266 - Quad 2-Input XNOR Gate (TTL)

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 74266 Quad 2-Input XNOR Gate (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class XNORGate74266 : DigitalIC
    {
        public XNORGate74266() : base("74266", ICFamily.TTL, 10.0)
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }

        public override void Update()
        {
            for (int i = 1; i <= 4; i++)
            {
                _outputs[$"Y{i}"] = _inputs[$"A{i}"] == _inputs[$"B{i}"];
            }
        }

        public override void Reset()
        {
            for (int i = 1; i <= 4; i++)
            {
                _inputs[$"A{i}"] = false;
                _inputs[$"B{i}"] = false;
                _outputs[$"Y{i}"] = false;
            }
        }
    }
}
```

### Buffer Gates

#### 4050 / 74HC4050 - Hex Non-Inverting Buffer

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 4050 Hex Non-Inverting Buffer (CMOS)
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
```

#### 7407 / 74LS07 - Hex Buffer/Driver (Open Collector)

**Implementation:**
```csharp
namespace Core.Digital.Gates
{
    /// <summary>
    /// 7407 Hex Buffer/Driver with Open Collector (TTL)
    /// Propagation delay: ~10ns
    /// </summary>
    public class Buffer7407 : DigitalIC
    {
        public bool OpenCollector { get; private set; } = true;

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
                // Open collector: output is low when input is high, high-Z when input is low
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
```

### Summary of Gate Implementations

| Gate Type | 40xx (CMOS) | 74xx (TTL) | Inputs | Gates per IC |
|-----------|-------------|------------|--------|--------------|
| NOT       | 4049        | 7404       | 1      | 6            |
| AND (2-in)| 4081        | 7408       | 2      | 4            |
| AND (3-in)| -           | 7411       | 3      | 3            |
| AND (4-in)| -           | 7421       | 4      | 2            |
| OR (2-in) | 4071        | 7432       | 2      | 4            |
| NAND (2-in)| 4011       | 7400       | 2      | 4            |
| NAND (3-in)| -          | 7410       | 3      | 3            |
| NAND (4-in)| -          | 7420       | 4      | 2            |
| NOR (2-in)| 4001        | 7402       | 2      | 4            |
| XOR (2-in)| 4030        | 7486       | 2      | 4            |
| XNOR (2-in)| 4077       | 74266      | 2      | 4            |
| Buffer    | 4050        | 7407       | 1      | 6            |

---

## Counter Devices

### 74HC161 - 4-bit Synchronous Binary Counter

**Datasheet Specifications:**
- 4-bit synchronous binary counter with parallel load
- Asynchronous clear (active low)
- Synchronous parallel load (active low)
- Count enable inputs (CEP, CET)
- Ripple carry output (TC)
- Clock edge-triggered (positive edge)

**Pin Configuration:**
- Inputs: CLK, ~CLR, ~LOAD, CEP, CET, D0-D3 (parallel data)
- Outputs: Q0-Q3 (counter outputs), TC (terminal count)

**Implementation:**
```csharp
namespace Core.Digital.Counters
{
    /// <summary>
    /// 74HC161 4-bit Synchronous Binary Counter with Asynchronous Clear
    /// Propagation delay: ~20ns
    /// </summary>
    public class Counter74HC161 : DigitalIC
    {
        private int _count;
        private bool _lastClk;

        public Counter74HC161() : base("74HC161", ICFamily.CMOS, 20.0)
        {
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;    // Active low
            _inputs["LOAD_N"] = true;   // Active low
            _inputs["CEP"] = false;
            _inputs["CET"] = false;
            _inputs["D0"] = false;
            _inputs["D1"] = false;
            _inputs["D2"] = false;
            _inputs["D3"] = false;

            _outputs["Q0"] = false;
            _outputs["Q1"] = false;
            _outputs["Q2"] = false;
            _outputs["Q3"] = false;
            _outputs["TC"] = false;

            _count = 0;
            _lastClk = false;

            _internalState["count"] = _count;
            _internalState["last_clk"] = _lastClk;
        }

        public override void Update()
        {
            // Check for rising edge on CLK
            bool clkRising = _inputs["CLK"] && !_lastClk;

            // Asynchronous clear (highest priority)
            if (!_inputs["CLR_N"])
            {
                _count = 0;
            }
            else if (clkRising)
            {
                // Synchronous operations on rising edge
                if (!_inputs["LOAD_N"])
                {
                    // Parallel load
                    int parallelData = (_inputs["D0"] ? 1 : 0) |
                                      (_inputs["D1"] ? 2 : 0) |
                                      (_inputs["D2"] ? 4 : 0) |
                                      (_inputs["D3"] ? 8 : 0);
                    _count = parallelData & 0xF;
                }
                else if (_inputs["CEP"] && _inputs["CET"])
                {
                    // Count increment
                    _count = (_count + 1) & 0xF;
                }
            }

            // Update outputs
            _outputs["Q0"] = (_count & 1) != 0;
            _outputs["Q1"] = (_count & 2) != 0;
            _outputs["Q2"] = (_count & 4) != 0;
            _outputs["Q3"] = (_count & 8) != 0;

            // Terminal count (TC = 1 when count = 15 and CET = 1)
            _outputs["TC"] = (_count == 15) && _inputs["CET"];

            _lastClk = _inputs["CLK"];
            _internalState["count"] = _count;
            _internalState["last_clk"] = _lastClk;
        }

        public override void Reset()
        {
            _count = 0;
            _lastClk = false;
            _inputs["CLR_N"] = true;
            _inputs["LOAD_N"] = true;
            _inputs["CEP"] = false;
            _inputs["CET"] = false;
            _inputs["D0"] = false;
            _inputs["D1"] = false;
            _inputs["D2"] = false;
            _inputs["D3"] = false;
            _outputs["Q0"] = false;
            _outputs["Q1"] = false;
            _outputs["Q2"] = false;
            _outputs["Q3"] = false;
            _outputs["TC"] = false;
            _internalState["count"] = _count;
            _internalState["last_clk"] = _lastClk;
        }
    }
}
```

### 74HC163 - 4-bit Synchronous Binary Counter with Synchronous Clear

**Key Differences from 74HC161:**
- Synchronous clear instead of asynchronous clear
- Clear occurs on rising edge of CLK when CLR_N = 0

**Implementation:**
```csharp
namespace Core.Digital.Counters
{
    /// <summary>
    /// 74HC163 4-bit Synchronous Binary Counter with Synchronous Clear
    /// Propagation delay: ~20ns
    /// </summary>
    public class Counter74HC163 : DigitalIC
    {
        private int _count;
        private bool _lastClk;

        public Counter74HC163() : base("74HC163", ICFamily.CMOS, 20.0)
        {
            _inputs["CLK"] = false;
            _inputs["CLR_N"] = true;    // Active low, synchronous
            _inputs["LOAD_N"] = true;   // Active low
            _inputs["CEP"] = false;
            _inputs["CET"] = false;
            _inputs["D0"] = false;
            _inputs["D1"] = false;
            _inputs["D2"] = false;
            _inputs["D3"] = false;

            _outputs["Q0"] = false;
            _outputs["Q1"] = false;
            _outputs["Q2"] = false;
            _outputs["Q3"] = false;
            _outputs["TC"] = false;

            _count = 0;
            _lastClk = false;

            _internalState["count"] = _count;
            _internalState["last_clk"] = _lastClk;
        }

        public override void Update()
        {
            // Check for rising edge on CLK
            bool clkRising = _inputs["CLK"] && !_lastClk;

            if (clkRising)
            {
                // Synchronous operations on rising edge
                if (!_inputs["CLR_N"])
                {
                    // Synchronous clear
                    _count = 0;
                }
                else if (!_inputs["LOAD_N"])
                {
                    // Parallel load
                    int parallelData = (_inputs["D0"] ? 1 : 0) |
                                      (_inputs["D1"] ? 2 : 0) |
                                      (_inputs["D2"] ? 4 : 0) |
                                      (_inputs["D3"] ? 8 : 0);
                    _count = parallelData & 0xF;
                }
                else if (_inputs["CEP"] && _inputs["CET"])
                {
                    // Count increment
                    _count = (_count + 1) & 0xF;
                }
            }

            // Update outputs
            _outputs["Q0"] = (_count & 1) != 0;
            _outputs["Q1"] = (_count & 2) != 0;
            _outputs["Q2"] = (_count & 4) != 0;
            _outputs["Q3"] = (_count & 8) != 0;

            // Terminal count (TC = 1 when count = 15 and CET = 1)
            _outputs["TC"] = (_count == 15) && _inputs["CET"];

            _lastClk = _inputs["CLK"];
            _internalState["count"] = _count;
            _internalState["last_clk"] = _lastClk;
        }

        public override void Reset()
        {
            _count = 0;
            _lastClk = false;
            _inputs["CLR_N"] = true;
            _inputs["LOAD_N"] = true;
            _inputs["CEP"] = false;
            _inputs["CET"] = false;
            _inputs["D0"] = false;
            _inputs["D1"] = false;
            _inputs["D2"] = false;
            _inputs["D3"] = false;
            _outputs["Q0"] = false;
            _outputs["Q1"] = false;
            _outputs["Q2"] = false;
            _outputs["Q3"] = false;
            _outputs["TC"] = false;
            _internalState["count"] = _count;
            _internalState["last_clk"] = _lastClk;
        }
    }
}
```

---

## Adder Devices

### Half Adder

**Truth Table:**
| A | B | Sum | Carry |
|---|---|-----|-------|
| 0 | 0 |  0  |   0   |
| 0 | 1 |  1  |   0   |
| 1 | 0 |  1  |   0   |
| 1 | 1 |  0  |   1   |

**Implementation:**
```csharp
namespace Core.Digital.Adders
{
    /// <summary>
    /// Half Adder - adds two single bits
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
```

### Full Adder

**Truth Table:**
| A | B | Cin | Sum | Cout |
|---|---|-----|-----|------|
| 0 | 0 |  0  |  0  |  0   |
| 0 | 0 |  1  |  1  |  0   |
| 0 | 1 |  0  |  1  |  0   |
| 0 | 1 |  1  |  0  |  1   |
| 1 | 0 |  0  |  1  |  0   |
| 1 | 0 |  1  |  0  |  1   |
| 1 | 1 |  0  |  0  |  1   |
| 1 | 1 |  1  |  1  |  1   |

**Implementation:**
```csharp
namespace Core.Digital.Adders
{
    /// <summary>
    /// Full Adder - adds two bits with carry in
    /// Propagation delay: ~15ns
    /// </summary>
    public class FullAdder : DigitalIC
    {
        public FullAdder() : base("FullAdder", ICFamily.CMOS, 15.0)
        {
            _inputs["A"] = false;
            _inputs["B"] = false;
            _inputs["Cin"] = false;
            _outputs["Sum"] = false;
            _outputs["Cout"] = false;
        }

        public override void Update()
        {
            // Sum = A XOR B XOR Cin
            _outputs["Sum"] = _inputs["A"] ^ _inputs["B"] ^ _inputs["Cin"];
            // Cout = (A AND B) OR (Cin AND (A XOR B))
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
```

### 74HC283 - 4-bit Binary Full Adder

**Datasheet Specifications:**
- 4-bit binary adder with fast carry
- Inputs: A0-A3, B0-B3, C0 (carry in)
- Outputs: S0-S3 (sum), C4 (carry out)
- Internal carry look-ahead for fast operation

**Implementation:**
```csharp
namespace Core.Digital.Adders
{
    /// <summary>
    /// 74HC283 4-bit Binary Full Adder with Fast Carry
    /// Propagation delay: ~20ns
    /// </summary>
    public class Adder74HC283 : DigitalIC
    {
        public Adder74HC283() : base("74HC283", ICFamily.CMOS, 20.0)
        {
            _inputs["A0"] = false;
            _inputs["A1"] = false;
            _inputs["A2"] = false;
            _inputs["A3"] = false;
            _inputs["B0"] = false;
            _inputs["B1"] = false;
            _inputs["B2"] = false;
            _inputs["B3"] = false;
            _inputs["C0"] = false;

            _outputs["S0"] = false;
            _outputs["S1"] = false;
            _outputs["S2"] = false;
            _outputs["S3"] = false;
            _outputs["C4"] = false;
        }

        public override void Update()
        {
            // Cascade full adders
            // Bit 0
            bool sum0 = _inputs["A0"] ^ _inputs["B0"] ^ _inputs["C0"];
            bool carry1 = (_inputs["A0"] && _inputs["B0"]) ||
                          (_inputs["C0"] && (_inputs["A0"] ^ _inputs["B0"]));

            // Bit 1
            bool sum1 = _inputs["A1"] ^ _inputs["B1"] ^ carry1;
            bool carry2 = (_inputs["A1"] && _inputs["B1"]) ||
                          (carry1 && (_inputs["A1"] ^ _inputs["B1"]));

            // Bit 2
            bool sum2 = _inputs["A2"] ^ _inputs["B2"] ^ carry2;
            bool carry3 = (_inputs["A2"] && _inputs["B2"]) ||
                          (carry2 && (_inputs["A2"] ^ _inputs["B2"]));

            // Bit 3
            bool sum3 = _inputs["A3"] ^ _inputs["B3"] ^ carry3;
            bool carry4 = (_inputs["A3"] && _inputs["B3"]) ||
                          (carry3 && (_inputs["A3"] ^ _inputs["B3"]));

            _outputs["S0"] = sum0;
            _outputs["S1"] = sum1;
            _outputs["S2"] = sum2;
            _outputs["S3"] = sum3;
            _outputs["C4"] = carry4;
        }

        public override void Reset()
        {
            _inputs["A0"] = false;
            _inputs["A1"] = false;
            _inputs["A2"] = false;
            _inputs["A3"] = false;
            _inputs["B0"] = false;
            _inputs["B1"] = false;
            _inputs["B2"] = false;
            _inputs["B3"] = false;
            _inputs["C0"] = false;
            _outputs["S0"] = false;
            _outputs["S1"] = false;
            _outputs["S2"] = false;
            _outputs["S3"] = false;
            _outputs["C4"] = false;
        }
    }
}
```

---

## ALU Device

### 74LS181 - 4-bit Arithmetic Logic Unit

**Datasheet Specifications:**
- 4-bit ALU with 16 arithmetic operations
- 16 logic operations
- Mode select (M): 0 = arithmetic, 1 = logic
- Function select (S0-S3): selects operation
- Carry inputs/outputs (Cn, Cn+4)
- Output control (OE)
- Comparator outputs (A=B, P, G)

**Operation Table:**

| M | S3 | S2 | S1 | S0 | Arithmetic (Cn=0) | Logic |
|---|----|----|----|----|-------------------|-------|
| 0 | 0  | 0  | 0  | 0  | F = A              | F = A' |
| 0 | 0  | 0  | 0  | 1  | F = A + B          | F = (A+B)' |
| ... | ... | ... | ... | ... | ... | ... |

**Implementation:**
```csharp
namespace Core.Digital.ALU
{
    /// <summary>
    /// 74LS181 4-bit Arithmetic Logic Unit
    /// Propagation delay: ~20ns
    /// </summary>
    public class ALU74LS181 : DigitalIC
    {
        public ALU74LS181() : base("74LS181", ICFamily.TTL, 20.0)
        {
            _inputs["A0"] = false;
            _inputs["A1"] = false;
            _inputs["A2"] = false;
            _inputs["A3"] = false;
            _inputs["B0"] = false;
            _inputs["B1"] = false;
            _inputs["B2"] = false;
            _inputs["B3"] = false;
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["S2"] = false;
            _inputs["S3"] = false;
            _inputs["M"] = false;      // Mode: 0=arithmetic, 1=logic
            _inputs["Cn"] = false;     // Carry in
            _inputs["OE"] = false;     // Output enable (active low)

            _outputs["F0"] = false;
            _outputs["F1"] = false;
            _outputs["F2"] = false;
            _outputs["F3"] = false;
            _outputs["Cn4"] = false;   // Carry out
            _outputs["A_EQ_B"] = false; // A equals B
            _outputs["P"] = false;     // Carry propagate
            _outputs["G"] = false;     // Carry generate
        }

        private int GetAValue()
        {
            int value = 0;
            if (_inputs["A0"]) value |= 1;
            if (_inputs["A1"]) value |= 2;
            if (_inputs["A2"]) value |= 4;
            if (_inputs["A3"]) value |= 8;
            return value;
        }

        private int GetBValue()
        {
            int value = 0;
            if (_inputs["B0"]) value |= 1;
            if (_inputs["B1"]) value |= 2;
            if (_inputs["B2"]) value |= 4;
            if (_inputs["B3"]) value |= 8;
            return value;
        }

        private (int result, bool carryOut) ArithmeticOperation(int a, int b, int s, bool cn)
        {
            // Simplified implementation - actual 74LS181 has complex logic
            int result = 0;
            bool carryOut = false;

            switch (s)
            {
                case 0b0000: result = a; break;
                case 0b0001: result = a + b; carryOut = (a + b) > 15; break;
                case 0b0010: result = a + (b ^ 0xF); break;
                case 0b0011: result = 0xF; break;
                case 0b0100: result = a + (a | b); break;
                case 0b0101: result = a + b; break;
                case 0b0110: result = a - b - 1; break;
                case 0b0111: result = a | b; break;
                case 0b1000: result = a + (a & b); break;
                case 0b1001: result = a + b; break;
                case 0b1010: result = a + (b ^ 0xF) + (a & b); break;
                case 0b1011: result = a | b; break;
                case 0b1100: result = a; break;
                case 0b1101: result = a + (a & b); break;
                case 0b1110: result = a + b; break;
                case 0b1111: result = a; break;
                default: result = 0; break;
            }

            result = result & 0xF;  // 4-bit result
            return (result, carryOut);
        }

        private int LogicOperation(int a, int b, int s)
        {
            switch (s)
            {
                case 0b0000: return (~a) & 0xF;
                case 0b0001: return ~(a | b) & 0xF;
                case 0b0010: return (~a) & b & 0xF;
                case 0b0011: return 0;
                case 0b0100: return ~(a & b) & 0xF;
                case 0b0101: return (~b) & 0xF;
                case 0b0110: return a ^ b;
                case 0b0111: return (a & (~b)) & 0xF;
                case 0b1000: return (~a) | b & 0xF;
                case 0b1001: return ~(a ^ b) & 0xF;
                case 0b1010: return b;
                case 0b1011: return (a | b) & 0xF;
                case 0b1100: return (~a) & 0xF;
                case 0b1101: return (a | (~b)) & 0xF;
                case 0b1110: return a | b;
                case 0b1111: return a;
                default: return 0;
            }
        }

        public override void Update()
        {
            if (_inputs["OE"])
            {
                // Outputs disabled (high impedance)
                return;
            }

            int a = GetAValue();
            int b = GetBValue();
            int s = 0;
            if (_inputs["S0"]) s |= 1;
            if (_inputs["S1"]) s |= 2;
            if (_inputs["S2"]) s |= 4;
            if (_inputs["S3"]) s |= 8;

            int result;
            bool carryOut;

            if (!_inputs["M"])
            {
                // Arithmetic mode
                (result, carryOut) = ArithmeticOperation(a, b, s, _inputs["Cn"]);
                _outputs["Cn4"] = carryOut;
            }
            else
            {
                // Logic mode
                result = LogicOperation(a, b, s);
                _outputs["Cn4"] = false;
            }

            // Set output bits
            _outputs["F0"] = (result & 1) != 0;
            _outputs["F1"] = (result & 2) != 0;
            _outputs["F2"] = (result & 4) != 0;
            _outputs["F3"] = (result & 8) != 0;

            // Comparator outputs
            _outputs["A_EQ_B"] = a == b;
            _outputs["P"] = result != 0;  // Simplified
            _outputs["G"] = result == 0;  // Simplified
        }

        public override void Reset()
        {
            _inputs["A0"] = false;
            _inputs["A1"] = false;
            _inputs["A2"] = false;
            _inputs["A3"] = false;
            _inputs["B0"] = false;
            _inputs["B1"] = false;
            _inputs["B2"] = false;
            _inputs["B3"] = false;
            _inputs["S0"] = false;
            _inputs["S1"] = false;
            _inputs["S2"] = false;
            _inputs["S3"] = false;
            _inputs["M"] = false;
            _inputs["Cn"] = false;
            _inputs["OE"] = false;
            _outputs["F0"] = false;
            _outputs["F1"] = false;
            _outputs["F2"] = false;
            _outputs["F3"] = false;
            _outputs["Cn4"] = false;
            _outputs["A_EQ_B"] = false;
            _outputs["P"] = false;
            _outputs["G"] = false;
        }
    }
}
```

### Custom ALU Design

For a more flexible implementation, consider a custom ALU with:
- Configurable bit width (4, 8, 16, 32 bits)
- Extended operation set (shift, rotate, multiply)
- Flag register (Zero, Carry, Sign, Overflow)
- Pipeline support for performance

---

## Unit Testing Strategy

### Testing Framework
Use NUnit framework (as used in VlLab's Core.Tests project) with the following structure:

```csharp
using NUnit.Framework;
using Core.Digital;

namespace Core.Digital.Tests
{
    [TestFixture]
    public class DigitalICTests
    {
        protected DigitalIC device;

        [SetUp]
        public virtual void Setup()
        {
            device = null;
        }

        [Test]
        public void InitialState_IsCorrect()
        {
            // Test that device initializes correctly
            var state = device.GetState();
            Assert.That(state.Outputs, Is.EqualTo(expectedInitialOutputs));
        }

        [Test]
        public void BasicFunctionality_Works()
        {
            // Test basic device operation
            device.SetInput("input_name", true);
            device.Update();
            Assert.That(device.GetOutput("output_name"), Is.EqualTo(expectedValue));
        }

        [Test]
        public void EdgeCases_HandleCorrectly()
        {
            // Test boundary conditions and edge cases
        }

        [Test]
        public void Reset_RestoreInitialState()
        {
            // Test device reset functionality
            device.Reset();
            var state = device.GetState();
            Assert.That(state.InternalState, Is.EqualTo(expectedResetState));
        }
    }
}
```

### Counter Device Tests

```csharp
using NUnit.Framework;
using Core.Digital.Counters;

namespace Core.Digital.Tests
{
    [TestFixture]
    public class Counter74HC161Tests
    {
        private Counter74HC161 counter;

        [SetUp]
        public void Setup()
        {
            counter = new Counter74HC161();
        }

        [Test]
        public void InitialState_IsZero()
        {
            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0));
            Assert.That(counter.GetOutput("Q0"), Is.False);
            Assert.That(counter.GetOutput("TC"), Is.False);
        }

        [Test]
        public void CountSequence_CountsFrom0To15()
        {
            counter.SetInput("CEP", true);
            counter.SetInput("CET", true);

            for (int i = 0; i < 16; i++)
            {
                var state = counter.GetState();
                Assert.That(state.InternalState["count"], Is.EqualTo(i));

                // Simulate clock pulse
                counter.SetInput("CLK", false);
                counter.Update();
                counter.SetInput("CLK", true);
                counter.Update();
            }
        }

        [Test]
        public void AsynchronousClear_WorksImmediately()
        {
            counter.SetInput("CEP", true);
            counter.SetInput("CET", true);
            counter.SetInput("CLK", true);
            counter.Update();
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();

            counter.SetInput("CLR_N", false);
            counter.Update();

            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0));
        }

        [Test]
        public void ParallelLoad_LoadsData()
        {
            counter.SetInput("D0", true);
            counter.SetInput("D1", false);
            counter.SetInput("D2", true);
            counter.SetInput("D3", true);
            counter.SetInput("LOAD_N", false);
            counter.SetInput("CLK", false);
            counter.Update();
            counter.SetInput("CLK", true);
            counter.Update();

            var state = counter.GetState();
            Assert.That(state.InternalState["count"], Is.EqualTo(0b1101));
        }

        [Test]
        public void TerminalCount_ActivatesAt15()
        {
            counter.SetInput("CEP", true);
            counter.SetInput("CET", true);

            // Count to 15
            for (int i = 0; i < 15; i++)
            {
                counter.SetInput("CLK", false);
                counter.Update();
                counter.SetInput("CLK", true);
                counter.Update();
            }

            counter.Update();
            Assert.That(counter.GetOutput("TC"), Is.True);
        }
    }
}
```

### Adder Device Tests

```csharp
using NUnit.Framework;
using Core.Digital.Adders;

namespace Core.Digital.Tests
{
    [TestFixture]
    public class HalfAdderTests
    {
        private HalfAdder adder;

        [SetUp]
        public void Setup()
        {
            adder = new HalfAdder();
        }

        [Test]
        public void TruthTable_AllCases()
        {
            var testCases = new[]
            {
                (false, false, false, false),
                (false, true, true, false),
                (true, false, true, false),
                (true, true, false, true)
            };

            foreach (var (a, b, expectedSum, expectedCarry) in testCases)
            {
                adder.SetInput("A", a);
                adder.SetInput("B", b);
                adder.Update();
                Assert.That(adder.GetOutput("Sum"), Is.EqualTo(expectedSum));
                Assert.That(adder.GetOutput("Carry"), Is.EqualTo(expectedCarry));
            }
        }
    }

    [TestFixture]
    public class Adder74HC283Tests
    {
        private Adder74HC283 adder;

        [SetUp]
        public void Setup()
        {
            adder = new Adder74HC283();
        }

        [Test]
        public void AdditionWithoutCarry_Works()
        {
            adder.SetInput("A0", true);
            adder.SetInput("A1", false);
            adder.SetInput("A2", true);
            adder.SetInput("A3", false);  // 5
            adder.SetInput("B0", false);
            adder.SetInput("B1", true);
            adder.SetInput("B2", false);
            adder.SetInput("B3", true);  // 10
            adder.SetInput("C0", false);
            adder.Update();

            // 5 + 10 = 15
            Assert.That(adder.GetOutput("S0"), Is.True);
            Assert.That(adder.GetOutput("S1"), Is.True);
            Assert.That(adder.GetOutput("S2"), Is.True);
            Assert.That(adder.GetOutput("S3"), Is.True);
            Assert.That(adder.GetOutput("C4"), Is.False);
        }

        [Test]
        public void AdditionWithCarry_Overflow()
        {
            adder.SetInput("A0", true);
            adder.SetInput("A1", true);
            adder.SetInput("A2", true);
            adder.SetInput("A3", true);  // 15
            adder.SetInput("B0", true);
            adder.SetInput("B1", false);
            adder.SetInput("B2", false);
            adder.SetInput("B3", false);  // 1
            adder.SetInput("C0", false);
            adder.Update();

            // 15 + 1 = 16 (overflow)
            Assert.That(adder.GetOutput("S0"), Is.False);
            Assert.That(adder.GetOutput("S1"), Is.False);
            Assert.That(adder.GetOutput("S2"), Is.False);
            Assert.That(adder.GetOutput("S3"), Is.False);
            Assert.That(adder.GetOutput("C4"), Is.True);
        }
    }
}
```

### ALU Device Tests

```csharp
using NUnit.Framework;
using Core.Digital.ALU;

namespace Core.Digital.Tests
{
    [TestFixture]
    public class ALU74LS181Tests
    {
        private ALU74LS181 alu;

        [SetUp]
        public void Setup()
        {
            alu = new ALU74LS181();
        }

        [Test]
        public void ArithmeticAdd_Works()
        {
            alu.SetInput("A0", true);
            alu.SetInput("A1", false);
            alu.SetInput("A2", false);
            alu.SetInput("A3", false);  // 1
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", false);
            alu.SetInput("B3", false);  // 1
            alu.SetInput("S0", true);
            alu.SetInput("S1", false);
            alu.SetInput("S2", false);
            alu.SetInput("S3", false);  // Add operation
            alu.SetInput("M", false);  // Arithmetic mode
            alu.Update();

            // 1 + 1 = 2
            Assert.That(alu.GetOutput("F0"), Is.False);
            Assert.That(alu.GetOutput("F1"), Is.True);
        }

        [Test]
        public void LogicAnd_Works()
        {
            alu.SetInput("A0", true);
            alu.SetInput("A1", true);
            alu.SetInput("A2", false);
            alu.SetInput("A3", false);
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", false);
            alu.SetInput("B3", false);
            alu.SetInput("S0", false);
            alu.SetInput("S1", true);
            alu.SetInput("S2", true);
            alu.SetInput("S3", true);  // AND operation
            alu.SetInput("M", true);  // Logic mode
            alu.Update();

            // 1 AND 1 = 1, 1 AND 0 = 0
            Assert.That(alu.GetOutput("F0"), Is.True);
            Assert.That(alu.GetOutput("F1"), Is.False);
        }
    }
}
```

### Test Organization

```
Core.Tests/
├── Digital/
│   ├── Gates/
│   │   ├── InverterTests.cs
│   │   ├── ANDGateTests.cs
│   │   ├── ORGateTests.cs
│   │   ├── NANDGateTests.cs
│   │   ├── NORGateTests.cs
│   │   ├── XORGateTests.cs
│   │   └── XNORGateTests.cs
│   ├── Counters/
│   │   ├── Counter74HC161Tests.cs
│   │   └── Counter74HC163Tests.cs
│   ├── Adders/
│   │   ├── HalfAdderTests.cs
│   │   ├── FullAdderTests.cs
│   │   └── Adder74HC283Tests.cs
│   ├── ALU/
│   │   ├── ALU74LS181Tests.cs
│   │   └── CustomALUTests.cs
│   └── Integration/
│       └── DigitalIntegrationTests.cs
```

### Running Tests

```bash
# Run all tests
dotnet test Core.Tests/Core.Tests.csproj

# Run specific test file
dotnet test Core.Tests/Core.Tests.csproj --filter "FullyQualifiedName~Counter74HC161Tests"

# Run with verbose output
dotnet test Core.Tests/Core.Tests.csproj --logger "console;verbosity=detailed"
```

---

## Project Structure

Based on VlLab's existing architecture, the digital IC devices should be integrated as follows:

```
VlLab/
├── Core/
│   ├── Circuit/
│   │   ├── ICircuitElement.cs      # Existing analog interface
│   │   ├── CircuitModel.cs         # Existing circuit model
│   │   └── SolverContext.cs        # Existing solver context
│   ├── Digital/
│   │   ├── DigitalIC.cs            # Base class for digital ICs
│   │   ├── DigitalICState.cs       # State snapshot class
│   │   ├── DigitalSimulation.cs    # Digital simulation engine
│   │   ├── Gates/
│   │   │   ├── Inverter4049.cs
│   │   │   ├── Inverter7404.cs
│   │   │   ├── ANDGate4081.cs
│   │   │   ├── ANDGate7411.cs
│   │   │   ├── ANDGate7421.cs
│   │   │   ├── ORGate4071.cs
│   │   │   ├── ORGate7432.cs
│   │   │   ├── NANDGate4011.cs
│   │   │   ├── NANDGate7400.cs
│   │   │   ├── NANDGate7410.cs
│   │   │   ├── NANDGate7420.cs
│   │   │   ├── NORGate4001.cs
│   │   │   ├── NORGate7402.cs
│   │   │   ├── XORGate4030.cs
│   │   │   ├── XORGate7486.cs
│   │   │   ├── XNORGate4077.cs
│   │   │   ├── XNORGate74266.cs
│   │   │   ├── Buffer4050.cs
│   │   │   └── Buffer7407.cs
│   │   ├── Counters/
│   │   │   ├── Counter74HC161.cs
│   │   │   └── Counter74HC163.cs
│   │   ├── Adders/
│   │   │   ├── HalfAdder.cs
│   │   │   ├── FullAdder.cs
│   │   │   └── Adder74HC283.cs
│   │   └── ALU/
│   │       ├── ALU74LS181.cs
│   │       └── CustomALU.cs
│   └── Core.csproj
├── Core.Tests/
│   ├── Digital/
│   │   ├── Gates/
│   │   │   ├── InverterTests.cs
│   │   │   ├── ANDGateTests.cs
│   │   │   ├── ORGateTests.cs
│   │   │   ├── NANDGateTests.cs
│   │   │   ├── NORGateTests.cs
│   │   │   ├── XORGateTests.cs
│   │   │   └── XNORGateTests.cs
│   │   ├── Counters/
│   │   │   ├── Counter74HC161Tests.cs
│   │   │   └── Counter74HC163Tests.cs
│   │   ├── Adders/
│   │   │   ├── HalfAdderTests.cs
│   │   │   ├── FullAdderTests.cs
│   │   │   └── Adder74HC283Tests.cs
│   │   ├── ALU/
│   │   │   ├── ALU74LS181Tests.cs
│   │   │   └── CustomALUTests.cs
│   │   └── Integration/
│   │       └── DigitalIntegrationTests.cs
│   └── Core.Tests.csproj
└── Core.sln
```

### Core.csproj Updates

Add to existing Core.csproj:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>9.0</LangVersion>
    <Nullable>disable</Nullable>
    <RootNamespace>Core</RootNamespace>
    <AssemblyName>Core</AssemblyName>
  </PropertyGroup>

  <ItemGroup>
    <!-- Existing items -->
    <Compile Include="Circuit\ICircuitElement.cs" />
    <Compile Include="Circuit\CircuitModel.cs" />
    <Compile Include="Circuit\SolverContext.cs" />
    
    <!-- Digital IC items -->
    <Compile Include="Digital\DigitalIC.cs" />
    <Compile Include="Digital\DigitalICState.cs" />
    <Compile Include="Digital\DigitalSimulation.cs" />
    <Compile Include="Digital\Gates\*.cs" />
    <Compile Include="Digital\Counters\*.cs" />
    <Compile Include="Digital\Adders\*.cs" />
    <Compile Include="Digital\ALU\*.cs" />
  </ItemGroup>
</Project>
```

### Core.Tests.csproj Updates

Add to existing Core.Tests.csproj:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <LangVersion>9.0</LangVersion>
    <Nullable>disable</Nullable>
    <RootNamespace>Core.Tests</RootNamespace>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="NUnit" Version="3.14.0" />
    <PackageReference Include="NUnit3TestAdapter" Version="4.5.0" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Core\Core.csproj" />
  </ItemGroup>

  <ItemGroup>
    <!-- Digital IC tests -->
    <Compile Include="Digital\Gates\*.cs" />
    <Compile Include="Digital\Counters\*.cs" />
    <Compile Include="Digital\Adders\*.cs" />
    <Compile Include="Digital\ALU\*.cs" />
    <Compile Include="Digital\Integration\*.cs" />
  </ItemGroup>
</Project>
```

---

## Implementation Checklist

### Counter Devices
- [ ] Implement 74HC161 with asynchronous clear
- [ ] Implement 74HC163 with synchronous clear
- [ ] Test counting sequence (0-15)
- [ ] Test parallel load functionality
- [ ] Test clear operations
- [ ] Test terminal count output
- [ ] Test enable inputs (CEP, CET)

### Adder Devices
- [ ] Implement Half Adder
- [ ] Implement Full Adder
- [ ] Implement 74HC283 4-bit adder
- [ ] Test all truth table combinations
- [ ] Test carry propagation
- [ ] Test overflow conditions

### ALU Device
- [ ] Implement 74LS181 arithmetic operations
- [ ] Implement 74LS181 logic operations
- [ ] Test all 16 arithmetic operations
- [ ] Test all 16 logic operations
- [ ] Test comparator outputs
- [ ] Test carry generation/propagation
- [ ] Consider custom ALU implementation

### Testing
- [ ] Create unit tests for each device
- [ ] Create integration tests
- [ ] Achieve >90% code coverage
- [ ] Add performance benchmarks

---

## Next Steps

1. Set up the project structure
2. Implement the base `DigitalIC` class
3. Implement devices in order of complexity:
   - Half Adder → Full Adder → 74HC283
   - 74HC161 → 74HC163
   - 74LS181 ALU
4. Write unit tests alongside implementation
5. Create example demonstrations
6. Document API and usage

---

## References

- 74HC161/163 Datasheets: NXP Semiconductor
- 74HC283 Datasheet: Texas Instruments
- 74LS181 Datasheet: Fairchild Semiconductor
- "Digital Design and Computer Architecture" by Harris & Harris
- IEEE Standard for VHDL (for reference on digital simulation)
