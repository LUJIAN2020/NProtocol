namespace NProtocol.Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //FinsDemo.ExecuteFinsTcp();
            //FinsDemo.ExecuteFinsUdp();

            //ModbusDemo.ExecuteModbusTCP();
            //ModbusDemo.ExecuteModbusUdp();
            //ModbusDemo.ExecuteModbusRtuOverTcp();
            //ModbusDemo.ExecuteModbusRtuOverUdp();
            //ModbusDemo.ExecuteModbusRtu();

            //S7Demo.Execute();

            //McDemo.ExecuteMC3ETcp();
            //McDemo.ExecuteMC3EUdp();
            //McDemo.ExecuteMC4ETcp();
            //McDemo.ExecuteMC4EUdp();

            NanoDemo.Execute();

            Console.WriteLine("Hello, World!");
        }
    }
}
