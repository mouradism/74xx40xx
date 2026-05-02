# Digital IC Library - Curriculum Alignment Guide

## Overview

This document aligns the Digital IC library with standard digital electronics curriculum, providing learning objectives, lab experiments, and theory-to-practice mapping for educational use.

## Target Audience

- **Undergraduate Students**: Digital logic design courses
- **Technical Training**: Electronics technician programs
- **Self-Learners**: Hobbyists and makers
- **Educators**: Instructors teaching digital electronics

## Learning Objectives

### Module 1: Basic Logic Gates

**Learning Objectives**:
- Understand truth tables for basic logic functions
- Implement combinational logic circuits
- Analyze gate propagation delays
- Design simple logic circuits using gates

**Devices Covered**:
- NOT gates: 4049 (CMOS), 7404 (TTL)
- AND gates: 4081 (CMOS), 7411 (3-input), 7421 (4-input)
- OR gates: 4071 (CMOS), 7432 (TTL)
- NAND gates: 4011 (CMOS), 7400, 7410, 7420
- NOR gates: 4001 (CMOS), 7402 (TTL)
- XOR gates: 4030 (CMOS), 7486 (TTL)
- XNOR gates: 4077 (CMOS), 74266 (TTL)
- Buffer gates: 4050 (CMOS), 7407 (TTL)

**Lab Experiments**:
1. **Truth Table Verification**: Verify truth tables for all gate types
2. **Gate Cascading**: Build multi-stage logic circuits
3. **Delay Analysis**: Measure propagation delays in gate chains
4. **Logic Design**: Design a 2-input multiplexer using basic gates

**Theory-to-Practice Mapping**:
- Boolean algebra → Gate implementation
- Logic minimization → Circuit optimization
- Timing analysis → Propagation delay measurement

### Module 2: Sequential Logic

**Learning Objectives**:
- Understand flip-flop operation and timing
- Implement sequential circuits
- Analyze clock edge triggering
- Design counters and registers

**Devices Covered**:
- D Flip-Flops: 74HC74 (dual), 74HC273 (octal)
- JK Flip-Flops: 74HC76 (dual), 74HC112 (dual with clear)

**Lab Experiments**:
1. **Flip-Flop Truth Tables**: Verify D and JK flip-flop behavior
2. **Edge Triggering**: Test positive/negative edge triggering
3. **Asynchronous Control**: Test preset and clear functionality
4. **Counter Design**: Build a 4-bit counter using flip-flops

**Theory-to-Practice Mapping**:
- State machines → Flip-flop circuits
- Timing diagrams → Clock edge analysis
- Sequential design → Counter implementation

### Module 3: Counters

**Learning Objectives**:
- Understand synchronous counter operation
- Analyze count sequences and terminal counts
- Implement parallel load functionality
- Design cascaded counter systems

**Devices Covered**:
- Counter74HC161 (4-bit synchronous, async clear)
- Counter74HC163 (4-bit synchronous, sync clear)

**Lab Experiments**:
1. **Count Sequence**: Verify 0-15 count sequence
2. **Parallel Load**: Test parallel load operation
3. **Terminal Count**: Analyze carry output
4. **Counter Cascading**: Cascade two counters for 8-bit counting

**Theory-to-Practice Mapping**:
- Binary counting → Counter operation
- Synchronous design → Clock distribution
- System design → Counter cascading

### Module 4: Arithmetic Circuits

**Learning Objectives**:
- Understand binary addition principles
- Implement half and full adders
- Analyze carry propagation
- Design multi-bit adders

**Devices Covered**:
- HalfAdder
- FullAdder
- Adder74HC283 (4-bit binary full adder)

**Lab Experiments**:
1. **Half Adder**: Verify sum and carry outputs
2. **Full Adder**: Test 3-input addition
3. **4-Bit Addition**: Add two 4-bit numbers
4. **Overflow Detection**: Detect overflow conditions

**Theory-to-Practice Mapping**:
- Binary arithmetic → Adder circuits
- Carry propagation → Multi-bit addition
- Overflow detection → Sign extension

### Module 5: Arithmetic Logic Unit (ALU)

**Learning Objectives**:
- Understand ALU operation modes
- Implement arithmetic operations
- Implement logic operations
- Design ALU-based circuits

**Devices Covered**:
- ALU74LS181 (4-bit arithmetic logic unit)

**Lab Experiments**:
1. **Arithmetic Operations**: Test addition, subtraction, increment, decrement
2. **Logic Operations**: Test AND, OR, XOR, NOT operations
3. **Mode Switching**: Switch between arithmetic and logic modes
4. **Comparator**: Test A=B, P, G outputs

**Theory-to-Practice Mapping**:
- ALU design → Arithmetic/logic operations
- Function selection → Control signals
- Comparator design → Status outputs

### Module 6: Shift Registers

**Learning Objectives**:
- Understand shift register operation
- Implement serial-in/parallel-out (SIPO)
- Implement parallel-in/serial-out (PISO)
- Design universal shift registers

**Devices Covered**:
- ShiftRegister74HC164 (8-bit SIPO)
- ShiftRegister74HC165 (8-bit PISO)
- ShiftRegister74HC194 (4-bit universal)

**Lab Experiments**:
1. **Serial Shift**: Shift data serially through register
2. **Parallel Load**: Load parallel data into register
3. **Bidirectional Shift**: Test left/right shifting
4. **Data Conversion**: Convert serial to parallel data

**Theory-to-Practice Mapping**:
- Data shifting → Shift register operation
- Serial/parallel conversion → Data format conversion
- Universal design → Multi-mode operation

### Module 7: Multiplexers

**Learning Objectives**:
- Understand multiplexer operation
- Implement data selection circuits
- Design address decoding
- Implement bus switching

**Devices Covered**:
- Multiplexer74HC151 (8:1)
- Multiplexer74HC153 (dual 4:1)
- Multiplexer74HC157 (quad 2:1)

**Lab Experiments**:
1. **8:1 Multiplexer**: Select one of 8 inputs
2. **Dual 4:1**: Test independent multiplexer operation
3. **Quad 2:1**: Switch between 4 pairs of inputs
4. **Bus Switching**: Implement simple bus switching

**Theory-to-Practice Mapping**:
- Data selection → Multiplexer operation
- Address decoding → Select line control
- Bus architecture → Multi-bit selection

### Module 8: Decoders

**Learning Objectives**:
- Understand decoder operation
- Implement address decoding
- Design memory address decoders
- Implement display driving

**Devices Covered**:
- Decoder74HC138 (3-to-8)
- Decoder74HC139 (dual 2-to-4)
- Decoder74HC154 (4-to-16)

**Lab Experiments**:
1. **3-to-8 Decoder**: Decode 3-bit address to 8 outputs
2. **Dual 2-to-4**: Test independent decoder operation
3. **4-to-16 Decoder**: Decode 4-bit address to 16 outputs
4. **Memory Decoding**: Simulate memory address decoding

**Theory-to-Practice Mapping**:
- Address decoding → Decoder operation
- Memory organization → Address space
- Display driving → Output selection

## Lab Experiment Templates

### Template 1: Basic Gate Lab

**Objective**: Verify truth table for [Gate Type]

**Materials**:
- Digital IC library
- Test framework (NUnit)
- [Gate Type] device

**Procedure**:
1. Create device instance
2. Apply all input combinations
3. Record outputs
4. Compare with expected truth table
5. Analyze any discrepancies

**Questions**:
- What is the propagation delay of this gate?
- How would you cascade this gate?
- What is the difference between TTL and CMOS versions?

### Template 2: Sequential Circuit Lab

**Objective**: Design and test a [Circuit Type]

**Materials**:
- Digital IC library
- Clock generator
- [Relevant devices]

**Procedure**:
1. Design circuit diagram
2. Implement circuit using Digital IC library
3. Apply clock signal
4. Observe output sequence
5. Verify against expected behavior

**Questions**:
- What is the setup time requirement?
- How does clock frequency affect operation?
- What happens if the clock is too fast?

## Device Reference Guide

### Logic Gates

| Device | Type | Inputs | Outputs | Family |
|--------|------|--------|---------|--------|
| Inverter4049 | NOT | 1 | 1 | CMOS |
| Inverter7404 | NOT | 1 | 1 | TTL |
| ANDGate4081 | AND | 2 | 1 | CMOS |
| ANDGate7411 | AND | 3 | 1 | TTL |
| ANDGate7421 | AND | 4 | 1 | TTL |
| ORGate4071 | OR | 2 | 1 | CMOS |
| ORGate7432 | OR | 2 | 1 | TTL |
| NANDGate4011 | NAND | 2 | 1 | CMOS |
| NANDGate7400 | NAND | 2 | 1 | TTL |
| NANDGate7410 | NAND | 3 | 1 | TTL |
| NANDGate7420 | NAND | 4 | 1 | TTL |
| NORGate4001 | NOR | 2 | 1 | CMOS |
| NORGate7402 | NOR | 2 | 1 | TTL |
| XORGate4030 | XOR | 2 | 1 | CMOS |
| XORGate7486 | XOR | 2 | 1 | TTL |
| XNORGate4077 | XNOR | 2 | 1 | CMOS |
| XNORGate74266 | XNOR | 2 | 1 | TTL |
| Buffer4050 | Buffer | 1 | 1 | CMOS |
| Buffer7407 | Buffer | 1 | 1 | TTL |

### Sequential Logic

| Device | Type | Flip-Flops | Features | Family |
|--------|------|------------|----------|--------|
| DFlipFlop74HC74 | D | 2 (dual) | Preset, clear | CMOS |
| DFlipFlop74HC273 | D | 8 (octal) | Common clock, clear | CMOS |
| JKFlipFlop74HC76 | JK | 2 (dual) | Preset, clear | CMOS |
| JKFlipFlop74HC112 | JK | 2 (dual) | Preset, clear | CMOS |

### Counters

| Device | Type | Bits | Clear | Family |
|--------|------|------|-------|--------|
| Counter74HC161 | Synchronous | 4 | Async | CMOS |
| Counter74HC163 | Synchronous | 4 | Sync | CMOS |

### Adders

| Device | Type | Bits | Features |
|--------|------|------|----------|
| HalfAdder | Half | 1 | Sum, carry |
| FullAdder | Full | 1 | Sum, carry |
| Adder74HC283 | Full | 4 | Carry look-ahead |

### ALU

| Device | Operations | Bits | Features |
|--------|------------|------|----------|
| ALU74LS181 | 16 arithmetic, 16 logic | 4 | Comparator outputs |

### Shift Registers

| Device | Type | Bits | Features |
|--------|------|------|----------|
| ShiftRegister74HC164 | SIPO | 8 | Serial input, async clear |
| ShiftRegister74HC165 | PISO | 8 | Parallel load, shift |
| ShiftRegister74HC194 | Universal | 4 | Left/right shift, parallel load |

### Multiplexers

| Device | Type | Inputs | Outputs | Features |
|--------|------|--------|---------|----------|
| Multiplexer74HC151 | 8:1 | 8 | 1 + complement | Enable |
| Multiplexer74HC153 | Dual 4:1 | 4 per mux | 2 | Independent enables |
| Multiplexer74HC157 | Quad 2:1 | 2 per mux | 4 | Shared enable |

### Decoders

| Device | Type | Inputs | Outputs | Features |
|--------|------|--------|---------|----------|
| Decoder74HC138 | 3-to-8 | 3 | 8 | Multiple enables |
| Decoder74HC139 | Dual 2-to-4 | 2 per decoder | 4 per decoder | Independent enables |
| Decoder74HC154 | 4-to-16 | 4 | 16 | Multiple enables |

## Best Practices Guide

### 1. Device Initialization

**Best Practice**: Always reset devices before use

```csharp
var device = new ANDGate4081();
device.Reset(); // Initialize to known state
```

**Why**: Ensures consistent starting conditions

### 2. State Updates

**Best Practice**: Call Update() after changing inputs

```csharp
gate.SetInput("A", true);
gate.SetInput("B", false);
gate.Update(); // Propagate changes
bool output = gate.GetOutput("Y");
```

**Why**: Ensures state is computed before reading outputs

### 3. Sequential Device Timing

**Best Practice**: Create proper clock edges

```csharp
// Positive edge-triggered
ff.SetInput("CLK", false);
ff.Update();
ff.SetInput("CLK", true);
ff.Update();

// Negative edge-triggered
ff.SetInput("CLK", true);
ff.Update();
ff.SetInput("CLK", false);
ff.Update();
```

**Why**: Ensures edge detection works correctly

### 4. Active-Low Signals

**Best Practice**: Document active-low signals clearly

```csharp
// Enable is active-low (false = enabled)
decoder.SetInput("E_N", false);
```

**Why**: Prevents confusion about signal polarity

### 5. Testing Strategy

**Best Practice**: Test truth tables systematically

```csharp
// Test all input combinations
for (int a = 0; a <= 1; a++)
{
    for (int b = 0; b <= 1; b++)
    {
        gate.SetInput("A", a == 1);
        gate.SetInput("B", b == 1);
        gate.Update();
        bool expected = a && b;
        Assert.That(gate.GetOutput("Y"), Is.EqualTo(expected));
    }
}
```

**Why**: Ensures comprehensive coverage

## Tutorial: Using the Digital IC Library

### Step 1: Create a Device

```csharp
using DigitalIC.Gates;

var andGate = new ANDGate4081();
```

### Step 2: Set Inputs

```csharp
andGate.SetInput("A", true);
andGate.SetInput("B", false);
```

### Step 3: Update State

```csharp
andGate.Update();
```

### Step 4: Read Output

```csharp
bool output = andGate.GetOutput("Y");
Console.WriteLine($"Output: {output}");
```

### Step 5: Reset Device

```csharp
andGate.Reset();
```

## Example Circuits

### Example 1: 2-Bit Adder

```csharp
var halfAdder = new HalfAdder();
halfAdder.SetInput("A", true);
halfAdder.SetInput("B", true);
halfAdder.Update();

Console.WriteLine($"Sum: {halfAdder.GetOutput("Sum")}");   // false (0)
Console.WriteLine($"Carry: {halfAdder.GetOutput("Carry")}"); // true (1)
```

### Example 2: 4-Bit Counter

```csharp
var counter = new Counter74HC161();
counter.SetInput("CLR_N", true);  // Not clearing
counter.SetInput("LOAD_N", true); // Not loading
counter.SetInput("CEP", true);    // Enable count
counter.SetInput("CET", true);

// Clock the counter 16 times
for (int i = 0; i < 16; i++)
{
    counter.SetInput("CLK", true);
    counter.Update();
    counter.SetInput("CLK", false);
    counter.Update();
    
    Console.WriteLine($"Count: {counter.GetOutput("Q0")}{counter.GetOutput("Q1")}{counter.GetOutput("Q2")}{counter.GetOutput("Q3")}");
}
```

### Example 3: 8:1 Multiplexer

```csharp
var mux = new Multiplexer74HC151();

// Set data inputs
mux.SetInput("D0", true);
mux.SetInput("D1", false);
mux.SetInput("D2", true);
mux.SetInput("D3", false);
mux.SetInput("D4", true);
mux.SetInput("D5", false);
mux.SetInput("D6", true);
mux.SetInput("D7", false);

// Select input 2 (010)
mux.SetInput("S0", false);
mux.SetInput("S1", true);
mux.SetInput("S2", false);
mux.SetInput("E", true); // Enable
mux.Update();

Console.WriteLine($"Output: {mux.GetOutput("Y")}"); // Should be D2 (true)
```

## Assessment Rubrics

### Lab Report Rubric

| Criteria | Excellent | Good | Satisfactory | Needs Improvement |
|----------|-----------|------|--------------|------------------|
| Understanding of theory | Demonstrates deep understanding | Shows good understanding | Basic understanding | Lacks understanding |
| Circuit implementation | Correct and efficient | Correct but could be optimized | Mostly correct | Incorrect |
| Test results | Complete and accurate | Mostly complete | Some missing | Incomplete |
| Analysis | Insightful analysis | Good analysis | Basic analysis | Limited analysis |
| Documentation | Clear and comprehensive | Clear | Adequate | Unclear |

### Project Rubric

| Criteria | Excellent | Good | Satisfactory | Needs Improvement |
|----------|-----------|------|--------------|------------------|
| Design | Innovative and efficient | Well-designed | Functional design | Poor design |
| Implementation | Clean and efficient code | Functional code | Works with issues | Doesn't work |
| Testing | Comprehensive testing | Adequate testing | Minimal testing | No testing |
| Documentation | Excellent documentation | Good documentation | Basic documentation | Poor documentation |

## Resources

### Textbooks
- "Digital Design" by M. Morris Mano
- "Fundamentals of Digital Logic" by Brown and Vranesic
- "Digital Fundamentals" by Thomas Floyd

### Online Resources
- Digital IC datasheets (Texas Instruments, NXP)
- Logic circuit simulators (LogicCircuit, CircuitVerse)
- IEEE standards for digital logic

### Related Standards
- IEEE 91-1984: Graphic Symbols for Logic Functions
- IEC 60617: Graphical Symbols for Diagrams
- JEDEC standards for IC pinouts

## Conclusion

This Digital IC library provides a comprehensive set of devices aligned with standard digital electronics curriculum. The library enables:

- **Hands-on Learning**: Experiment with real digital IC behavior
- **Theory Validation**: Verify theoretical concepts through simulation
- **Design Practice**: Design and test digital circuits
- **Skill Development**: Develop digital design skills

The library is suitable for:
- **University Courses**: Digital logic design, computer architecture
- **Technical Training**: Electronics technician programs
- **Self-Study**: Individual learning and experimentation
- **Research**: Digital circuit research and development

For questions or support, refer to the main documentation or contact the development team.
