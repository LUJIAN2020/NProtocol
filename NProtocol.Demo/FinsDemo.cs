using NProtocol.Connectors;
using NProtocol.Protocols.Fins;

namespace NProtocol.Demo
{
    public class FinsDemo
    {
        public static void ExecuteFinsTcp()
        {
            var eth = new EtherNetParameter() { IP = "127.0.0.1", Port = 9600 };
            var client = new FinsClient(eth, FinsConnectMode.FinsTcp);
            client.Connect();
            Console.WriteLine("Connect success");

            client.SendHandshakeCommand();
            Console.WriteLine("Send handshake command success");

            ExecuteFins(client);
        }
        public static void ExecuteFinsUdp()
        {
            var eth = new EtherNetParameter() { IP = "127.0.0.1", Port = 9600 };
            var client = new FinsClient(eth, FinsConnectMode.FinsUdp);
            client.Connect();
            Console.WriteLine("Connect success");

            ExecuteFins(client);
        }
        static void ExecuteFins(FinsClient client)
        {
            string addr = "CIO10.1";
            client.Write(addr, new bool[] { true, false, true, true, true, true, false, true, false, true });
            var result1 = client.Read<bool>(addr, 50);

            addr = "D10";
            client.Write(addr, new ushort[] { 0x1478, 0x71fa, });
            var result2 = client.Read<ushort>(addr, 2);

            addr = "W10";
            client.Write(addr, new ushort[] { 0x1478, 0x71fa, });
            var result3 = client.Read<ushort>(addr, 2);

            addr = "H10";
            client.Write(addr, new ushort[] { 0x1478, 0x71fa, });
            var result4 = client.Read<ushort>(addr, 2);

            addr = "A10";
            client.Write(addr, new ushort[] { 0x1478, 0x71fa, });
            var result5 = client.Read<ushort>(addr, 2);

            client.Write("E10", new ushort[] { 0x1478, 0x71fa, });
            var result6 = client.Read<ushort>("E10", 2);

            client.Write("E08:00104", new ushort[] { 0x1478, 0x71fa, });
            var result7 = client.Read<ushort>("E08:00104", 2);

            client.Write("E08:00104.06", new bool[] { true, false, true, true, true, true, false, true, false, true });
            var result8 = client.Read<bool>("E08:00104.06", 50);
        }
    }
}
