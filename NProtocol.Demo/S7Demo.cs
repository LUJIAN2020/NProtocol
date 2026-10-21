using NProtocol.Protocols.S7;
using NProtocol.Protocols.S7.Enums;
using NProtocol.Protocols.S7.StructType;
using static NProtocol.Demo.S7Demo;

namespace NProtocol.Demo
{
    public class S7Demo
    {
        public static void Execute()
        {
            var s7 = new S7Client("127.0.0.1", 102, CpuType.S71200, 0, 1);
            s7.Connect();
            s7.EstablishConnection();
            Console.WriteLine("Connect success");

            //Bool
            string addr = "DB1.DBX0";
            var bs1 = s7.ReadBoolean(addr);
            var bs2 = s7.ReadBooleans(addr, 2);
            s7.WriteBoolean(addr, true);

            //Byte
            addr = "DB1.DBB1";
            var result1 = s7.ReadByte(addr);
            var result2 = s7.ReadBytes(addr, 2);
            s7.WriteBytes(addr, 0xFE);
            s7.WriteBytes(addr, new byte[] { 0xFE, 0xEF });

            //Int(int16)
            addr = "DB1.DBB16";
            var result3 = s7.ReadInt(addr);
            var result4 = s7.ReadInts(addr, 2);
            s7.WriteInts(addr, 0x1288, 0x1F12);
            s7.WriteInts(addr, new short[] { 0x1288, 0x1F12 });

            //Word(uint16)
            addr = "DB1.DBW4";
            var result5 = s7.ReadWord(addr);
            var result6 = s7.ReadWords(addr, 2);
            s7.WriteWords(addr, 0x1311);
            s7.WriteWords(addr, new ushort[] { 0x1311, 0x11EF });

            //DInt(int32)
            addr = "DB1.DBB20";
            var result7 = s7.ReadDInt(addr);
            var result8 = s7.ReadDInts(addr, 2);
            s7.WriteDInts(addr, 0x1FFF1288);
            s7.WriteDInts(addr, new int[] { 0x1FFF1288, 0x2FFF1F12 });

            //DWord(uint32)
            addr = "DB1.DBD8";
            var result9 = s7.ReadDWord(addr);
            var result10 = s7.ReadDWords(addr, 2);
            s7.WriteDWords(addr, 0xFE11FF88);
            s7.WriteDWords(addr, new uint[] { 0xFE11FF88, 0x823811EF });

            //Real(float)
            addr = "DB1.DBB28";
            var result11 = s7.ReadReal(addr);
            var result12 = s7.ReadReals(addr, 2);
            s7.WriteReals(addr, 3.141596f);
            s7.WriteReals(addr, new float[] { 3.141596f, -40.541f });

            //LReal(double)
            var result13 = s7.ReadLReal(S7MemoryAreaType.DataBlock, 1, 36);
            var result14 = s7.ReadLReals(S7MemoryAreaType.DataBlock, 1, 36, 2);
            s7.WriteLReals(S7MemoryAreaType.DataBlock, 1, 36, 3.141596d);
            s7.WriteLReals(S7MemoryAreaType.DataBlock, 1, 36, new double[] { 3.141596d, -1545.144552d });

            //Char(char ASCII)
            var result15 = s7.ReadS7CharFromDataBlock(1, 52);
            s7.WriteS7CharFromDataBlock(1, 52, 'B');

            //WChar(string BigEndianUnicode)
            var result16 = s7.ReadS7WCharFromDataBlock(1, 54);
            s7.WriteS7WCharFromDataBlock(1, 54, "好");

            //String(string ASCII)
            var result17 = s7.ReadS7StringFromDataBlock(1, 56, 6);
            s7.WriteS7StringToDataBlock(1, 56, "abc123");

            //WString(string BigEndianUnicode)
            var result18 = s7.ReadS7WStringFromDataBlock(1, 312, 4);
            s7.WriteS7WStringToDataBlock(1, 312, "我很好呀");

            //Struct
            var mystruct = new MyStruct();
            s7.WriteStruct(mystruct, 1, 824);
            mystruct = s7.ReadStruct<MyStruct>(1, 824);

            ////CPU DateTime
            //s7.SetCpuDateTime(DateTime.Now);
            //var result19 = s7.GetCpuDateTime();

            ////Read CPU Status
            //var result20 = s7.ReadCpuStatus();

            ////Get CPU model info
            //var result21 = s7.GetCpuModelInfo();

            ////Get CPU component info
            //var result22 = s7.GetCpuComponentInfo();

            ////Get CPU communication capability info
            //var result23 = s7.GetCpuCommunicationCapabilityInfo();
        }
        public struct MyStruct
        {
            public MyStruct()
            {
            }
            public bool Value1 = true;
            public byte Value2 = 214;
            public ushort Value3 = 4751;
            public uint Value4 = 4515347;
            public short Value5 = -1245;
            public int Value6 = -15624563;
            public float Value7 = 3.141596f;
            public double Value8 = 1245.1455d;

            [S7Time(S7TimeType.Time)]
            public TimeSpan Value9 = TimeSpan.FromSeconds(10);

            [S7Time(S7TimeType.LTime)]
            public TimeSpan Value10 = TimeSpan.FromSeconds(10);

            [S7Time(S7TimeType.TimeOfDay)]
            public TimeSpan Value11 = TimeSpan.FromSeconds(10);

            [S7Time(S7TimeType.LTimeOfDay)]
            public TimeSpan Value12 = TimeSpan.FromSeconds(10);

            [S7DateTime(S7DateTimeType.Date)]
            public DateTime Value13 = DateTime.Now;

            [S7DateTime(S7DateTimeType.DateAndTime)]
            public DateTime Value14 = DateTime.Now;

            [S7DateTime(S7DateTimeType.DTL)]
            public DateTime Value15 = DateTime.Now;

            [S7String(S7StringType.S7String, 5)]
            public string Value16 = "12351";

            [S7String(S7StringType.S7WString, 2)]
            public string Value17 = "好呀";
        }
    }
}
