# Digital IC Interactive Simulator

A console-based interactive UI for simulating digital integrated circuits from the 40xx (CMOS) and 74xx (TTL) families.

## Quick Start

### Running the Interactive UI

```bash
cd C:/Users/taha/Desktop/74xx40xx
dotnet run --project examples/InteractiveUI.cs
```

## Features

The interactive UI provides:

- **Device Selection**: Choose from 25+ digital IC devices
- **Interactive Input Control**: Toggle inputs in real-time
- **Live Output Display**: See outputs update as you simulate
- **Simulation Control**: Step through simulation updates
- **Device Reset**: Reset devices to initial state
- **Truth Tables**: View truth tables for logic gates

## Available Devices

### Logic Gates (CMOS - 40xx series)
- Inverter4049 (NOT gate)
- ANDGate4081 (2-input AND)
- ORGate4071 (2-input OR)
- NANDGate4011 (2-input NAND)
- NORGate4001 (2-input NOR)
- XORGate4030 (2-input XOR)
- XNORGate4077 (2-input XNOR)
- Buffer4050 (Buffer)

### Logic Gates (TTL - 74xx series)
- Inverter7404 (NOT gate)
- Additional gates available in the library

### Counters
- Counter74HC161 (4-bit counter with asynchronous clear)
- Counter74HC163 (4-bit counter with synchronous clear)

### Adders
- HalfAdder (1-bit adder)
- FullAdder (1-bit adder with carry)
- Adder74HC283 (4-bit binary adder)

### ALU
- ALU74LS181 (4-bit Arithmetic Logic Unit)

## Usage Guide

### Main Menu

When you start the UI, you'll see the main menu:

```
═══════════════════════════════════════════════════════════
MAIN MENU
═══════════════════════════════════════════════════════════
Current Device: None

1. Select Device
2. Device Menu (Select device first)
3. Exit
```

### Selecting a Device

1. Choose option `1` to select a device
2. Browse through the device categories:
   - Logic Gates (CMOS and TTL)
   - Counters
   - Adders
   - ALU
3. Enter the number of the device you want to use

### Device Menu

Once a device is selected, you can:

1. **Toggle Input** - Change input pin values
2. **Update Simulation** - Run a simulation step
3. **Reset Device** - Reset device to initial state
4. **Show Truth Table** - View truth table (for logic gates)
5. **Back to Main Menu** - Return to main menu

### Example: Testing an AND Gate

1. Select `1` (Select Device)
2. Choose `3` (ANDGate4081)
3. Select `2` (Device Menu)
4. Select `1` (Toggle Input)
5. Choose input `A1` to toggle it to HIGH (1)
6. Choose input `B1` to toggle it to HIGH (1)
7. Select `2` (Update Simulation)
8. View output Y1 - should be HIGH (1) since A1 AND B1 = 1

### Example: Testing a Counter

1. Select `1` (Select Device)
2. Choose `10` (Counter74HC161)
3. Select `2` (Device Menu)
4. Select `1` (Toggle Input)
5. Toggle `CEP` and `CET` to HIGH (1) to enable counting
6. Select `2` (Update Simulation)
7. Select `1` (Toggle Input)
8. Toggle `CLK` to HIGH (1), then LOW (0), then HIGH (1) - this is one clock cycle
9. Select `2` (Update Simulation) after each clock edge
10. Watch the count increase from 0 to 1 to 2, etc.

## Understanding the Display

### Input/Output States

```
INPUTS:
───────
  A1    = 0 (LOW)  
  B1    = 1 (HIGH) 

OUTPUTS:
────────
  Y1    = 0 (LOW) 
```

- **0 (LOW)**: Logic 0 / False
- **1 (HIGH)**: Logic 1 / True

### Device Information

```
Device: 4081
Family: CMOS | Delay: 50ns
```

- **Family**: CMOS or TTL - affects propagation delay and voltage levels
- **Delay**: Propagation delay in nanoseconds

## Tips

- For counters, you need to:
  1. Set `CEP` and `CET` to HIGH to enable counting
  2. Toggle `CLK` from LOW to HIGH to count
  3. Update simulation after each clock edge

- For adders, set the input bits (A0-A3, B0-B3) and update simulation to see the sum.

- For the ALU, you can:
  1. Set input values (A0-A3, B0-B3)
  2. Set function select (S0-S3)
  3. Set mode (M=0 for arithmetic, M=1 for logic)
  4. Update simulation to see results

## Running Other Examples

The library includes several example programs:

```bash
# Gate demonstration
dotnet run --project examples/GateDemo.cs

# Counter demonstration
dotnet run --project examples/CounterDemo.cs

# Adder demonstration
dotnet run --project examples/AdderDemo.cs

# ALU demonstration
dotnet run --project examples/ALUDemo.cs
```

## Building the Project

```bash
# Build the library
dotnet build src/DigitalIC/DigitalIC.csproj

# Run tests
dotnet test tests/DigitalIC.Tests/DigitalIC.Tests.csproj
```

## Project Structure

```
74xx40xx/
├── src/DigitalIC/          # Main library
│   ├── DigitalIC.cs        # Base class
│   ├── Gates/             # Logic gates
│   ├── Counters/          # Counter devices
│   ├── Adders/            # Adder devices
│   └── ALU/               # ALU device
├── tests/DigitalIC.Tests/ # Unit tests
├── examples/              # Example programs
│   └── InteractiveUI.cs   # Interactive UI
└── docs/                  # Documentation
```

## Next Steps

- Explore different IC devices
- Build simple circuits using multiple devices
- Refer to `API_REFERENCE.md` for detailed API documentation
- Check `ICsList.md` for a comprehensive list of available ICs

## Integration with VlLab

This local implementation is designed for eventual integration into VlLab's analog simulation framework. See `ARCHITECTURE_DESIGN.md` for details on the integration strategy.
