using NProtocol.Extensions;
using NProtocol.Protocols.S7.Enums;
using NProtocol.Protocols.S7.Extensions;
using NProtocol.Protocols.S7.StructType;
using System;
using System.Linq;
using System.Text;

namespace NProtocol.Protocols.S7
{
    /// <summary>
    /// Method for reading S7 protocol
    /// </summary>
    public partial class S7Client
    {
        /// <summary>
        /// Get the read variable message packet
        /// </summary>
        /// <param name="areaType">Memory area type</param>
        /// <param name="varType">Variable type</param>
        /// <param name="db">DB block</param>
        /// <param name="wordAddress">Word address</param>
        /// <param name="bitAddress">Bit address</param>
        /// <param name="count">Total count</param>
        /// <returns></returns>
        private byte[] GetReadVarPacket(
            S7MemoryAreaType areaType,
            S7VarType varType,
            ushort db,
            int wordAddress,
            byte bitAddress,
            ushort count
        )
        {
            var tpkt = CreateTpktPacket();
            var cotp = CreateCotpFuctionPacket(CotpPduType.Data);
            var s7Comm = CreateS7CommPacket(
                S7CommPduType.Job,
                S7CommFuncCode.ReadVar,
                areaType,
                varType,
                db,
                wordAddress,
                bitAddress,
                count,
                null
            );
            byte[] len = ((ushort)(tpkt.Length + cotp.Length + s7Comm.Length)).ToBytes();
            tpkt[2] = len[1];
            tpkt[3] = len[0];
            return tpkt.Combine(cotp, s7Comm);
        }

        /// <summary>
        /// Read byte array
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private byte[] ReadBytes(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            ushort count,
            byte bitAddress = 0,
            S7VarType varType = S7VarType.Byte
        )
        {
            return EnqueueExecute<byte[]>(() =>
            {
                var sendData = GetReadVarPacket(
                    areaType,
                    varType,
                    db,
                    wordAddress,
                    bitAddress,
                    count
                );
                var result = NoLockExecute(sendData);
                int recLen = result[23] * 256 + result[24];
                recLen = GetReceivePaloadDataLength(result[22], recLen);
                var data = result.Slice(25);
                return data;
            });
        }

        /// <summary>
        /// Read multiple consecutive bytes
        /// </summary>
        /// <param name="item">S7 address parameter</param>
        /// <param name="count"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        private byte[] ReadBytes(S7Addresss item, ushort count)
        {
            return ReadBytes(item.AreaType, item.DbNumber, item.WordAddress, count);
        }

        /// <summary>
        /// Read data, returns byte array with a generic result
        /// </summary>
        /// <param name="address">Starting address in string format</param>
        /// <param name="count">Length of data to read</param>
        /// <returns>Execution result in generic form</returns>
        public byte[] ReadBytes(string address, ushort count)
        {
            var item = new S7Addresss(address);
            return ReadBytes(item, count);
        }

        /// <summary>
        /// Read a single byte
        /// </summary>
        /// <param name="address">Address to read from</param>
        /// <returns>Byte value</returns>
        /// <exception cref="ArgumentNullException">Thrown when address is null</exception>
        public byte ReadByte(string address)
        {
            var result = ReadBytes(address, 1);
            return result[0];
        }

        /// <summary>
        /// Batch read bits, read by byte
        /// </summary>
        /// <param name="address">String address</param>
        /// <param name="count">Total number of bits to read</param>
        /// <returns>Result of the read operation</returns>
        public bool[] ReadBooleans(string address, ushort count)
        {
            var item = new S7Addresss(address);
            int fistBitLen = 8 - item.BitAddress;
            int lastBitLen = count - fistBitLen;
            int byteLength = lastBitLen % 8 > 0 ? 1 + lastBitLen / 8 + 1 : 1 + lastBitLen / 8;
            //为了减少读的频次，全部按字节进行读数据
            var result = ReadBytes(item, (ushort)byteLength);
            return result.ToBooleans().Slice(item.BitAddress, count);
        }

        /// <summary>
        /// Read a single bit
        /// </summary>
        /// <param name="address">String address</param>
        /// <returns>Execution result</returns>
        public bool ReadBoolean(string address)
        {
            var result = ReadBooleans(address, 1);
            return result[0];
        }

        private bool ReadBoolean(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte bitAddress = 0
        )
        {
            return EnqueueExecute(() =>
            {
                if (bitAddress > 7)
                    throw new ArgumentOutOfRangeException(
                        nameof(bitAddress),
                        bitAddress,
                        "Position must be less than 8"
                    );

                var sendData = GetReadVarPacket(
                    areaType,
                    S7VarType.Bit,
                    db,
                    wordAddress,
                    bitAddress,
                    1
                );
                var result = NoLockExecute(sendData);
                var payload = result.Slice(25);
                bool b = ((payload.FirstOrDefault() >> bitAddress) & 1) == 1;
                return b;
            });
        }

        /// <summary>
        /// Read multiple consecutive words
        /// </summary>
        /// <param name="address"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public ushort[] ReadWords(string address, byte count)
        {
            const byte byteLength = 2;
            var result = ReadBytes(address, (ushort)(count * byteLength));
            var values = result.ToUInt16Array();
            return values;
        }

        /// <summary>
        /// Read a single word
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public ushort ReadWord(string address)
        {
            var result = ReadWords(address, 1);
            return result[0];
        }

        /// <summary>
        /// Read multiple double words
        /// </summary>
        /// <param name="address"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public uint[] ReadDWords(string address, byte count)
        {
            const byte byteLength = 4;
            var result = ReadBytes(address, (ushort)(count * byteLength));
            var value = result.ToUInt32Array();
            return value;
        }

        /// <summary>
        /// Read a single double word
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public uint ReadDWord(string address)
        {
            var result = ReadDWords(address, 1);
            var value = result.FirstOrDefault();
            return value;
        }

        /// <summary>
        /// Read multiple continuous S7Int data
        /// </summary>
        /// <param name="address"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public short[] ReadInts(string address, byte count)
        {
            const byte byteLength = 2;
            var result = ReadBytes(address, (ushort)(count * byteLength));
            var values = result.ToInt16Array();
            return values;
        }

        /// <summary>
        /// Read a single S7Int data
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public short ReadInt(string address)
        {
            var result = ReadInts(address, 1);
            var value = result.FirstOrDefault();
            return value;
        }

        /// <summary>
        /// Read multiple consecutive S7DInt data
        /// </summary>
        /// <param name="address"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public int[] ReadDInts(string address, byte count)
        {
            const byte byteLength = 4;
            var result = ReadBytes(address, (ushort)(count * byteLength));
            var values = result.ToInt32Array();
            return values;
        }

        /// <summary>
        /// Read a single S7DInt data
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public int ReadDInt(string address)
        {
            var result = ReadDInts(address, 1);
            var value = result.FirstOrDefault();
            return value;
        }

        /// <summary>
        /// Read multiple consecutive floating-point values
        /// </summary>
        /// <param name="address"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public float[] ReadReals(string address, byte count)
        {
            const byte byteLength = 4;
            var result = ReadBytes(address, (ushort)(count * byteLength));
            var values = result.ToFloatArray();
            return values;
        }

        /// <summary>
        /// Read a single floating-point value
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public float ReadReal(string address)
        {
            var result = ReadReals(address, 1);
            var value = result.FirstOrDefault();
            return value;
        }

        /// <summary>
        /// Read multiple consecutive long floating-point values. Direct addressing is not supported.
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public double[] ReadLReals(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 8;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var values = result.ToDoubleArray();
            return values;
        }

        /// <summary>
        /// Read a single long floating-point value. Direct addressing is not supported.
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <returns></returns>
        public double ReadLReal(S7MemoryAreaType areaType, ushort db, int wordAddress)
        {
            var result = ReadLReals(areaType, db, wordAddress, 1);
            var value = result.FirstOrDefault();
            return value;
        }

        /// <summary>
        /// Read a string and return S7String
        /// </summary>
        /// <param name="dbNumber"></param>
        /// <param name="address"></param>
        /// <param name="stringLength"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public string ReadS7StringFromDataBlock(
            ushort dbNumber,
            ushort address,
            byte stringLength
        )
        {
            if (stringLength > S7StringExtension.S7StringMaximumLength)
                throw new ArgumentOutOfRangeException(
                    nameof(stringLength),
                    stringLength,
                    $"Read the maximum string length of {S7StringExtension.S7StringMaximumLength}"
                );
            var result = ReadStringFromDataBlock(dbNumber, address, (ushort)(stringLength + 2));
            string str = result.ToS7String();
            return str;
        }

        /// <summary>
        /// Read a string and return S7WString
        /// </summary>
        /// <param name="dbNumber"></param>
        /// <param name="address"></param>
        /// <param name="stringLength"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public string ReadS7WStringFromDataBlock(
            ushort dbNumber,
            ushort address,
            ushort stringLength
        )
        {
            if (stringLength > S7StringExtension.S7WStringMaximumLength)
                throw new ArgumentOutOfRangeException(
                    nameof(stringLength),
                    stringLength,
                    $"Read the maximum string length of {S7StringExtension.S7WStringMaximumLength}"
                );
            var result = ReadStringFromDataBlock(dbNumber, address, (ushort)(stringLength * 2 + 4));
            string str = result.ToS7WString();
            return str;
        }

        /// <summary>
        ///  Read S7Char
        /// </summary>
        /// <param name="dbNumber"></param>
        /// <param name="address"></param>
        /// <returns></returns>
        public char ReadS7CharFromDataBlock(ushort dbNumber, ushort address)
        {
            var result = ReadStringFromDataBlock(dbNumber, address, 1);
            var payload = result;
            var str = Encoding.ASCII.GetString(payload);
            char c = str.Length > 0 ? str[0] : char.MinValue;
            return c;
        }

        /// <summary>
        /// Read S7WChar
        /// </summary>
        /// <param name="dbNumber"></param>
        /// <param name="address"></param>
        /// <returns></returns>
        public string ReadS7WCharFromDataBlock(ushort dbNumber, ushort address)
        {
            var result = ReadStringFromDataBlock(dbNumber, address, 2);
            var str = Encoding.BigEndianUnicode.GetString(result);
            return str;
        }

        /// <summary>
        /// Read string to bytes
        /// </summary>
        /// <param name="dbNumber"></param>
        /// <param name="address"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private byte[] ReadStringFromDataBlock(
            ushort dbNumber,
            ushort address,
            ushort count
        )
        {
            return EnqueueExecute(() =>
            {
                var sendData = GetReadVarPacket(
                    S7MemoryAreaType.DataBlock,
                    S7VarType.Byte,
                    dbNumber,
                    address,
                    0,
                    count
                );
                var result = NoLockExecute(sendData);
                var values = result.Slice(25);
                return values;
            });
        }

        /// <summary>
        /// Read multiple structures
        /// </summary>
        /// <typeparam name="T">Structure type</typeparam>
        /// <param name="dbNumber">DB block</param>
        /// <param name="startAddress">Starting address</param>
        /// <param name="count">Total number of structures</param>
        /// <returns>Array of structures</returns>
        /// <exception cref="ArgumentNullException"></exception>

        public T[] ReadStructs<T>(ushort dbNumber, ushort startAddress, int count)
            where T : struct
        {
            var type = typeof(T);
            int len = S7StructType.GetStructSize(type);
            var values = new T[count];
            for (int i = 0; i < count; i++)
            {
                var result = ReadBytes(
                    S7MemoryAreaType.DataBlock,
                    dbNumber,
                    startAddress + len * i,
                    (ushort)len
                );
                var payload = result;
                var obj = S7StructType.ToStruct(type, payload);
                if (obj is null)
                    throw new ArgumentNullException(nameof(obj));
                values[i] = (T)obj;
            }
            return values;
        }

        /// <summary>
        /// Read a single structure
        /// </summary>
        /// <typeparam name="T">Structure type</typeparam>
        /// <param name="dbNumber">DB block</param>
        /// <param name="startAddress">Starting address</param>
        /// <returns></returns>
        public T ReadStruct<T>(ushort dbNumber, ushort startAddress)
            where T : struct
        {
            return ReadStructs<T>(dbNumber, startAddress, 1).FirstOrDefault();
        }

        /// <summary>
        /// Read DB block
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbNumber"></param>
        /// <param name="wordAddr"></param>
        /// <param name="count"></param>
        /// <param name="bitAddr"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public T[] ReadDataBlock<T>(
            ushort dbNumber,
            ushort wordAddr,
            ushort count,
            byte bitAddr = 0
        )
            where T : struct
        {
            T t = default;
            switch (t)
            {
                case bool:
                    {
                        int byteLength =
                            (bitAddr + count) % 8 > 0
                                ? (bitAddr + count) / 8 + 1
                                : (bitAddr + count) / 8;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)byteLength
                        );
                        var values = result;
                        var bs = values.ToBooleans().Slice(bitAddr, count);
                        if (bs is T[] val)
                            return val;
                        break;
                    }
                case short:
                    {
                        const byte byteLength = 2;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToInt16Array();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                case ushort:
                    {
                        const byte byteLength = 2;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToUInt16Array();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                case int:
                    {
                        const byte byteLength = 4;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToInt32Array();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                case uint:
                    {
                        const byte byteLength = 4;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToUInt32Array();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                case long:
                    {
                        const byte byteLength = 8;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToInt64Array();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                case ulong:
                    {
                        const byte byteLength = 8;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToUInt64Array();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                case float:
                    {
                        const byte byteLength = 4;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToFloatArray();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                case double:
                    {
                        const byte byteLength = 8;
                        var result = ReadBytes(
                            S7MemoryAreaType.DataBlock,
                            dbNumber,
                            wordAddr,
                            (ushort)(count * byteLength)
                        );
                        var buffer = result.ToDoubleArray();
                        if (buffer is T[] val)
                            return val;
                        break;
                    }
                default:
                    var type = t.GetType();
                    if (!type.IsPrimitive && !type.IsEnum && type.IsValueType)
                    {
                        var result = ReadStructs<T>(dbNumber, wordAddr, count);
                    }

                    break;
            }

            throw new ArgumentException($"Type is not supported,{t.GetType().Name}");
        }

        /// <summary>
        /// Read DB block
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbNumber"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <returns></returns>
        public T ReadDataBlock<T>(ushort dbNumber, ushort wordAddr, byte bitAddr = 0)
            where T : struct
        {
            var result = ReadDataBlock<T>(dbNumber, wordAddr, 1, bitAddr);
            var value = result.FirstOrDefault();
            return value;
        }

        /// <summary>
        /// Read multiple times, unit: ms
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns>
        /// Range: T#-24d_20h_31m_23s_648ms to T#24d_20h_31m_23s_647ms
        /// Storage format: -2,147,483,648 ms to +2,147,483,647 ms
        /// </returns>
        public TimeSpan[] ReadTimes(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 4;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var value = result.ToTimes();
            return value;
        }

        /// <summary>
        /// Read a single time, unit: ms
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <returns>
        /// Range: T#-24d_20h_31m_23s_648ms to T#24d_20h_31m_23s_647ms
        /// Storage format: -2,147,483,648 ms to +2,147,483,647 ms
        /// </returns>
        public TimeSpan ReadTime(S7MemoryAreaType areaType, ushort db, int wordAddress)
        {
            var result = ReadTimes(areaType, db, wordAddress, 1);
            return result[0];
        }

        /// <summary>
        /// Read consecutive LTime values, unit: nanoseconds
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public TimeSpan[] ReadLTimes(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 8;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var value = result.ToLTimes();
            return value;
        }

        /// <summary>
        /// Read LTime value, unit: nanoseconds
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <returns></returns>
        public TimeSpan ReadLTime(S7MemoryAreaType areaType, ushort db, int wordAddress)
        {
            var result = ReadLTimes(areaType, db, wordAddress, 1);
            var value = result.FirstOrDefault();
            return value;
        }

        /// <summary>
        /// Read consecutive DateAndTime values
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public DateTime[] ReadDateAndTimes(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 8;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var payload = result;
            var dts = new DateTime[payload.Length / byteLength];
            for (int i = 0; i < payload.Length; i += 8)
            {
                dts[i / byteLength] = payload.Slice(i, byteLength).ToDateTime();
            }
            return dts;
        }

        /// <summary>
        /// Read a single DateAndTime value
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <returns></returns>
        public DateTime ReadDateAndTime(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress
        )
        {
            var resul = ReadDateAndTimes(areaType, db, wordAddress, 1);
            var value = resul[0];
            return value;
        }

        /// <summary>
        /// Read consecutive TimeOfDay (TOD) values
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns>Range: TOD#0:0:0.0 to TOD#23:59:59.999</returns>
        public TimeSpan[] ReadTimeOfDays(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 4;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var payload = result;
            var ts = new TimeSpan[count];
            for (int i = 0; i < payload.Length; i += byteLength)
            {
                ts[i / byteLength] = payload.Slice(i, byteLength).ToTimeOfDay();
            }
            return ts;
        }

        /// <summary>
        /// Read consecutive LTimeOfDay (LTOD) values
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public TimeSpan[] ReadLTimeOfDays(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 8;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var payload = result;
            var ts = new TimeSpan[count];
            for (int i = 0; i < payload.Length; i += byteLength)
            {
                ts[i / byteLength] = payload.Slice(i, byteLength).ToLTimeOfDay();
            }
            return ts;
        }

        /// <summary>
        /// Read a single LTimeOfDay (LTOD) value
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <returns></returns>
        public TimeSpan ReadLTimeOfDay(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress
        )
        {
            var result = ReadLTimeOfDays(areaType, db, wordAddress, 1);
            var value = result[0];
            return value;
        }

        /// <summary>
        /// Read consecutive DateTimeLong (DTL) values
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns>Range: DTL#1970-01-01-00:00:00.0 to DTL#2262-04-11-23:47:16.854775807</returns>
        public DateTime[] ReadDtls(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 12;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var payload = result;
            var dts = new DateTime[payload.Length / byteLength];
            for (int i = 0; i < payload.Length; i += byteLength)
            {
                dts[i / byteLength] = payload.Slice(i, byteLength).ToDtl();
            }
            return dts;
        }

        /// <summary>
        /// Read a single DateTimeLong (DTL) value
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <returns></returns>
        public DateTime ReadDtl(S7MemoryAreaType areaType, ushort db, int wordAddress)
        {
            var result = ReadDtls(areaType, db, wordAddress, 1);
            var value = result[0];
            return value;
        }

        /// <summary>
        /// Read continuous Date data
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public DateTime[] ReadDates(
            S7MemoryAreaType areaType,
            ushort db,
            int wordAddress,
            byte count
        )
        {
            const byte byteLength = 2;
            var result = ReadBytes(areaType, db, wordAddress, (ushort)(count * byteLength));
            var payload = result;
            var dts = new DateTime[payload.Length / byteLength];
            for (int i = 0; i < payload.Length; i += byteLength)
            {
                dts[i / byteLength] = payload.Slice(i, byteLength).ToDate();
            }
            return dts;
        }

        /// <summary>
        /// Read date
        /// </summary>
        /// <param name="areaType"></param>
        /// <param name="db"></param>
        /// <param name="wordAddress"></param>
        /// <returns></returns>
        public DateTime ReadDate(S7MemoryAreaType areaType, ushort db, int wordAddress)
        {
            var result = ReadDates(areaType, db, wordAddress, 1);
            var value = result[0];
            return value;
        }

        /// <summary>
        /// Read
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public object Read(string address, byte count = 1)
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    count,
                    "Read length must be > 0"
                );

            var item = new S7Addresss(address);
            if (item.VarType == S7VarType.Bit)
            {
                if (count == 1)
                {
                    var result = ReadBoolean(item.Address);
                    return result;
                }
                else
                {
                    var result = ReadBooleans(item.Address, count);
                    return result;
                }
            }
            else
            {
                var result = ReadBytes(item, (ushort)(item.ByteLength * count));
                var payload = result;
                object value;
                switch (item.VarType)
                {
                    case S7VarType.Byte:
                        {
                            value = count == 1 ? payload[0] : payload;
                            break;
                        }
                    case S7VarType.Word:
                        {
                            value = count == 1 ? payload.ToUInt16() : payload.ToUInt16Array();
                            break;
                        }
                    case S7VarType.DWord:
                        {
                            value = count == 1 ? payload.ToUInt32() : payload.ToUInt32Array();
                            break;
                        }
                    case S7VarType.Int:
                        {
                            value = count == 1 ? payload.ToInt16() : payload.ToInt16Array();
                            break;
                        }
                    case S7VarType.DInt:
                        {
                            value = count == 1 ? payload.ToInt32() : payload.ToInt32Array();
                            break;
                        }
                    case S7VarType.Real:
                        {
                            value = count == 1 ? payload.ToFloat() : payload.ToFloatArray();
                            break;
                        }
                    case S7VarType.LReal:
                        throw new InvalidOperationException(
                            $"Please call {nameof(ReadLReals)} or {nameof(ReadLReal)}."
                        );
                    case S7VarType.String:
                        throw new InvalidOperationException(
                            $"Please call {nameof(ReadS7CharFromDataBlock)} or {nameof(ReadS7WCharFromDataBlock)}."
                        );
                    case S7VarType.S7String:
                        throw new InvalidOperationException(
                            $"Please call {nameof(ReadS7StringFromDataBlock)}."
                        );
                    case S7VarType.S7WString:
                        throw new InvalidOperationException(
                            $"Please call {nameof(ReadS7WStringFromDataBlock)}."
                        );
                    case S7VarType.Timer:
                        {
                            if (count == 1)
                            {
                                value = payload.ToTimer();
                            }
                            else
                            {
                                var buff = new double[payload.Length / 4];
                                for (int i = 0; i < payload.Length; i += 4)
                                {
                                    buff[i / 4] = payload.Slice(i, 4).ToTimer();
                                }
                                value = buff;
                            }
                            break;
                        }
                    case S7VarType.Counter:
                        {
                            value = count == 1 ? payload.ToUInt16() : payload.ToUInt16Array();
                            break;
                        }
                    case S7VarType.DateTime:
                        {
                            if (count == 1)
                            {
                                value = payload.ToDateTime();
                            }
                            else
                            {
                                var buff = new DateTime[payload.Length / 8];
                                for (int i = 0; i < payload.Length; i += 8)
                                {
                                    buff[i / 8] = payload.Slice(i, 8).ToDateTime();
                                }
                                value = buff;
                            }
                            break;
                        }
                    case S7VarType.Date:
                        {
                            if (count == 1)
                            {
                                value = payload.ToDate();
                            }
                            else
                            {
                                var buff = new DateTime[payload.Length / 2];
                                for (int i = 0; i < payload.Length; i += 2)
                                {
                                    buff[i / 2] = payload.Slice(i, 2).ToDate();
                                }
                                value = buff;
                            }
                            break;
                        }
                    case S7VarType.DateTimeLong:
                        {
                            if (count == 1)
                            {
                                value = payload.ToDtl();
                            }
                            else
                            {
                                var buff = new DateTime[payload.Length / 12];
                                for (int i = 0; i < payload.Length; i += 12)
                                {
                                    buff[i / 12] = payload.Slice(i, 12).ToDtl();
                                }
                                value = buff;
                            }
                            break;
                        }
                    case S7VarType.Time:
                        {
                            value =
                                count == 1
                                    ? TimeSpan.FromMilliseconds(payload.ToInt32())
                                    : payload
                                        .ToInt32Array()
                                        .Select(c => TimeSpan.FromMilliseconds(c))
                                        .ToArray();
                            break;
                        }
                    default:
                        throw new Exception($"Not supped type `{item.VarType}`");
                }
                return value;
            }
        }
    }
}
