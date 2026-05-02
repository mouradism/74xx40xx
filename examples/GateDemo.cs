using System;
using DigitalIC.Gates;

namespace DigitalIC.Examples
{
    /// <summary>
    /// Example demonstrating basic logic gate usage
    /// </summary>
    public class GateDemo
    {
        public void Run()
        {
            Console.WriteLine("=== Digital IC Gate Demo ===\n");

            // AND Gate Demo
            Console.WriteLine("AND Gate (4081):");
            var andGate = new ANDGate4081();
            andGate.SetInput("A1", true);
            andGate.SetInput("B1", true);
            andGate.Update();
            Console.WriteLine($"  A1=1, B1=1 => Y1={andGate.GetOutput("Y1")}");

            andGate.SetInput("A1", false);
            andGate.Update();
            Console.WriteLine($"  A1=0, B1=1 => Y1={andGate.GetOutput("Y1")}");

            // OR Gate Demo
            Console.WriteLine("\nOR Gate (4071):");
            var orGate = new ORGate4071();
            orGate.SetInput("A1", true);
            orGate.SetInput("B1", false);
            orGate.Update();
            Console.WriteLine($"  A1=1, B1=0 => Y1={orGate.GetOutput("Y1")}");

            // NOT Gate Demo
            Console.WriteLine("\nNOT Gate (4049):");
            var notGate = new Inverter4049();
            notGate.SetInput("A1", true);
            notGate.Update();
            Console.WriteLine($"  A1=1 => Y1={notGate.GetOutput("Y1")}");

            // NAND Gate Demo
            Console.WriteLine("\nNAND Gate (4011):");
            var nandGate = new NANDGate4011();
            nandGate.SetInput("A1", true);
            nandGate.SetInput("B1", true);
            nandGate.Update();
            Console.WriteLine($"  A1=1, B1=1 => Y1={nandGate.GetOutput("Y1")}");

            // XOR Gate Demo
            Console.WriteLine("\nXOR Gate (4030):");
            var xorGate = new XORGate4030();
            xorGate.SetInput("A1", true);
            xorGate.SetInput("B1", false);
            xorGate.Update();
            Console.WriteLine($"  A1=1, B1=0 => Y1={xorGate.GetOutput("Y1")}");

            Console.WriteLine("\n=== Demo Complete ===");
        }
    }
}
