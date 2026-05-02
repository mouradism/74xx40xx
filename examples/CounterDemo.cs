using System;
using DigitalIC.Counters;

namespace DigitalIC.Examples
{
    /// <summary>
    /// Example demonstrating counter usage
    /// </summary>
    public class CounterDemo
    {
        public void Run()
        {
            Console.WriteLine("=== Digital IC Counter Demo ===\n");

            // 74HC161 Counter Demo (Asynchronous Clear)
            Console.WriteLine("74HC161 Counter (Asynchronous Clear):");
            var counter161 = new Counter74HC161();
            counter161.SetInput("CEP", true);
            counter161.SetInput("CET", true);

            Console.WriteLine("  Counting from 0 to 15:");
            for (int i = 0; i <= 15; i++)
            {
                var state = counter161.GetState();
                Console.WriteLine($"  Count: {state.InternalState["count"]:D4} (Q3={counter161.GetOutput("Q3")} Q2={counter161.GetOutput("Q2")} Q1={counter161.GetOutput("Q1")} Q0={counter161.GetOutput("Q0")}) TC={counter161.GetOutput("TC")}");

                counter161.SetInput("CLK", false);
                counter161.Update();
                counter161.SetInput("CLK", true);
                counter161.Update();
            }

            // Test asynchronous clear
            Console.WriteLine("\n  Testing asynchronous clear:");
            counter161.SetInput("CLR_N", false);
            counter161.Update();
            var clearState = counter161.GetState();
            Console.WriteLine($"  After clear: Count = {clearState.InternalState["count"]}");

            // 74HC163 Counter Demo (Synchronous Clear)
            Console.WriteLine("\n74HC163 Counter (Synchronous Clear):");
            var counter163 = new Counter74HC163();
            counter163.SetInput("CEP", true);
            counter163.SetInput("CET", true);

            Console.WriteLine("  Counting from 0 to 5:");
            for (int i = 0; i <= 5; i++)
            {
                var state = counter163.GetState();
                Console.WriteLine($"  Count: {state.InternalState["count"]:D4}");

                counter163.SetInput("CLK", false);
                counter163.Update();
                counter163.SetInput("CLK", true);
                counter163.Update();
            }

            // Test synchronous clear
            Console.WriteLine("\n  Testing synchronous clear:");
            counter163.SetInput("CLR_N", false);
            counter163.Update();
            var clearStateBefore = counter163.GetState();
            Console.WriteLine($"  Before clock edge: Count = {clearStateBefore.InternalState["count"]}");
            
            counter163.SetInput("CLK", false);
            counter163.Update();
            counter163.SetInput("CLK", true);
            counter163.Update();
            var clearStateAfter = counter163.GetState();
            Console.WriteLine($"  After clock edge: Count = {clearStateAfter.InternalState["count"]}");

            Console.WriteLine("\n=== Demo Complete ===");
        }
    }
}
