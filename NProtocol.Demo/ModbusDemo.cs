using NProtocol.Connectors;
using NProtocol.Protocols.Modbus;

namespace NProtocol.Demo
{
    public class ModbusDemo
    {
        public static void ExecuteModbusTCP()
        {
            var eth = new EtherNetParameter() { IP = "127.0.0.1", Port = 502 };
            var client = new ModbusClient(eth, ModbusConnectMode.Tcp);
            client.Connect();
            Console.WriteLine("Connect success");

            ExecuteModbus(client);
        }
        public static void ExecuteModbusUdp()
        {
            var eth = new EtherNetParameter() { IP = "127.0.0.1", Port = 502 };
            var client = new ModbusClient(eth, ModbusConnectMode.Udp);
            client.Connect();
            Console.WriteLine("Connect success");

            ExecuteModbus(client);
        }
        public static void ExecuteModbusRtuOverTcp()
        {
            var eth = new EtherNetParameter() { IP = "127.0.0.1", Port = 502 };
            var client = new ModbusClient(eth, ModbusConnectMode.RtuOverTcp);
            client.Connect();
            Console.WriteLine("Connect success");

            ExecuteModbus(client);
        }
        public static void ExecuteModbusRtuOverUdp()
        {
            var eth = new EtherNetParameter() { IP = "127.0.0.1", Port = 502 };
            var client = new ModbusClient(eth, ModbusConnectMode.RtuOverUdp);
            client.Connect();
            Console.WriteLine("Connect success");

            ExecuteModbus(client);
        }
        public static void ExecuteModbusRtu()
        {
            var client = new ModbusClient("COM1");
            client.Connect();
            Console.WriteLine("Connect success");

            ExecuteModbus(client);
        }
        static void ExecuteModbus(ModbusClient client)
        {
            //Function Code 01 Read the coil register
            var bs1 = client.ReadCoils(1, 0, 1);

            //Function Code 02 Read the discrete input register
            var bs2 = client.ReadDiscreteInputs(1, 0, 1);

            //Function Code 03 Read the holding register
            var result03_1 = client.ReadHoldingRegister<short>(1, 0, ByteFormat.AB);
            var result03_2 = client.ReadHoldingRegister<ushort>(1, 0, ByteFormat.AB);
            var result03_3 = client.ReadHoldingRegister<int>(1, 0, ByteFormat.ABCD);
            var result03_4 = client.ReadHoldingRegister<uint>(1, 0, ByteFormat.ABCD);
            var result03_5 = client.ReadHoldingRegister<long>(1, 0, ByteFormat.ABCDEFGH);
            var result03_6 = client.ReadHoldingRegister<ulong>(1, 0, ByteFormat.ABCDEFGH);
            var result03_7 = client.ReadHoldingRegister<float>(1, 0, ByteFormat.ABCD);
            var result03_8 = client.ReadHoldingRegister<double>(1, 0, ByteFormat.ABCDEFGH);

            //Function Code 04 Read input registers
            var result04_1 = client.ReadInputRegister<short>(1, 0, ByteFormat.AB);
            var result04_2 = client.ReadInputRegister<ushort>(1, 0, ByteFormat.AB);
            var result04_3 = client.ReadInputRegister<int>(1, 0, ByteFormat.ABCD);
            var result04_4 = client.ReadInputRegister<uint>(1, 0, ByteFormat.ABCD);
            var result04_5 = client.ReadInputRegister<long>(1, 0, ByteFormat.ABCDEFGH);
            var result04_6 = client.ReadInputRegister<ulong>(1, 0, ByteFormat.ABCDEFGH);
            var result04_7 = client.ReadInputRegister<float>(1, 0, ByteFormat.ABCD);
            var result04_8 = client.ReadInputRegister<double>(1, 0, ByteFormat.ABCDEFGH);

            //Function Code 05 Write a single coil register
            client.WriteSingleCoil(1, 0, true);

            //Function Code 06 Write a single register
            client.WriteSingleRegister(1, 0, 0x31F5);

            //Function Code 15 Write multiple coil registers
            client.WriteMultipleCoils(1, 0, new bool[] { true, false });

            //Function Code 16 Write to multiple registers
            client.WriteMultipleRegisters(1, 0, new ushort[] { 0x41F5, 0xF412 });

            //Function Code 23 Read / write multiple registers
            var res = client.ReadWriteMultipleRegisters(1, 0, 2, 0, new ushort[] { 0x41F5, 0x1234 });
        }
    }
}
