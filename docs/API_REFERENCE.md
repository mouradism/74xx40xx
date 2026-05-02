# Digital IC Library API Reference

This document provides API reference for the Digital IC library implemented in C#.

## Table of Contents
1. [Base Classes](#base-classes)
2. [Simulation Engine](#simulation-engine)
3. [Logic Gates](#logic-gates)
4. [Counters](#counters)
5. [Adders](#adders)
6. [ALU](#alu)

---

## Base Classes

### DigitalIC

Abstract base class for all digital IC devices.

```csharp
namespace DigitalIC
{
    public abstract class DigitalIC
    {
        public enum ICFamily { CMOS, TTL }
        public ICFamily Family { get; protected set; }
        public double PropagationDelayNs { get; protected set; }
        
        public abstract void Update();
        public abstract void Reset();
        
        public void SetInput(string pinName, bool value);
        public bool GetInput(string pinName);
        public bool GetOutput(string pinName);
        public DigitalICState GetState();
        public IEnumerable<string> GetInputPins();
        public IEnumerable<string> GetOutputPins();
    }
}
```

**Methods:**
- `Update()`: Update outputs based on inputs and internal state
- `Reset()`: Reset device to initial state
- `SetInput(string pinName, bool value)`: Set input pin value
- `GetInput(string pinName)`: Get input pin value
- `GetOutput(string pinName)`: Get output pin value
- `GetState()`: Return current state for debugging/testing
- `GetInputPins()`: Get all input pin names
- `GetOutputPins()`: Get all output pin names

### DigitalICState

Snapshot of digital IC state for testing/debugging.

```csharp
namespace DigitalIC
{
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

## Simulation Engine

### DigitalSimulation

Digital simulation engine for managing and simulating digital IC devices.

```csharp
namespace DigitalIC
{
    public class DigitalSimulation
    {
        public DigitalSimulation();
        public double CurrentTime { get; }
        public int DeviceCount { get; }
        
        public void AddDevice(DigitalIC device);
        public bool RemoveDevice(DigitalIC device);
        public DigitalIC GetDevice(string name);
        public IReadOnlyList<DigitalIC> GetDevices();
        public void Step();
        public void Run(int steps);
        public void Reset();
    }
}
```

**Methods:**
- `AddDevice(DigitalIC device)`: Add a device to the simulation
- `RemoveDevice(DigitalIC device)`: Remove a device from the simulation
- `GetDevice(string name)`: Get a device by name
- `GetDevices()`: Get all devices
- `Step()`: Execute a single simulation step
- `Run(int steps)`: Run simulation for N steps
- `Reset()`: Reset all devices to initial state

---

## Logic Gates

### NOT Gates

#### Inverter4049
```csharp
namespace DigitalIC.Gates
{
    public class Inverter4049 : DigitalIC
    {
        public Inverter4049();  // 6 inverters, CMOS
        // Inputs: A1-A6
        // Outputs: Y1-Y6
    }
}
```

#### Inverter7404
```csharp
namespace DigitalIC.Gates
{
    public class Inverter7404 : DigitalIC
    {
        public Inverter7404();  // 6 inverters, TTL
        // Inputs: A1-A6
        // Outputs: Y1-Y6
    }
}
```

### AND Gates

#### ANDGate4081
```csharp
namespace DigitalIC.Gates
{
    public class ANDGate4081 : DigitalIC
    {
        public ANDGate4081();  // 4x 2-input AND, CMOS
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

#### ANDGate7411
```csharp
namespace DigitalIC.Gates
{
    public class ANDGate7411 : DigitalIC
    {
        public ANDGate7411();  // 3x 3-input AND, TTL
        // Inputs: A1-A3, B1-B3, C1-C3
        // Outputs: Y1-Y3
    }
}
```

#### ANDGate7421
```csharp
namespace DigitalIC.Gates
{
    public class ANDGate7421 : DigitalIC
    {
        public ANDGate7421();  // 2x 4-input AND, TTL
        // Inputs: A1-A2, B1-B2, C1-C2, D1-D2
        // Outputs: Y1-Y2
    }
}
```

### OR Gates

#### ORGate4071
```csharp
namespace DigitalIC.Gates
{
    public class ORGate4071 : DigitalIC
    {
        public ORGate4071();  // 4x 2-input OR, CMOS
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

#### ORGate7432
```csharp
namespace DigitalIC.Gates
{
    public class ORGate7432 : DigitalIC
    {
        public ORGate7432();  // 4x 2-input OR, TTL
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

### NAND Gates

#### NANDGate4011
```csharp
namespace DigitalIC.Gates
{
    public class NANDGate4011 : DigitalIC
    {
        public NANDGate4011();  // 4x 2-input NAND, CMOS
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

#### NANDGate7400, NANDGate7410, NANDGate7420
```csharp
namespace DigitalIC.Gates
{
    public class NANDGate7400 : DigitalIC  // 4x 2-input NAND, TTL
    public class NANDGate7410 : DigitalIC  // 3x 3-input NAND, TTL
    public class NANDGate7420 : DigitalIC  // 2x 4-input NAND, TTL
}
```

### NOR Gates

#### NORGate4001
```csharp
namespace DigitalIC.Gates
{
    public class NORGate4001 : DigitalIC
    {
        public NORGate4001();  // 4x 2-input NOR, CMOS
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

#### NORGate7402
```csharp
namespace DigitalIC.Gates
{
    public class NORGate7402 : DigitalIC
    {
        public NORGate7402();  // 4x 2-input NOR, TTL
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

### XOR Gates

#### XORGate4030
```csharp
namespace DigitalIC.Gates
{
    public class XORGate4030 : DigitalIC
    {
        public XORGate4030();  // 4x 2-input XOR, CMOS
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

#### XORGate7486
```csharp
namespace DigitalIC.Gates
{
    public class XORGate7486 : DigitalIC
    {
        public XORGate7486();  // 4x 2-input XOR, TTL
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

### XNOR Gates

#### XNORGate4077
```csharp
namespace DigitalIC.Gates
{
    public class XNORGate4077 : DigitalIC
    {
        public XNORGate4077();  // 4x 2-input XNOR, CMOS
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

#### XNORGate74266
```csharp
namespace DigitalIC.Gates
{
    public class XNORGate74266 : DigitalIC
    {
        public XNORGate74266();  // 4x 2-input XNOR, TTL
        // Inputs: A1-A4, B1-B4
        // Outputs: Y1-Y4
    }
}
```

### Buffer Gates

#### Buffer4050
```csharp
namespace DigitalIC.Gates
{
    public class Buffer4050 : DigitalIC
    {
        public Buffer4050();  // 6 buffers, CMOS
        // Inputs: A1-A6
        // Outputs: Y1-Y6
    }
}
```

#### Buffer7407
```csharp
namespace DigitalIC.Gates
{
    public class Buffer7407 : DigitalIC
    {
        public Buffer7407();  // 6 buffers, TTL
        // Inputs: A1-A6
        // Outputs: Y1-Y6
    }
}
```

---

## Counters

### Counter74HC161
```csharp
namespace DigitalIC.Counters
{
    public class Counter74HC161 : DigitalIC
    {
        public Counter74HC161();  // 4-bit counter with async clear
        // Inputs: CLK, CLR_N, LOAD_N, CEP, CET, D0-D3
        // Outputs: Q0-Q3, TC
    }
}
```

**Features:**
- 4-bit synchronous binary counter
- Asynchronous clear (CLR_N)
- Parallel load (LOAD_N)
- Count enable (CEP, CET)
- Terminal count output (TC)

### Counter74HC163
```csharp
namespace DigitalIC.Counters
{
    public class Counter74HC163 : DigitalIC
    {
        public Counter74HC163();  // 4-bit counter with sync clear
        // Inputs: CLK, CLR_N, LOAD_N, CEP, CET, D0-D3
        // Outputs: Q0-Q3, TC
    }
}
```

**Features:**
- 4-bit synchronous binary counter
- Synchronous clear (CLR_N)
- Parallel load (LOAD_N)
- Count enable (CEP, CET)
- Terminal count output (TC)

---

## Adders

### HalfAdder
```csharp
namespace DigitalIC.Adders
{
    public class HalfAdder : DigitalIC
    {
        public HalfAdder();
        // Inputs: A, B
        // Outputs: Sum, Carry
    }
}
```

**Truth Table:**
| A | B | Sum | Carry |
|---|---|-----|-------|
| 0 | 0 | 0   | 0     |
| 0 | 1 | 1   | 0     |
| 1 | 0 | 1   | 0     |
| 1 | 1 | 0   | 1     |

### FullAdder
```csharp
namespace DigitalIC.Adders
{
    public class FullAdder : DigitalIC
    {
        public FullAdder();
        // Inputs: A, B, Cin
        // Outputs: Sum, Cout
    }
}
```

**Truth Table:**
| A | B | Cin | Sum | Cout |
|---|---|-----|-----|------|
| 0 | 0 | 0   | 0   | 0    |
| 0 | 0 | 1   | 1   | 0    |
| 0 | 1 | 0   | 1   | 0    |
| 0 | 1 | 1   | 0   | 1    |
| 1 | 0 | 0   | 1   | 0    |
| 1 | 0 | 1   | 0   | 1    |
| 1 | 1 | 0   | 0   | 1    |
| 1 | 1 | 1   | 1   | 1    |

### Adder74HC283
```csharp
namespace DigitalIC.Adders
{
    public class Adder74HC283 : DigitalIC
    {
        public Adder74HC283();  // 4-bit binary full adder
        // Inputs: A0-A3, B0-B3, C0
        // Outputs: S0-S3, C4
    }
}
```

**Features:**
- 4-bit binary full adder
- Fast carry look-ahead
- Carry in (C0) and carry out (C4)

---

## ALU

### ALU74LS181
```csharp
namespace DigitalIC.ALU
{
    public class ALU74LS181 : DigitalIC
    {
        public ALU74LS181();  // 4-bit arithmetic logic unit
        // Inputs: A0-A3, B0-B3, S0-S3, M, Cn, OE
        // Outputs: F0-F3, Cn4, A_EQ_B, P, G
    }
}
```

**Features:**
- 16 arithmetic operations
- 16 logic operations
- Mode select (M: 0=arithmetic, 1=logic)
- Function select (S0-S3)
- Carry in/out
- Comparator outputs (A=B, P, G)

**Operation Table (selected):**
| S3 | S2 | S1 | S0 | Arithmetic (M=0) | Logic (M=1) |
|----|----|----|----|-------------------|---------------|
| 0  | 0  | 0  | 0  | F = A            | F = A'        |
| 0  | 0  | 0  | 1  | F = A + B        | F = (A+B)'    |
| 0  | 0  | 1  | 0  | F = A + B'       | F = A'B       |
| 0  | 1  | 1  | 0  | F = A - B - 1    | F = A'B'      |
| 1  | 0  | 1  | 0  | F = A + B        | F = A+B        |

---

## Usage Examples

### Basic Gate Usage
```csharp
using DigitalIC.Gates;

var andGate = new ANDGate4081();
andGate.SetInput("A1", true);
andGate.SetInput("B1", true);
andGate.Update();
bool output = andGate.GetOutput("Y1");  // true
```

### Counter Usage
```csharp
using DigitalIC.Counters;

var counter = new Counter74HC161();
counter.SetInput("CEP", true);
counter.SetInput("CET", true);

// Clock pulses
counter.SetInput("CLK", false);
counter.Update();
counter.SetInput("CLK", true);
counter.Update();
```

### Simulation Engine Usage
```csharp
using DigitalIC;
using DigitalIC.Gates;

var sim = new DigitalSimulation();
var andGate = new ANDGate4081();
var orGate = new ORGate4071();

sim.AddDevice(andGate);
sim.AddDevice(orGate);
sim.Step();  // Update all devices once
sim.Run(10);  // Run 10 simulation steps
```

---

## Building the Library

### Requirements
- .NET 8.0 or later
- C# 9.0 or later

### Build Commands
```bash
# Build the library
dotnet build src/DigitalIC/DigitalIC.csproj

# Run tests
dotnet test tests/DigitalIC.Tests/DigitalIC.Tests.csproj

# Run examples
dotnet run --project examples/GateDemo.cs
dotnet run --project examples/CounterDemo.cs
dotnet run --project examples/AdderDemo.cs
dotnet run --project examples/ALUDemo.cs
```

---

## Integration with VlLab

The local implementation is designed for eventual integration into VlLab's analog simulation framework. The integration approach would involve:

1. Creating adapter classes that implement VlLab's `ICircuitElement` interface
2. Implementing voltage-to-logic and logic-to-voltage converters
3. Wrapping digital ICs to interface with the MNA solver

See `ARCHITECTURE_DESIGN.md` for detailed integration strategy.
