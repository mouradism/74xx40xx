using System;
using System.Collections.Generic;
using DigitalIC;
using DigitalIC.Gates;
using DigitalIC.Counters;
using DigitalIC.Adders;
using DigitalIC.ALU;

namespace DigitalIC.Examples
{
    /// <summary>
    /// Interactive console UI for digital IC simulation
    /// </summary>
    public class InteractiveUI
    {
        private DigitalIC _currentDevice;
        private DigitalSimulation _simulation;

        public void Run()
        {
            Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("        Digital IC Interactive Simulator v1.0               ");
            Console.WriteLine("==============================================================");
            Console.WriteLine();

            _simulation = new DigitalSimulation();

            while (true)
            {
                ShowMainMenu();
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SelectDevice();
                        break;
                    case "2":
                        if (_currentDevice != null)
                            DeviceMenu();
                        else
                            Console.WriteLine("No device selected. Please select a device first.");
                        break;
                    case "3":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ShowMainMenu()
        {
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine($"Current Device: {(_currentDevice != null ? _currentDevice.GetState().Name : "None")}");
            Console.WriteLine();
            Console.WriteLine("1. Select Device");
            Console.WriteLine("2. Device Menu" + (_currentDevice != null ? " (Available)" : " (Select device first)"));
            Console.WriteLine("3. Exit");
            Console.WriteLine();
            Console.Write("Select option: ");
        }

        private void SelectDevice()
        {
            Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("                    Select Device                            ");
            Console.WriteLine("==============================================================");
            Console.WriteLine();

            Console.WriteLine("LOGIC GATES");
            Console.WriteLine("────────────");
            Console.WriteLine("  1.  Inverter4049 (CMOS NOT)");
            Console.WriteLine("  2.  Inverter7404 (TTL NOT)");
            Console.WriteLine("  3.  ANDGate4081 (CMOS AND)");
            Console.WriteLine("  4.  ORGate4071 (CMOS OR)");
            Console.WriteLine("  5.  NANDGate4011 (CMOS NAND)");
            Console.WriteLine("  6.  NORGate4001 (CMOS NOR)");
            Console.WriteLine("  7.  XORGate4030 (CMOS XOR)");
            Console.WriteLine("  8.  XNORGate4077 (CMOS XNOR)");
            Console.WriteLine("  9.  Buffer4050 (CMOS Buffer)");

            Console.WriteLine();
            Console.WriteLine("COUNTERS");
            Console.WriteLine("────────");
            Console.WriteLine(" 10.  Counter74HC161 (Async Clear)");
            Console.WriteLine(" 11.  Counter74HC163 (Sync Clear)");

            Console.WriteLine();
            Console.WriteLine("ADDERS");
            Console.WriteLine("──────");
            Console.WriteLine(" 12.  HalfAdder");
            Console.WriteLine(" 13.  FullAdder");
            Console.WriteLine(" 14.  Adder74HC283 (4-bit)");

            Console.WriteLine();
            Console.WriteLine("ALU");
            Console.WriteLine("───");
            Console.WriteLine(" 15.  ALU74LS181");

            Console.WriteLine();
            Console.WriteLine("  0.  Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select device: ");

            var choice = Console.ReadLine();

            _currentDevice = choice switch
            {
                "1" => new Inverter4049(),
                "2" => new Inverter7404(),
                "3" => new ANDGate4081(),
                "4" => new ORGate4071(),
                "5" => new NANDGate4011(),
                "6" => new NORGate4001(),
                "7" => new XORGate4030(),
                "8" => new XNORGate4077(),
                "9" => new Buffer4050(),
                "10" => new Counter74HC161(),
                "11" => new Counter74HC163(),
                "12" => new HalfAdder(),
                "13" => new FullAdder(),
                "14" => new Adder74HC283(),
                "15" => new ALU74LS181(),
                "0" => null,
                _ => _currentDevice
            };

            if (_currentDevice != null)
            {
                _simulation.AddDevice(_currentDevice);
                Console.WriteLine($"\nSelected: {_currentDevice.GetState().Name}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        private void DeviceMenu()
        {
            while (true)
            {
                Console.Clear();
                ShowDeviceState();
                Console.WriteLine();
                Console.WriteLine("DEVICE MENU");
                Console.WriteLine("───────────");
                Console.WriteLine("1. Toggle Input");
                Console.WriteLine("2. Update Simulation");
                Console.WriteLine("3. Reset Device");
                Console.WriteLine("4. Show Truth Table (if applicable)");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Select option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ToggleInput();
                        break;
                    case "2":
                        _simulation.Step();
                        Console.WriteLine("\nSimulation updated!");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "3":
                        _currentDevice.Reset();
                        Console.WriteLine("\nDevice reset!");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "4":
                        ShowTruthTable();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void ShowDeviceState()
        {
            var state = _currentDevice.GetState();
            Console.WriteLine("==============================================================");
            Console.WriteLine($"  Device: {state.Name}");
            Console.WriteLine($"  Family: {_currentDevice.Family} | Delay: {_currentDevice.PropagationDelayNs}ns");
            Console.WriteLine("==============================================================");
            Console.WriteLine();
            Console.WriteLine("INPUTS:");
            Console.WriteLine("-------");
            foreach (var input in state.Inputs)
            {
                Console.WriteLine($"  {input.Key} = {(input.Value ? "1 (HIGH)" : "0 (LOW)")}");
            }
            Console.WriteLine();
            Console.WriteLine("OUTPUTS:");
            Console.WriteLine("--------");
            foreach (var output in state.Outputs)
            {
                Console.WriteLine($"  {output.Key} = {(output.Value ? "1 (HIGH)" : "0 (LOW)")}");
            }
        }

        private void ToggleInput()
        {
            var state = _currentDevice.GetState();
            var inputs = new List<string>(state.Inputs.Keys);

            Console.WriteLine("Select input to toggle:");
            for (int i = 0; i < inputs.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {inputs[i]} (current: {state.Inputs[inputs[i]]})");
            }
            Console.WriteLine("  0. Cancel");
            Console.WriteLine();
            Console.Write("Select input: ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= inputs.Count)
            {
                var inputName = inputs[choice - 1];
                var currentValue = _currentDevice.GetInput(inputName);
                _currentDevice.SetInput(inputName, !currentValue);
                Console.WriteLine($"\n{inputName} toggled to {!currentValue}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        private void ShowTruthTable()
        {
            Console.Clear();
            Console.WriteLine("TRUTH TABLE");
            Console.WriteLine("────────────");
            Console.WriteLine();
            
            // Only show truth tables for simple gates
            if (_currentDevice is Inverter4049 || _currentDevice is Inverter7404)
            {
                Console.WriteLine(" A | Y ");
                Console.WriteLine("───|───");
                Console.WriteLine(" 0 | 1 ");
                Console.WriteLine(" 1 | 0 ");
            }
            else if (_currentDevice is ANDGate4081 || _currentDevice is ORGate4071 || 
                     _currentDevice is NANDGate4011 || _currentDevice is NORGate4001 ||
                     _currentDevice is XORGate4030 || _currentDevice is XNORGate4077)
            {
                Console.WriteLine(" A | B | Y ");
                Console.WriteLine("───|───|───");
                Console.WriteLine(" 0 | 0 | " + GetGateOutput("A", "B", _currentDevice));
                Console.WriteLine(" 0 | 1 | " + GetGateOutput("A", "B", _currentDevice));
                Console.WriteLine(" 1 | 0 | " + GetGateOutput("A", "B", _currentDevice));
                Console.WriteLine(" 1 | 1 | " + GetGateOutput("A", "B", _currentDevice));
            }
            else
            {
                Console.WriteLine("Truth table not available for this device.");
            }
            
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private string GetGateOutput(string a, string b, DigitalIC device)
        {
            device.SetInput("A1", a == "1");
            device.SetInput("B1", b == "1");
            device.Update();
            return device.GetOutput("Y1") ? "1" : "0";
        }

        public static void Main(string[] args)
        {
            var ui = new InteractiveUI();
            ui.Run();
        }
    }
}
