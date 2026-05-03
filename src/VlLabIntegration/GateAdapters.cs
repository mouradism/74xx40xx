using System;
using DigitalIC.Gates;
using VlLab.Core.Integration.Interfaces;

namespace DigitalIC.VlLabIntegration
{
    /// <summary>
    /// Convenience factory for creating VlLab adapters for specific gate types
    /// Provides simplified creation of adapters for common digital IC gates
    /// </summary>
    public static class GateAdapters
    {
        /// <summary>
        /// Create a VlLab adapter for a 4049 CMOS Inverter
        /// </summary>
        /// <param name="inverter">4049 inverter instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 4049</returns>
        public static DigitalICAdapter Create4049Adapter(Inverter4049 inverter, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(inverter, ICFamily.CMOS, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 4081 CMOS AND Gate
        /// </summary>
        /// <param name="andGate">4081 AND gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 4081</returns>
        public static DigitalICAdapter Create4081Adapter(ANDGate4081 andGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(andGate, ICFamily.CMOS, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 4071 CMOS OR Gate
        /// </summary>
        /// <param name="orGate">4071 OR gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 4071</returns>
        public static DigitalICAdapter Create4071Adapter(ORGate4071 orGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(orGate, ICFamily.CMOS, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 7404 TTL Inverter
        /// </summary>
        /// <param name="inverter">7404 inverter instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 7404</returns>
        public static DigitalICAdapter Create7404Adapter(Inverter7404 inverter, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(inverter, ICFamily.TTL, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 7432 TTL OR Gate
        /// </summary>
        /// <param name="orGate">7432 OR gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 7432</returns>
        public static DigitalICAdapter Create7432Adapter(ORGate7432 orGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(orGate, ICFamily.TTL, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 4011 CMOS NAND Gate
        /// </summary>
        /// <param name="nandGate">4011 NAND gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 4011</returns>
        public static DigitalICAdapter Create4011Adapter(NANDGate4011 nandGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(nandGate, ICFamily.CMOS, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 4001 CMOS NOR Gate
        /// </summary>
        /// <param name="norGate">4001 NOR gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 4001</returns>
        public static DigitalICAdapter Create4001Adapter(NORGate4001 norGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(norGate, ICFamily.CMOS, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 4030 CMOS XOR Gate
        /// </summary>
        /// <param name="xorGate">4030 XOR gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 4030</returns>
        public static DigitalICAdapter Create4030Adapter(XORGate4030 xorGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(xorGate, ICFamily.CMOS, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 4077 CMOS XNOR Gate
        /// </summary>
        /// <param name="xnorGate">4077 XNOR gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 4077</returns>
        public static DigitalICAdapter Create4077Adapter(XNORGate4077 xnorGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(xnorGate, ICFamily.CMOS, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 7408 TTL AND Gate
        /// </summary>
        /// <param name="andGate">7408 AND gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 7408</returns>
        public static DigitalICAdapter Create7408Adapter(ANDGate7408 andGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(andGate, ICFamily.TTL, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 7400 TTL NAND Gate
        /// </summary>
        /// <param name="nandGate">7400 NAND gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 7400</returns>
        public static DigitalICAdapter Create7400Adapter(NANDGate7400 nandGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(nandGate, ICFamily.TTL, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 7402 TTL NOR Gate
        /// </summary>
        /// <param name="norGate">7402 NOR gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 7402</returns>
        public static DigitalICAdapter Create7402Adapter(NORGate7402 norGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(norGate, ICFamily.TTL, vdd, vss);
        }

        /// <summary>
        /// Create a VlLab adapter for a 7486 TTL XOR Gate
        /// </summary>
        /// <param name="xorGate">7486 XOR gate instance</param>
        /// <param name="vdd">VDD voltage (default: 5.0V)</param>
        /// <param name="vss">VSS voltage (default: 0.0V)</param>
        /// <returns>DigitalICAdapter configured for 7486</returns>
        public static DigitalICAdapter Create7486Adapter(XORGate7486 xorGate, double vdd = 5.0, double vss = 0.0)
        {
            return new DigitalICAdapter(xorGate, ICFamily.TTL, vdd, vss);
        }
    }
}
