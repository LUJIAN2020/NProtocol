using System;
using System.Collections;
using System.Linq;
using System.Runtime.InteropServices;

namespace NProtocol.Extensions
{
    /// <summary>
    /// BitConverter扩展方法，实现大小端序方法,默认为小端序
    /// </summary>
    public static class BitConverterExtension
    {
        /// <summary>
        /// true=小端序 false=大端序
        /// </summary>
        public readonly static bool IsLittleEndian = BitConverter.IsLittleEndian;

        /// <summary>
        /// byte to bool[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this byte value)
        {
            bool[] bs = new bool[8];
            for (int i = 0; i < 8; i++)
            {
                bs[i] = (value >> i & 0x01) == 1;
            }
            return bs;
        }

        /// <summary>
        /// byte[] to bool[]
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this byte[] bytes)
        {
            bool[] result = new bool[bytes.Length * 8];
            for (int i = 0; i < bytes.Length; i++)
            {
                int offset = i * 8;
                byte value = bytes[i];
                for (int j = 0; j < 8; j++)
                {
                    result[offset + j] = (value & (1 << j)) != 0;
                }
            }
            return result;
        }

        /// <summary>
        /// Int16 to bool[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this short value, bool isLittleEndian = true)
        {
            return ((ushort)value).ToBooleans(isLittleEndian);
        }

        /// <summary>
        /// UInt16 to bool[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this ushort value, bool isLittleEndian = true)
        {
            bool[] result = new bool[16];
            for (int i = 0; i < 16; i++)
            {
                int byteIndex = i >> 3;
                int bitIndex = i & 7;
                if (!isLittleEndian)
                {
                    byteIndex = 1 - byteIndex;
                }
                result[i] = (value & (1 << (byteIndex * 8 + bitIndex))) != 0;
            }
            return result;
        }

        /// <summary>
        /// Int32 to bool[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this int value, bool isLittleEndian = true)
        {
            return ((uint)value).ToBooleans(isLittleEndian);
        }

        /// <summary>
        /// UInt32 to bool[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this uint value, bool isLittleEndian = true)
        {
            bool[] result = new bool[32];
            for (int i = 0; i < 32; i++)
            {
                int byteIndex = i >> 3;
                int bitIndex = i & 7;
                if (!isLittleEndian)
                {
                    byteIndex = 3 - byteIndex;
                }
                result[i] = (value & (1u << (byteIndex * 8 + bitIndex))) != 0;
            }
            return result;
        }

        /// <summary>
        /// Int64 to bool[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this long value, bool isLittleEndian = true)
        {
            return ((ulong)value).ToBooleans(isLittleEndian);
        }

        /// <summary>
        /// UInt64 to bool[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this ulong value, bool isLittleEndian = true)
        {
            bool[] result = new bool[64];
            for (int i = 0; i < 64; i++)
            {
                int byteIndex = i >> 3;
                int bitIndex = i & 7;
                if (!isLittleEndian)
                {
                    byteIndex = 7 - byteIndex;
                }
                result[i] = (value & (1UL << (byteIndex * 8 + bitIndex))) != 0;
            }
            return result;
        }

        /// <summary>
        /// Int16[] to bool[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this short[] values, bool isLittleEndian = true)
        {
            return values.ToBytes(isLittleEndian).ToBooleans();
        }

        /// <summary>
        /// UInt16[] to bool[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this ushort[] values, bool isLittleEndian = true)
        {
            return values.ToBytes(isLittleEndian).ToBooleans();
        }

        /// <summary>
        /// Int32[] to bool[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this int[] values, bool isLittleEndian = true)
        {
            return values.ToBytes(isLittleEndian).ToBooleans();
        }

        /// <summary>
        /// UInt32[] to bool[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this uint[] values, bool isLittleEndian = true)
        {
            return values.ToBytes(isLittleEndian).ToBooleans();
        }

        /// <summary>
        /// Int64[] to bool[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this long[] values, bool isLittleEndian = true)
        {
            return values.ToBytes(isLittleEndian).ToBooleans();
        }

        /// <summary>
        /// UInt64[] to bool[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static bool[] ToBooleans(this ulong[] values, bool isLittleEndian = true)
        {
            return values.ToBytes(isLittleEndian).ToBooleans();
        }

        /// <summary>
        /// bool[] to byte
        /// </summary>
        /// <param name="bs"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">数组长度必须<=8</exception>
        public static byte ToByte(this bool[] bs)
        {
            if (bs.Length > 8)
                throw new ArgumentOutOfRangeException(nameof(bs), bs.Length, "The array length must be <= 8");

            byte b = 0;
            for (int i = 0; i < bs.Length; i++)
            {
                if (bs[i])
                {
                    b += (byte)(1 << i);
                }
            }
            return b;
        }

        /// <summary>
        /// bool[] to byte[]
        /// </summary>
        /// <param name="bs">bool数组</param>
        /// <returns></returns>
        public static byte[] ToBytes(this bool[] bs)
        {
            int length = bs.Length;
            byte[] buffer = new byte[(length + 7) / 8];
            for (int i = 0; i < length; i++)
            {
                if (bs[i])
                    buffer[i >> 3] |= (byte)(1 << (i & 7));
            }
            return buffer;
        }

        /// <summary>
        /// Int16 to bte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian">默认小端序</param>
        /// <returns></returns>
        public static byte[] ToBytes(this short value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// UInt16 to byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this ushort value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// Int32 to byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this int value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// UInt32 to byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this uint value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// Int64 to byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this long value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// UInt64 to byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this ulong value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// float to byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this float value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// double to byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this double value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (isLittleEndian) return bytes;

            Array.Reverse(bytes);
            return bytes;
        }

        /// <summary>
        /// Int16[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this short[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] bytes = ToBytes(values[i], isLittleEndian);
                buffer[i * 2] = bytes[0];
                buffer[i * 2 + 1] = bytes[1];
            }
            return buffer;
        }

        /// <summary>
        /// UInt16[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this ushort[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] bytes = ToBytes(values[i], isLittleEndian);
                buffer[i * 2] = bytes[0];
                buffer[i * 2 + 1] = bytes[1];
            }
            return buffer;
        }

        /// <summary>
        /// Int32[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this int[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 4];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] bytes = values[i].ToBytes(isLittleEndian);
                buffer[i * 4] = bytes[0];
                buffer[i * 4 + 1] = bytes[1];
                buffer[i * 4 + 2] = bytes[2];
                buffer[i * 4 + 3] = bytes[3];
            }
            return buffer;
        }

        /// <summary>
        /// UInt32[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this uint[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 4];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] bytes = values[i].ToBytes(isLittleEndian);
                buffer[i * 4] = bytes[0];
                buffer[i * 4 + 1] = bytes[1];
                buffer[i * 4 + 2] = bytes[2];
                buffer[i * 4 + 3] = bytes[3];
            }
            return buffer;
        }

        /// <summary>
        /// Int32[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this long[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 8];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] bytes = values[i].ToBytes(isLittleEndian);
                buffer[i * 8] = bytes[0];
                buffer[i * 8 + 1] = bytes[1];
                buffer[i * 8 + 2] = bytes[2];
                buffer[i * 8 + 3] = bytes[3];
                buffer[i * 8 + 4] = bytes[4];
                buffer[i * 8 + 5] = bytes[5];
                buffer[i * 8 + 6] = bytes[6];
                buffer[i * 8 + 7] = bytes[7];
            }
            return buffer;
        }

        /// <summary>
        /// UInt32[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this ulong[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 8];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] bytes = values[i].ToBytes(isLittleEndian);
                buffer[i * 8] = bytes[0];
                buffer[i * 8 + 1] = bytes[1];
                buffer[i * 8 + 2] = bytes[2];
                buffer[i * 8 + 3] = bytes[3];
                buffer[i * 8 + 4] = bytes[4];
                buffer[i * 8 + 5] = bytes[5];
                buffer[i * 8 + 6] = bytes[6];
                buffer[i * 8 + 7] = bytes[7];
            }
            return buffer;
        }

        /// <summary>
        /// float[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this float[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 4];
            for (int i = 0; i < values.Length; i++)
            {
                var buf = values[i].ToBytes(isLittleEndian);
                buffer[i * 4] = buf[0];
                buffer[i * 4 + 1] = buf[1];
                buffer[i * 4 + 2] = buf[2];
                buffer[i * 4 + 3] = buf[3];
            }
            return buffer;
        }

        /// <summary>
        /// double[] to byte[]
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytes(this double[] values, bool isLittleEndian = true)
        {
            byte[] buffer = new byte[values.Length * 8];
            for (int i = 0; i < values.Length; i++)
            {
                var buf = values[i].ToBytes(isLittleEndian);
                buffer[i * 8] = buf[0];
                buffer[i * 8 + 1] = buf[1];
                buffer[i * 8 + 2] = buf[2];
                buffer[i * 8 + 3] = buf[3];
                buffer[i * 8 + 4] = buf[4];
                buffer[i * 8 + 5] = buf[5];
                buffer[i * 8 + 6] = buf[6];
                buffer[i * 8 + 7] = buf[7];
            }
            return buffer;
        }

        /// <summary>
        /// byte[] to Int16
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static short ToInt16(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToInt16(0, isLittleEndian);
        }
        public static short ToInt16(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (start < 0 || start > buffer.Length - 2)
                throw new ArgumentOutOfRangeException(nameof(buffer), buffer.Length, "The array length must be > start + 2");

            if (isLittleEndian)
            {
                return (short)(buffer[start] | (buffer[start + 1] << 8));
            }
            else
            {
                return (short)((buffer[start] << 8) | buffer[start + 1]);
            }
        }

        /// <summary>
        /// byte[] to UInt16
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static ushort ToUInt16(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToUInt16(0, isLittleEndian);
        }
        public static ushort ToUInt16(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (start < 0 || start > buffer.Length - 2)
                throw new ArgumentOutOfRangeException(nameof(buffer), buffer.Length, "The array length must be > start + 2");

            if (isLittleEndian)
            {
                return (ushort)(buffer[start] | (buffer[start + 1] << 8));
            }
            else
            {
                return (ushort)((buffer[start] << 8) | buffer[start + 1]);
            }
        }

        /// <summary>
        /// byte[] to Int32
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static int ToInt32(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToInt32(0, isLittleEndian);
        }
        public static int ToInt32(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (start < 0 || start > buffer.Length - 4)
                throw new ArgumentOutOfRangeException(nameof(buffer), buffer.Length, "The array length must be > start + 4");

            if (isLittleEndian)
            {
                return buffer[start]
                     | (buffer[start + 1] << 8)
                     | (buffer[start + 2] << 16)
                     | (buffer[start + 3] << 24);
            }
            else
            {
                return (buffer[start] << 24)
                     | (buffer[start + 1] << 16)
                     | (buffer[start + 2] << 8)
                     | buffer[start + 3];
            }
        }

        /// <summary>
        /// byte[] to UInt32
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static uint ToUInt32(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToUInt32(0, isLittleEndian);
        }
        public static uint ToUInt32(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (start < 0 || start > buffer.Length - 4)
                throw new ArgumentOutOfRangeException(nameof(buffer), buffer.Length, "The array length must be > start + 4");

            if (isLittleEndian)
            {
                return buffer[start]
                     | ((uint)buffer[start + 1] << 8)
                     | ((uint)buffer[start + 2] << 16)
                     | ((uint)buffer[start + 3] << 24);
            }
            else
            {
                return ((uint)buffer[start] << 24)
                     | ((uint)buffer[start + 1] << 16)
                     | ((uint)buffer[start + 2] << 8)
                     | buffer[start + 3];
            }
        }

        /// <summary>
        /// byte[] to Int64
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static long ToInt64(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToInt64(0, isLittleEndian);
        }
        public static long ToInt64(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 8)
                throw new ArgumentOutOfRangeException(nameof(start));

            if (isLittleEndian)
            {
                return (long)buffer[start]
                     | ((long)buffer[start + 1] << 8)
                     | ((long)buffer[start + 2] << 16)
                     | ((long)buffer[start + 3] << 24)
                     | ((long)buffer[start + 4] << 32)
                     | ((long)buffer[start + 5] << 40)
                     | ((long)buffer[start + 6] << 48)
                     | ((long)buffer[start + 7] << 56);
            }

            return ((long)buffer[start] << 56)
                 | ((long)buffer[start + 1] << 48)
                 | ((long)buffer[start + 2] << 40)
                 | ((long)buffer[start + 3] << 32)
                 | ((long)buffer[start + 4] << 24)
                 | ((long)buffer[start + 5] << 16)
                 | ((long)buffer[start + 6] << 8)
                 | buffer[start + 7];
        }

        /// <summary>
        /// byte[] to UInt64
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static ulong ToUInt64(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToUInt64(0, isLittleEndian);
        }
        public static ulong ToUInt64(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 8)
                throw new ArgumentOutOfRangeException(nameof(start));

            if (isLittleEndian)
            {
                return buffer[start]
                     | ((ulong)buffer[start + 1] << 8)
                     | ((ulong)buffer[start + 2] << 16)
                     | ((ulong)buffer[start + 3] << 24)
                     | ((ulong)buffer[start + 4] << 32)
                     | ((ulong)buffer[start + 5] << 40)
                     | ((ulong)buffer[start + 6] << 48)
                     | ((ulong)buffer[start + 7] << 56);
            }

            return ((ulong)buffer[start] << 56)
                 | ((ulong)buffer[start + 1] << 48)
                 | ((ulong)buffer[start + 2] << 40)
                 | ((ulong)buffer[start + 3] << 32)
                 | ((ulong)buffer[start + 4] << 24)
                 | ((ulong)buffer[start + 5] << 16)
                 | ((ulong)buffer[start + 6] << 8)
                 | buffer[start + 7];
        }

        /// <summary>
        /// byte[] to float
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static float ToFloat(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToFloat(0, isLittleEndian);
        }
        public static float ToFloat(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 4)
                throw new ArgumentOutOfRangeException(nameof(start));

            if (isLittleEndian == BitConverter.IsLittleEndian)
            {
                return BitConverter.ToSingle(buffer, start);
            }

            return BitConverter.ToSingle(new byte[]
            {
                buffer[start + 3],
                buffer[start + 2],
                buffer[start + 1],
                buffer[start]
            }, 0);
        }

        /// <summary>
        /// byte[] to double
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static double ToDouble(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToDouble(0, isLittleEndian);
        }
        public static double ToDouble(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 8)
                throw new ArgumentOutOfRangeException(nameof(start));

            if (isLittleEndian)
            {
                return BitConverter.ToDouble(buffer, start);
            }

            return BitConverter.ToDouble(new byte[]
            {
                buffer[start + 7],
                buffer[start + 6],
                buffer[start + 5],
                buffer[start + 4],
                buffer[start + 3],
                buffer[start + 2],
                buffer[start + 1],
                buffer[start]
            }, 0);
        }

        /// <summary>
        /// byte[] to Int16[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static short[] ToInt16Array(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToInt16Array(0, isLittleEndian);
        }
        public static short[] ToInt16Array(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 2)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 2;
            var result = new short[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToInt16(start + i * 2, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to UInt16[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static ushort[] ToUInt16Array(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToUInt16Array(0, isLittleEndian);
        }
        public static ushort[] ToUInt16Array(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 2)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 2;
            var result = new ushort[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToUInt16(start + i * 2, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to Int32[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static int[] ToInt32Array(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToInt32Array(0, isLittleEndian);
        }
        public static int[] ToInt32Array(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 4)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 4;
            var result = new int[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToInt32(start + i * 4, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to UInt32[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static uint[] ToUInt32Array(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToUInt32Array(0, isLittleEndian);
        }
        public static uint[] ToUInt32Array(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 4)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 4;
            var result = new uint[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToUInt32(start + i * 4, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to float[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static float[] ToFloatArray(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToFloatArray(0, isLittleEndian);
        }
        public static float[] ToFloatArray(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 4)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 4;
            var result = new float[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToFloat(start + i * 4, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to double[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static double[] ToDoubleArray(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToDoubleArray(0, isLittleEndian);
        }
        public static double[] ToDoubleArray(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 8)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 8;
            var result = new double[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToDouble(start + i * 8, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to Int64[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static long[] ToInt64Array(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToInt64Array(0, isLittleEndian);
        }
        public static long[] ToInt64Array(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 8)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 8;
            var result = new long[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToInt64(start + i * 8, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to UInt64[]
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static ulong[] ToUInt64Array(this byte[] buffer, bool isLittleEndian = true)
        {
            return buffer.ToUInt64Array(0, isLittleEndian);
        }
        public static ulong[] ToUInt64Array(this byte[] buffer, int start, bool isLittleEndian = true)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));

            if (start < 0 || start > buffer.Length - 8)
                throw new ArgumentOutOfRangeException(nameof(start));

            int length = (buffer.Length - start) / 8;
            var result = new ulong[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = buffer.ToUInt64(start + i * 8, isLittleEndian);
            }
            return result;
        }

        /// <summary>
        /// byte[] to array 只支持基础类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static T[] ToValueArrayFromBytes<T>(this byte[] buffer, bool isLittleEndian = true)
            where T : struct
        {
            int typeSize = Marshal.SizeOf(typeof(T));
            if (buffer.Length < typeSize)
                throw new ArgumentOutOfRangeException(
                    nameof(buffer.Length),
                    buffer.Length,
                    $"The array length must be > {typeSize}"
                );

            if (buffer.Length % typeSize > 0)
                throw new ArgumentOutOfRangeException(
                    nameof(buffer.Length),
                    buffer.Length,
                    $"This type `{nameof(T)}`, the buffer length must be a multiple of {typeSize}"
                );

            T t = default;
            switch (t)
            {
                case short:
                    if (buffer.ToInt16Array(isLittleEndian) is T[] value1)
                        return value1;
                    break;
                case ushort:
                    if (buffer.ToUInt16Array(isLittleEndian) is T[] value2)
                        return value2;
                    break;
                case int:
                    if (buffer.ToInt32Array(isLittleEndian) is T[] value3)
                        return value3;
                    break;
                case uint:
                    if (buffer.ToUInt32Array(isLittleEndian) is T[] value4)
                        return value4;
                    break;
                case long:
                    if (buffer.ToInt64Array(isLittleEndian) is T[] value5)
                        return value5;
                    break;
                case ulong:
                    if (buffer.ToUInt64Array(isLittleEndian) is T[] value6)
                        return value6;
                    break;
                case float:
                    if (buffer.ToFloatArray(isLittleEndian) is T[] value7)
                        return value7;
                    break;
                case double:
                    if (buffer.ToDoubleArray(isLittleEndian) is T[] value8)
                        return value8;
                    break;
            }
            throw new ArgumentException($"`{nameof(T)}` type not supported");
        }

        /// <summary>
        /// byte[] to value, Only basic types are supported
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="buffer"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static T ToValueFromBytes<T>(this byte[] buffer, bool isLittleEndian = true)
            where T : struct
        {
            return buffer.ToValueArrayFromBytes<T>(isLittleEndian).FirstOrDefault();
        }

        /// <summary>
        /// The value type is converted to a byte array. Only basic types are supported
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static byte[] ToBytesFromValue<T>(this T value, bool isLittleEndian = true)
            where T : struct =>
            value switch
            {
                short val => val.ToBytes(isLittleEndian),
                ushort val => val.ToBytes(isLittleEndian),
                int val => val.ToBytes(isLittleEndian),
                uint val => val.ToBytes(isLittleEndian),
                float val => val.ToBytes(isLittleEndian),
                long val => val.ToBytes(isLittleEndian),
                ulong val => val.ToBytes(isLittleEndian),
                double val => val.ToBytes(isLittleEndian),
                _ => throw new ArgumentException(
                    $"`{nameof(T)}` type not supported",
                    nameof(value)
                ),
            };

        /// <summary>
        /// Value type array converted to byte array only supports basic types
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static byte[] ToBytesFromValues<T>(this T[] values, bool isLittleEndian = true)
            where T : struct =>
            values.SelectMany(c => c.ToBytesFromValue(isLittleEndian)).ToArray();

        /// <summary>
        /// Word Convert to 16 bits
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static bool[] ToBooleansFromWord(this ushort[] values, bool isLittleEndian = true)
        {
            if (values.Length == 0)
                throw new ArgumentOutOfRangeException(
                    nameof(values.Length),
                    values.Length,
                    "The array length must be > 0"
                );

            var bits = new bool[values.Length * 2 * 8];
            for (int i = 0; i < values.Length; i++)
            {
                var buffer = BitConverter.GetBytes(values[i]);
                if (isLittleEndian)
                    Array.Reverse(buffer);
                var bs = buffer.ToBooleansFromWord(isLittleEndian);
                Buffer.BlockCopy(bs, 0, bits, i * 16, 16);
            }
            return bits;
        }

        /// <summary>
        /// 2 bytes of Word to 16 bits
        /// </summary>
        /// <param name="values"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static bool[] ToBooleansFromWord(this byte[] values, bool isLittleEndian = true)
        {
            if (values.Length < 2 || values.Length % 2 > 0)
                throw new ArgumentOutOfRangeException(
                    nameof(values.Length),
                    values.Length,
                    "The array length must be even"
                );

            var bits = new bool[values.Length * 8];
            var bitArray = new BitArray(values);
            if (isLittleEndian)
            {
                for (int i = 0; i < bitArray.Count; i += 16)
                {
                    for (int j = 8; j < 16; j++)
                    {
                        bits[i + j - 8] = bitArray[i + j];
                    }
                    for (int j = 0; j < 8; j++)
                    {
                        bits[i + j + 8] = bitArray[i + j];
                    }
                }
            }
            else
            {
                for (int i = 0; i < bitArray.Count; i++)
                {
                    bits[i] = bitArray[i];
                }
            }
            return bits;
        }
    }
}
