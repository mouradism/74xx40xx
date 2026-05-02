using System;
using DigitalIC.Adders;

namespace DigitalIC.Examples
{
    /// <summary>
    /// Example demonstrating adder usage
    /// </summary>
    public class AdderDemo
    {
        public void Run()
        {
            Console.WriteLine("=== Digital IC Adder Demo ===\n");

            // Half Adder Demo
            Console.WriteLine("Half Adder:");
            var halfAdder = new HalfAdder();
            
            Console.WriteLine("  Truth Table:");
            Console.WriteLine("  A  B  | Sum  Carry");
            Console.WriteLine("  ------|-----------");
            
            halfAdder.SetInput("A", false);
            halfAdder.SetInput("B", false);
            halfAdder.Update();
            Console.WriteLine($"  0  0  |  {halfAdder.GetOutput("Sum")}    {halfAdder.GetOutput("Carry")}");
            
            halfAdder.SetInput("A", false);
            halfAdder.SetInput("B", true);
            halfAdder.Update();
            Console.WriteLine($"  0  1  |  {halfAdder.GetOutput("Sum")}    {halfAdder.GetOutput("Carry")}");
            
            halfAdder.SetInput("A", true);
            halfAdder.SetInput("B", false);
            halfAdder.Update();
            Console.WriteLine($"  1  0  |  {halfAdder.GetOutput("Sum")}    {halfAdder.GetOutput("Carry")}");
            
            halfAdder.SetInput("A", true);
            halfAdder.SetInput("B", true);
            halfAdder.Update();
            Console.WriteLine($"  1  1  |  {halfAdder.GetOutput("Sum")}    {halfAdder.GetOutput("Carry")}");

            // Full Adder Demo
            Console.WriteLine("\nFull Adder:");
            var fullAdder = new FullAdder();
            
            Console.WriteLine("  Adding 1 + 1 + 1:");
            fullAdder.SetInput("A", true);
            fullAdder.SetInput("B", true);
            fullAdder.SetInput("Cin", true);
            fullAdder.Update();
            Console.WriteLine($"  Sum = {fullAdder.GetOutput("Sum")}, Carry Out = {fullAdder.GetOutput("Cout")}");

            // 74HC283 4-bit Adder Demo
            Console.WriteLine("\n74HC283 4-bit Adder:");
            var adder283 = new Adder74HC283();
            
            // 5 + 10 = 15
            adder283.SetInput("A0", true);
            adder283.SetInput("A1", false);
            adder283.SetInput("A2", true);
            adder283.SetInput("A3", false);  // 5
            adder283.SetInput("B0", false);
            adder283.SetInput("B1", true);
            adder283.SetInput("B2", false);
            adder283.SetInput("B3", true);  // 10
            adder283.SetInput("C0", false);
            adder283.Update();
            
            Console.WriteLine("  5 + 10 = 15:");
            Console.WriteLine($"  S3={adder283.GetOutput("S3")} S2={adder283.GetOutput("S2")} S1={adder283.GetOutput("S1")} S0={adder283.GetOutput("S0")} C4={adder283.GetOutput("C4")}");

            // 15 + 1 = 16 (overflow)
            adder283.SetInput("A0", true);
            adder283.SetInput("A1", true);
            adder283.SetInput("A2", true);
            adder283.SetInput("A3", true);  // 15
            adder283.SetInput("B0", true);
            adder283.SetInput("B1", false);
            adder283.SetInput("B2", false);
            adder283.SetInput("B3", false);  // 1
            adder283.Update();
            
            Console.WriteLine("  15 + 1 = 16 (overflow):");
            Console.WriteLine($"  S3={adder283.GetOutput("S3")} S2={adder283.GetOutput("S2")} S1={adder283.GetOutput("S1")} S0={adder283.GetOutput("S0")} C4={adder283.GetOutput("C4")}");

            Console.WriteLine("\n=== Demo Complete ===");
        }
    }
}
