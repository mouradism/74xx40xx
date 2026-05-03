using DigitalIC.Gates;
using DigitalIC.VlLabIntegration;
using VlLab.Circuit;

namespace DigitalIC.VlLabIntegration.Examples
{
    /// <summary>
    /// Example: Digital gate circuit with analog input and output
    /// Demonstrates using digital gates with VlLab's analog simulation
    /// </summary>
    public class DigitalGateExample
    {
        public void Run()
        {
            // Create circuit model
            var model = new CircuitModel();
            model.GetNodeIndex("VCC");    // 5V supply
            model.GetNodeIndex("GND");    // Ground
            model.GetNodeIndex("IN");     // Input signal
            model.GetNodeIndex("MID");    // Intermediate node
            model.GetNodeIndex("OUT");    // Output signal
            model.BuildMatrix();

            // Create digital gates
            var inverter = new Inverter4049();
            var andGate = new ANDGate4081();
            var orGate = new ORGate4071();

            // Create adapters using factory methods
            var invAdapter = GateAdapters.Create4049Adapter(inverter, vdd: 5.0, vss: 0.0);
            var andAdapter = GateAdapters.Create4081Adapter(andGate, vdd: 5.0, vss: 0.0);
            var orAdapter = GateAdapters.Create4071Adapter(orGate, vdd: 5.0, vss: 0.0);

            // Setup adapters with circuit model
            invAdapter.Setup(model);
            andAdapter.Setup(model);
            orAdapter.Setup(model);

            // Connect gates to circuit nodes
            invAdapter.PinBridges["VCC"].SetNodeIndex(1);  // VCC node
            invAdapter.PinBridges["GND"].SetNodeIndex(2);  // GND node
            invAdapter.PinBridges["A1"].SetNodeIndex(3);   // Input node
            invAdapter.PinBridges["Y1"].SetNodeIndex(4);   // MID node

            andAdapter.PinBridges["VCC"].SetNodeIndex(1);  // VCC node
            andAdapter.PinBridges["GND"].SetNodeIndex(2);  // GND node
            andAdapter.PinBridges["A1"].SetNodeIndex(4);   // MID node
            andAdapter.PinBridges["B1"].SetNodeIndex(3);   // Input node
            andAdapter.PinBridges["Y1"].SetNodeIndex(5);   // MID2 node

            orAdapter.PinBridges["VCC"].SetNodeIndex(1);  // VCC node
            orAdapter.PinBridges["GND"].SetNodeIndex(2);  // GND node
            orAdapter.PinBridges["A1"].SetNodeIndex(5);   // MID2 node
            orAdapter.PinBridges["B1"].SetNodeIndex(3);   // Input node
            orAdapter.PinBridges["Y1"].SetNodeIndex(6);   // Output node

            // Create input source (sine wave)
            var inputSource = new SineVoltageSource("IN", "GND", 2.5, 1000.0);
            inputSource.Setup(model);

            // Create load resistor
            var loadResistor = new Resistor("OUT", "GND", 1000.0);
            loadResistor.Setup(model);

            // Simulation loop
            var solver = new Solver();
            for (double t = 0; t < 1e-3; t += 1e-6)
            {
                var ctx = new SolverContext { time = t, dt = 1e-6 };
                double[,] A = new double[7, 7];
                double[] z = new double[7];

                // Stamp components
                inputSource.Stamp(A, z, ctx);
                invAdapter.Stamp(A, z, ctx);
                andAdapter.Stamp(A, z, ctx);
                orAdapter.Stamp(A, z, ctx);
                loadResistor.Stamp(A, z, ctx);

                // Solve
                double[] solution = solver.Solve(A, z);

                // Accept solution and update digital state
                invAdapter.Accept(solution);
                andAdapter.Accept(solution);
                orAdapter.Accept(solution);

                // Get output state
                var state = orAdapter.GetDigitalState();
                System.Console.WriteLine($"Time: {t*1e6:F1}us, Output: {state.Outputs["Y1"]}");
            }
        }
    }
}
