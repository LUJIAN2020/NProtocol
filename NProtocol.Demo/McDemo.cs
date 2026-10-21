using NProtocol.Enums;
using NProtocol.Protocols.Mc;

namespace NProtocol.Demo
{
    public class McDemo
    {
        public static void ExecuteMC3ETcp()
        {
            var client = new Mc3E4EClient("127.0.0.1", 6000, ConnectMode.Tcp) { McFrame = McFrame.MC3E };
            client.Connect();
            Console.WriteLine("Connect success");
            Execute(client);
        }
        public static void ExecuteMC3EUdp()
        {
            var client = new Mc3E4EClient("127.0.0.1", 6000, ConnectMode.Udp) { McFrame = McFrame.MC3E };
            client.Connect();
            Console.WriteLine("Connect success");
            Execute(client);
        }
        public static void ExecuteMC4ETcp()
        {
            var client = new Mc3E4EClient("127.0.0.1", 6000, ConnectMode.Tcp) { McFrame = McFrame.MC4E };
            client.Connect();
            Console.WriteLine("Connect success");
            Execute(client);
        }
        public static void ExecuteMC4EUdp()
        {
            var client = new Mc3E4EClient("127.0.0.1", 6000, ConnectMode.Udp) { McFrame = McFrame.MC4E };
            client.Connect();
            Console.WriteLine("Connect success");
            Execute(client);
        }
        static void Execute(Mc3E4EClient client)
        {
            client.WriteValues("M0", new ushort[] { 0x17FD, 0xFA14 });
            var result1 = client.ReadValues<ushort>("M0", 2);

            client.WriteValues("D100", new ushort[] { 0x17FD, 0xFA14 });
            var result2 = client.ReadValues<ushort>("D100", 2);

            client.WriteValues("R100", new ushort[] { 0x17FD, 0xFA14 });
            var result3 = client.ReadValues<ushort>("R100", 2);
        }
    }
}
