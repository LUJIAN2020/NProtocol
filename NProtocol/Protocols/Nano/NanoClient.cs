using NProtocol.Base;
using NProtocol.Connectors;
using NProtocol.Enums;
using System;
using System.IO.Ports;
using System.Text;

namespace NProtocol.Protocols.Nano
{
    public class NanoClient : DriverBase
    {
        private byte[] @M => DefaultEncoding.GetBytes("?M\r");
        private byte[] ER => DefaultEncoding.GetBytes("ER\r");
        private byte[] @E => DefaultEncoding.GetBytes("?E\r");
        private byte[] @K => DefaultEncoding.GetBytes("?K\r");
        public NanoClient(EtherNetParameter parameter, ConnectMode mode) : base(parameter, mode)
        {
            if (mode == ConnectMode.SerialPort)
                throw new ArgumentException("EtherNet not supported serial port");
        }
        public NanoClient(string ip, ushort port, ConnectMode mode) : this(EtherNetParameter.Create(ip, port), mode)
        {
        }
        public NanoClient(SerialPortParameter parameter) : base(parameter, ConnectMode.SerialPort)
        {
        }
        public NanoClient(string portName, int baudRate = 9600, int dataBits = 8, Parity parity = Parity.None, StopBits stopBits = StopBits.One)
            : this(SerialPortParameter.Create(portName, baudRate, dataBits, parity, stopBits))
        {
        }
        public Encoding DefaultEncoding { get; set; } = Encoding.ASCII;
        public void ChangeMode(RunMode mode)
        {
            string cmd = $"M{(int)mode}\r";
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            ThrowIfNotOkResult(result);
        }
        public RunMode QueryRunMode()
        {
            var result = NoLockExecute(@M);
            var res = DefaultEncoding.GetString(result).Trim();
            if (ushort.TryParse(res, out ushort mode))
            {
                return (RunMode)mode;
            }
            else if (res == "E1")
            {
                throw new Exception("Command error `E1`");
            }
            else
            {
                throw new Exception($"Unknown error `{res}`");
            }
        }
        public void ClearError()
        {
            var result = NoLockExecute(ER);
            ThrowIfNotOkResult(result);
        }
        public ushort GetErrorCode()
        {
            var result = NoLockExecute(@E);
            var res = DefaultEncoding.GetString(result).Trim();
            if (ushort.TryParse(res, out ushort code))
            {
                return code;
            }
            else if (res == "E1")
            {
                throw new Exception("Command error `E1`");
            }
            else
            {
                throw new Exception($"Unknown error `{res}`");
            }
        }
        public PlcType QueryPlcType()
        {
            var result = NoLockExecute(@K);
            var res = DefaultEncoding.GetString(result).Trim();
            if (ushort.TryParse(res, out ushort type))
            {
                return (PlcType)type;
            }
            else if (res == "E1")
            {
                throw new Exception("Command error `E1`");
            }
            else
            {
                throw new Exception($"Unknown error `{res}`");
            }
        }
        public void SetDateTime(DateTime dt)
        {
            string cmd = $"WRT {dt.Year:00} {dt.Month:00} {dt.Day:00} {dt.Hour:00} {dt.Minute:00} {dt.Second:00} {dt.DayOfWeek}\r";
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            ThrowIfNotOkResult(result);
        }
        public void ForceSet(string address, bool onOff)
        {
            string cmd = $"{(onOff ? "ST" : "RS")} {address}\r";
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            ThrowIfNotOkResult(result);
        }
        public void ForceSets(string address, ushort count, bool onOff)
        {
            string cmd = $"{(onOff ? "STS" : "RSS")} {address} {count}\r";
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            ThrowIfNotOkResult(result);
        }
        public T[] ReadValues<T>(string address, ushort count)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), count, "Read count must be greater than 1");

            string cmd = $"RDS {address} {count}\r";
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            var res = DefaultEncoding.GetString(result).Trim();
            if (res == "E0")
                throw new Exception("Soft device number error `E0`");

            if (res == "E1")
                throw new Exception("Command error `E1`");

            return ReadValues<T>(address, count, res);
        }
        private T[] ReadValues<T>(string address, ushort count, string res)
        {
            var addr = new NanoAddress(address);
            var type = typeof(T);
            switch (addr.SoftDeviceType)
            {
                case SoftDeviceType.R:
                case SoftDeviceType.B:
                case SoftDeviceType.MR:
                case SoftDeviceType.LR:
                case SoftDeviceType.CR:
                case SoftDeviceType.VB:
                    {
                        if (type.Name != "Boolean")
                            throw new Exception($"`{addr.SoftDeviceType}` only bit operations are supported");

                        var values = SplitResult(res, count);
                        var bs = new bool[values.Length];
                        for (int i = 0; i < bs.Length; i++)
                        {
                            bs[i] = Convert.ToByte(values[i].Trim()) == 1;
                        }
                        return (T[])(object)bs;
                    }
                case SoftDeviceType.DM:
                case SoftDeviceType.EM:
                case SoftDeviceType.FM:
                case SoftDeviceType.ZF:
                case SoftDeviceType.W:
                case SoftDeviceType.TM:
                case SoftDeviceType.Z:
                case SoftDeviceType.CM:
                case SoftDeviceType.VM:
                    {
                        if (type.Name != "UInt16")
                            throw new Exception($"`{addr.SoftDeviceType}` only uint16 operations are supported");

                        var values = SplitResult(res, count);
                        var vals = new ushort[values.Length];
                        for (int i = 0; i < vals.Length; i++)
                        {
                            vals[i] = Convert.ToUInt16(values[i].Trim());
                        }
                        return (T[])(object)vals;
                    }
                case SoftDeviceType.T:
                case SoftDeviceType.TC:
                case SoftDeviceType.TS:
                case SoftDeviceType.C:
                case SoftDeviceType.CC:
                case SoftDeviceType.CS:
                case SoftDeviceType.AT:
                case SoftDeviceType.CTC:
                case SoftDeviceType.CTH:
                    {
                        if (type.Name != "Int32")
                            throw new Exception($"`{addr.SoftDeviceType}` only int32 operations are supported");

                        var values = SplitResult(res, count);
                        var vals = new uint[values.Length];
                        for (int i = 0; i < vals.Length; i++)
                        {
                            vals[i] = Convert.ToUInt32(values[i].Trim());
                        }
                        return (T[])(object)vals;
                    }
                default:
                    throw new Exception($"Unsupported SoftDeviceType `{addr.SoftDeviceType}`");
            }
        }
        private readonly char[] separator = new char[] { ' ' };
        private string[] SplitResult(string res, int count)
        {
            var values = res.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            if (count != values.Length)
                throw new ArgumentOutOfRangeException(nameof(count), count,
                    $"The read data count `{count}` does not match the actual returned data count `{values.Length}`");
            return values;
        }
        public T ReadValue<T>(string address)
        {
            string cmd = $"RD {address} \r";
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            var res = DefaultEncoding.GetString(result).Trim();
            if (res == "E0")
                throw new Exception("Soft device number error `E0`");

            if (res == "E1")
                throw new Exception("Command error `E1`");

            return ReadValue<T>(address, res);
        }
        private T ReadValue<T>(string address, string res)
        {
            var addr = new NanoAddress(address);
            var type = typeof(T);
            switch (addr.SoftDeviceType)
            {
                case SoftDeviceType.R:
                case SoftDeviceType.B:
                case SoftDeviceType.MR:
                case SoftDeviceType.LR:
                case SoftDeviceType.CR:
                case SoftDeviceType.VB:
                    {
                        if (type.Name != "Boolean")
                            throw new Exception($"`{addr.SoftDeviceType}` only bit operations are supported");

                        object b = res.Trim() == "1";
                        return (T)b;
                    }
                case SoftDeviceType.DM:
                case SoftDeviceType.EM:
                case SoftDeviceType.FM:
                case SoftDeviceType.ZF:
                case SoftDeviceType.W:
                case SoftDeviceType.TM:
                case SoftDeviceType.Z:
                case SoftDeviceType.CM:
                case SoftDeviceType.VM:
                    {
                        if (type.Name != "UInt16")
                            throw new Exception($"`{addr.SoftDeviceType}` only uint16 operations are supported");

                        object value = Convert.ToUInt16(res.Trim());
                        return (T)value;
                    }
                case SoftDeviceType.T:
                case SoftDeviceType.TC:
                case SoftDeviceType.TS:
                case SoftDeviceType.C:
                case SoftDeviceType.CC:
                case SoftDeviceType.CS:
                case SoftDeviceType.AT:
                case SoftDeviceType.CTC:
                case SoftDeviceType.CTH:
                    {
                        if (type.Name != "Int32")
                            throw new Exception($"`{addr.SoftDeviceType}` only int32 operations are supported");

                        object value = Convert.ToInt32(res.Trim());
                        return (T)value;
                    }
                default:
                    throw new Exception($"Unsupported SoftDeviceType `{addr.SoftDeviceType}`");
            }
        }
        public void WriteValues<T>(string address, T[] writeValues)
        {
            var sb = new StringBuilder();
            sb.Append("WRS ").Append(address).Append(" ")
                .Append(writeValues.Length.ToString()).Append(" ");
            var addr = new NanoAddress(address);
            var type = typeof(T);
            switch (addr.SoftDeviceType)
            {
                case SoftDeviceType.R:
                case SoftDeviceType.B:
                case SoftDeviceType.MR:
                case SoftDeviceType.LR:
                case SoftDeviceType.CR:
                case SoftDeviceType.VB:
                case SoftDeviceType.VM:
                    {
                        if (type.Name != "Boolean")
                            throw new Exception($"`{addr.SoftDeviceType}` only bit operations are supported");

                        for (int i = 0; i < writeValues.Length; i++)
                        {
                            if (writeValues[i] is bool b)
                            {
                                sb.Append(b ? "1" : "0").Append(" ");
                            }
                        }
                        break;
                    }
                case SoftDeviceType.DM:
                case SoftDeviceType.EM:
                case SoftDeviceType.FM:
                case SoftDeviceType.ZF:
                case SoftDeviceType.W:
                case SoftDeviceType.TM:
                case SoftDeviceType.Z:
                case SoftDeviceType.CM:
                    {
                        if (type.Name != "UInt16")
                            throw new Exception($"`{addr.SoftDeviceType}` only uint16 operations are supported");

                        for (int i = 0; i < writeValues.Length; i++)
                        {
                            if (writeValues[i] is ushort value)
                            {
                                sb.Append(value).Append(" ");
                            }
                        }
                        break;
                    }
                case SoftDeviceType.T:
                case SoftDeviceType.TC:
                case SoftDeviceType.TS:
                case SoftDeviceType.C:
                case SoftDeviceType.CC:
                case SoftDeviceType.CS:
                    {
                        if (type.Name != "Int32")
                            throw new Exception($"`{addr.SoftDeviceType}` only int32 operations are supported");

                        for (int i = 0; i < writeValues.Length; i++)
                        {
                            if (writeValues[i] is int value)
                            {
                                sb.Append(value).Append(" ");
                            }
                        }
                        break;
                    }
                case SoftDeviceType.CTH:
                case SoftDeviceType.CTC:
                case SoftDeviceType.AT:
                default:
                    throw new Exception($"`{addr.SoftDeviceType}` not supported");
            }
            sb.Remove(sb.Length - 1, 1);
            sb.Append("\r");
            string cmd = sb.ToString();
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            ThrowIfNotOkResult(result);
        }
        public void WriteValue<T>(string address, T value)
        {
            var sb = new StringBuilder();
            sb.Append("WR ").Append(address).Append(" ");
            var addr = new NanoAddress(address);
            var type = typeof(T);
            switch (addr.SoftDeviceType)
            {
                case SoftDeviceType.R:
                case SoftDeviceType.B:
                case SoftDeviceType.MR:
                case SoftDeviceType.LR:
                case SoftDeviceType.CR:
                case SoftDeviceType.VB:
                case SoftDeviceType.VM:
                    {
                        if (type.Name != "Boolean")
                            throw new Exception($"`{addr.SoftDeviceType}` only bit operations are supported");

                        if (value is bool b)
                        {
                            sb.Append(b ? "1" : "0");
                        }
                        break;
                    }
                case SoftDeviceType.DM:
                case SoftDeviceType.EM:
                case SoftDeviceType.FM:
                case SoftDeviceType.ZF:
                case SoftDeviceType.W:
                case SoftDeviceType.TM:
                case SoftDeviceType.Z:
                case SoftDeviceType.CM:
                    {
                        if (type.Name != "UInt16")
                            throw new Exception($"`{addr.SoftDeviceType}` only uint16 operations are supported");

                        if (value is ushort val)
                        {
                            sb.Append(val);
                        }
                        break;
                    }
                case SoftDeviceType.T:
                case SoftDeviceType.TC:
                case SoftDeviceType.TS:
                case SoftDeviceType.C:
                case SoftDeviceType.CC:
                case SoftDeviceType.CS:
                    {
                        if (type.Name != "Int32")
                            throw new Exception($"`{addr.SoftDeviceType}` only int32 operations are supported");

                        if (value is int val)
                        {
                            sb.Append(val);
                        }
                        break;
                    }
                case SoftDeviceType.CTH:
                case SoftDeviceType.CTC:
                case SoftDeviceType.AT:
                default:
                    throw new Exception($"`{addr.SoftDeviceType}` not supported");
            }
            sb.Append("\r");
            string cmd = sb.ToString();
            var buffer = DefaultEncoding.GetBytes(cmd);
            var result = NoLockExecute(buffer);
            ThrowIfNotOkResult(result);
        }
        private byte[] ThrowIfNotOkResult(byte[] readData)
        {
            var res = DefaultEncoding.GetString(readData).Trim();
            return res switch
            {
                "OK" => readData,
                "E0" => throw new Exception("Soft device number error `E0`"),
                "E1" => throw new Exception("Command error `E1`"),
                "E4" => throw new Exception("Write prohibited `E1`"),
                "E5" => throw new Exception("Unit error `E5`"),
                _ => throw new Exception($"Unknown error `{res}`"),
            };
        }
        protected override bool ValidateReceivedData(byte[] writeData, byte[] readData, int size)
        {
            return size > 2 && readData[size - 2] == '\r' && readData[size - 1] == '\n';
        }
    }
}
