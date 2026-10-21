using NProtocol.Connectors;
using NProtocol.Enums;
using NProtocol.Exceptions;
using NProtocol.Extensions;
using System;
using System.Linq;

namespace NProtocol.Protocols.Mc
{
    /// <summary>
    /// Mitsubishi MC protocol is not tested and is temporarily unavailable
    /// </summary>
    internal class Mc1EClient : McProtocolBase
    {
        //MC协议报文格式1E帧
        //请求报文：帧头+副帧头+可编程控制器编号+ACPU监视定时器+请求数据
        //正常结束响应报文（有响应数据）：帧头+副帧头+结束代码+响应数据
        //正常结束响应报文（无响应数据）：帧头+副帧头+结束代码+响应数据
        //异常结束响应报文：帧头+副帧头+结束代码+异常代码
        public Mc1EClient(EtherNetParameter parameter, ConnectMode mode) : base(parameter, mode)
        {
            if (mode == ConnectMode.SerialPort)
                throw new ArgumentException("Serial port connection is not supported", nameof(mode));
        }

        public Mc1EClient(string ip, ushort port, ConnectMode mode) : this(EtherNetParameter.Create(ip, port), mode) { }

        private byte[] CreateCommand(Command1E cmd, PlcMemory1E plcMemory1E, uint address, ushort count, byte[]? writeData)
        {
            byte[] buffer = writeData is not null ? new byte[12 + writeData.Length] : new byte[12];
            //固定头部
            buffer[0] = (byte)cmd; //副头部 对应为功能码
            buffer[1] = PlcNumber; //可编程控制器编号
            buffer[2] = (byte)CpuTimer; //CPU监视定时器
            buffer[3] = (byte)(CpuTimer >> 8);

            //软元件+数据部分
            buffer[4] = (byte)address;
            buffer[5] = (byte)(address >> 8);
            buffer[6] = (byte)(address >> 16);
            buffer[7] = (byte)(address >> 24);

            //软元件代码
            ushort memory = (ushort)plcMemory1E;
            buffer[8] = (byte)memory;
            buffer[9] = (byte)(memory >> 8);

            //软元件点数
            buffer[10] = (byte)count;
            buffer[11] = (byte)(count >> 8);

            //负载数据
            if (writeData is not null)
                Array.Copy(writeData, 0, buffer, 12, writeData.Length);
            return buffer;
        }

        private void ValidateDataType<T>(T t, uint start, PlcMemory1E memory)
            where T : struct
        {
            switch (memory)
            {
                case PlcMemory1E.X:
                case PlcMemory1E.Y:
                case PlcMemory1E.M:
                case PlcMemory1E.S:
                case PlcMemory1E.TS:
                case PlcMemory1E.CS:
                    switch (t)
                    {
                        case bool:
                            break;
                        case short:
                        case ushort:
                        case int:
                        case uint:
                            if (start % 16 > 0)
                                throw new ArgumentOutOfRangeException(nameof(start), start, $"This data type {t.GetType()}, the start address value must be a multiple of 16");
                            break;
                        default:
                            throw new ArgumentException("Data type not supported", t.GetType().ToString());
                    }
                    break;
                case PlcMemory1E.TN:
                    if (t is not short && t is not ushort)
                        throw new ArgumentException("Data type not supported", t.GetType().ToString());
                    break;
                case PlcMemory1E.CN:
                    if (t is not short && t is not ushort && t is not int && t is not uint)
                        throw new ArgumentException("Data type not supported", t.GetType().ToString());
                    break;
                case PlcMemory1E.D:
                    break;
                case PlcMemory1E.R:
                    break;
                default:
                    break;
            }
        }

        private byte[] ReadBytes(Command1E cmd, PlcMemory1E plcMemory1E, uint address, ushort count)
        {
            return EnqueueExecute(() =>
            {
                var sendData = CreateCommand(cmd, plcMemory1E, address, count, default);
                var result = NoLockExecute(sendData);
                var payload = result.Slice(2).ToArray();
                return payload;
            });
        }

        public byte[] ReadBytes(string address, ushort count)
        {
            var addr = new McAddress1E(address);
            return ReadBytes(Command1E.BatchReadWord, addr.Memory, addr.StartAddress, count);
        }

        public byte[] ReadBytes(McAddress1E address, ushort count)
        {
            return ReadBytes(Command1E.BatchReadWord, address.Memory, address.StartAddress, count);
        }

        public T[] ReadValues<T>(string address, byte count) where T : struct
        {
            var addr = new McAddress1E(address);
            return ReadValues<T>(addr, count);
        }

        public T[] ReadValues<T>(McAddress1E address, byte count) where T : struct
        {
            T t = default;
            ValidateDataType(t, address.StartAddress, address.Memory);
            switch (t)
            {
                case bool:
                    {
                        uint start = address.StartAddress % 16 > 0
                            ? address.StartAddress - (address.StartAddress % 16)
                            : address.StartAddress;

                        byte _count = (address.StartAddress + count - start) % 16 > 0
                            ? (byte)((address.StartAddress + count - start) / 16 + 1)
                            : (byte)((address.StartAddress + count - start) / 16);

                        var addr = new McAddress1E(address.Memory, start);
                        var result = ReadBytes(addr, _count);
                        var bs = result.ToBooleansFromWord().Slice((int)(address.StartAddress - start), count);
                        if (bs is T[] val)
                            return val;
                        break;
                    }
                case byte:
                    {
                        var result = ReadBytes(address, count);
                        if (result is T[] val)
                            return val;
                        break;
                    }
                case short:
                    {
                        var result = ReadBytes(address, count);
                        var values = result.ToInt16Array(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                case ushort:
                    {
                        var result = ReadBytes(address, count);
                        var values = result.ToUInt16Array(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                case int:
                    {
                        const int byteSize = 2;
                        var result = ReadBytes(address, (byte)(count * byteSize));
                        var values = result.ToInt32Array(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                case uint:
                    {
                        const int byteSize = 2;
                        var result = ReadBytes(address, (byte)(count * byteSize));
                        var values = result.ToUInt32Array(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                case float:
                    {
                        const int byteSize = 2;
                        var result = ReadBytes(address, (byte)(count * byteSize));
                        var values = result.ToFloatArray(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                case long:
                    {
                        const int byteSize = 4;
                        var result = ReadBytes(address, (byte)(count * byteSize));
                        var values = result.ToInt64Array(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                case ulong:
                    {
                        const int byteSize = 4;
                        var result = ReadBytes(address, (byte)(count * byteSize));
                        var values = result.ToUInt64Array(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                case double:
                    {
                        const int byteSize = 4;
                        var result = ReadBytes(address, (byte)(count * byteSize));
                        var values = result.ToDoubleArray(false);
                        if (values is T[] val)
                            return val;
                        break;
                    }
                default:
                    break;
            }
            throw new ArgumentException("Type not supported", nameof(T));
        }

        public T ReadValue<T>(string address) where T : struct
        {
            var addr = new McAddress1E(address);
            return ReadValue<T>(addr);
        }

        public T ReadValue<T>(McAddress1E address) where T : struct
        {
            var result = ReadValues<T>(address, 1);
            var value = result.FirstOrDefault();
            return value;
        }

        private void WriteBytes(Command1E cmd, PlcMemory1E plcMemory1E, uint address, ushort count, byte[] writeData)
        {
            EnqueueExecute(() =>
            {
                var sendData = CreateCommand(cmd, plcMemory1E, address, count, writeData);
                NoLockExecute(sendData);
            });
        }

        public void WriteBytes(string address, byte[] writeData)
        {
            var addr = new McAddress1E(address);
            WriteBytes(Command1E.BatchWriteWord, addr.Memory, addr.StartAddress, (ushort)writeData.Length, writeData);
        }

        public void WriteBytes(McAddress1E address, byte[] writeData)
        {
            WriteBytes(Command1E.BatchWriteWord, address.Memory, address.StartAddress, (ushort)writeData.Length, writeData);
        }

        public void WriteValues<T>(string address, T[] value) where T : struct
        {
            var addr = new McAddress1E(address);
            WriteValues(addr, value);
        }

        public void WriteValues<T>(McAddress1E address, T[] writeData) where T : struct
        {
            T t = default;
            ValidateDataType(t, address.StartAddress, address.Memory);

            switch (writeData)
            {
                case bool[] bs:
                    {
                        //写入单位为字，比较危险，不支持连续位写入
                        if (address.Memory == PlcMemory1E.D || address.Memory == PlcMemory1E.R)
                            throw new Exception($"The `{address.Memory}` address does not support write bits");

                        if (writeData.Length % 2 > 0)
                            throw new ArgumentOutOfRangeException(nameof(writeData.Length), writeData.Length, "Write length is a multiple of 2");

                        int count = writeData.Length;
                        var bytes = new byte[count / 2];
                        for (int i = 0; i < bs.Length; i += 2)
                        {
                            byte left = bs[i] ? (byte)0x10 : byte.MinValue;
                            byte right = bs[i + 1] ? (byte)0x01 : byte.MinValue;
                            bytes[i / 2] = (byte)(left + right);
                        }
                        WriteBytes(Command1E.BatchWriteBit, address.Memory, address.StartAddress, (byte)count, bytes);
                    }
                    break;
                case short[] values:
                    {
                        int count = writeData.Length;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                case ushort[] values:
                    {
                        int count = writeData.Length;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                case int[] values:
                    {
                        int count = writeData.Length / 2;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                case uint[] values:
                    {
                        int count = writeData.Length / 2;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                case float[] values:
                    {
                        int count = writeData.Length / 2;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                case long[] values:
                    {
                        int count = writeData.Length / 4;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                case ulong[] values:
                    {
                        int count = writeData.Length / 4;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                case double[] values:
                    {
                        int count = writeData.Length / 4;
                        var data = values.ToBytes();
                        WriteBytes(address, data);
                    }
                    break;
                default:
                    throw new ArgumentException("Type not supported", t.GetType().ToString());
            }
        }

        public void WriteValue<T>(string address, T value) where T : struct
        {
            WriteValues(address, new T[] { value });
        }

        public void WriteValue<T>(McAddress1E address, T value) where T : struct
        {
            WriteValues(address, new T[] { value });
        }

        protected override bool ValidateReceivedData(byte[] writeData, byte[] readData, int size)
        {
            if (size == 4 && writeData[0] == readData[0] + 0x80 && readData[1] != OkEndCode)
            {
                //错误结束
                var errorCode = writeData.Slice(2, 2).ToArray().ToHexString();
                var errorData = writeData.Slice(3).ToArray().ToHexString();
                throw new ReceivedException($"Response data error, error code:{errorCode},error data:{errorData}", writeData.ToArray(), readData.Slice(0, size).ToArray(), DriverId);
            }
            else if (writeData.Length == size && writeData[0] == readData[0] + 0x80 && readData[1] == OkEndCode)
            {
                //正确数据返回
                return true;
            }
            return false;
        }
    }
}
