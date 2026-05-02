using System;
using DigitalIC.ALU;

namespace DigitalIC.Examples
{
    /// <summary>
    /// Example demonstrating ALU usage
    /// </summary>
    public class ALUDemo
    {
        public void Run()
        {
            Console.WriteLine("=== Digital IC ALU Demo ===\n");

            var alu = new ALU74LS181();
            
            // Arithmetic Addition
            Console.WriteLine("Arithmetic Mode (Addition):");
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
            alu.SetInput("Cn", false);
            alu.Update();
            
            Console.WriteLine($"  1 + 1 = {GetOutputValue(alu)}");
            Console.WriteLine($"  Carry out: {alu.GetOutput("Cn4")}");

            // Logic AND
            Console.WriteLine("\nLogic Mode (AND):");
            alu.SetInput("A0", true);
            alu.SetInput("A1", true);
            alu.SetInput("A2", false);
            alu.SetInput("A3", false);  // 3
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", true);
            alu.SetInput("B3", false);  // 5
            alu.SetInput("S0", false);
            alu.SetInput("S1", true);
            alu.SetInput("S2", true);
            alu.SetInput("S3", true);  // AND operation
            alu.SetInput("M", true);  // Logic mode
            alu.Update();
            
            Console.WriteLine($"  3 AND 5 = {GetOutputValue(alu)}");

            // Comparator
            Console.WriteLine("\nComparator (A == B):");
            alu.SetInput("A0", true);
            alu.SetInput("A1", false);
            alu.SetInput("A2", true);
            alu.SetInput("A3", false);  // 5
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", true);
            alu.SetInput("B3", false);  // 5
            alu.SetInput("M", true);
            alu.Update();
            
            Console.WriteLine($"  A == B: {alu.GetOutput("A_EQ_B")}");

            // A != B
            alu.SetInput("B0", false);
            alu.SetInput("B1", true);
            alu.SetInput("B2", false);
            alu.SetInput("B3", false);  // 2
            alu.Update();
            
            Console.WriteLine($"  5 == 2: {alu.GetOutput("A_EQ_B")}");

            // Subtraction (A - B)
            Console.WriteLine("\nArithmetic Mode (Subtraction):");
            alu.SetInput("A0", false);
            alu.SetInput("A1", false);
            alu.SetInput("A2", true);
            alu.SetInput("A3", true);  // 12
            alu.SetInput("B0", true);
            alu.SetInput("B1", false);
            alu.SetInput("B2", false);
            alu.SetInput("B3", false);  // 1
            alu.SetInput("S0", false);
            alu.SetInput("S1", true);
            alu.SetInput("S2", true);
            alu.SetInput("S3", false);  // Subtract operation
            alu.SetInput("M", false);  // Arithmetic mode
            alu.Update();
            
            Console.WriteLine($"  12 - 1 = {GetOutputValue(alu)}");

            Console.WriteLine("\n=== Demo Complete ===");
        }

        private static int GetOutputValue(ALU74LS181 alu)
        {
            int value = 0;
            if (alu.GetOutput("F0")) value |= 1;
            if (alu.GetOutput("F1")) value |= 2;
            if (alu.GetOutput("F2")) value |= 4;
            if (alu.GetOutput("F3")) value |= 8;
            return value;
        }
    }
}
