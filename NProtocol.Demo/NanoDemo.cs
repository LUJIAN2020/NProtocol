using NProtocol.Connectors;
using NProtocol.Enums;
using NProtocol.Protocols.Nano;

namespace NProtocol.Demo
{
    internal class NanoDemo
    {
        public static void Execute()
        {
            var eth = new EtherNetParameter() { IP = "127.0.0.1", Port = 8501 };
            var client = new NanoClient(eth, ConnectMode.Tcp);
            client.Connect();
            Console.WriteLine("Connect success");

            string addr = "DM0";
            client.WriteValues(addr, new ushort[] { 0x1F47, 0x8173 });
            var result1 = client.ReadValues<ushort>(addr, 2);

            addr = "R0";
            client.WriteValues(addr, new ushort[] { 0x1F47, 0x8173 });
            var result2 = client.ReadValues<ushort>(addr, 2);

            addr = "MR0";
            client.WriteValues(addr, new bool[] { true, false });
            var result3 = client.ReadValues<bool>(addr, 2);

            
        }
    }
}
