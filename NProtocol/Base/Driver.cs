using NProtocol.Connectors;
using NProtocol.Enums;
using NProtocol.Exceptions;
using NProtocol.Extensions;
using System;
using System.Diagnostics;

namespace NProtocol.Base
{
    public abstract class DriverBase : IDriver
    {
        private int readTimeout = 1000;
        private int writeTimeout = 1000;
        private readonly object _lock = new();
        private readonly IConnector connecter;

        /// <summary>
        /// Records read/write raw message data, performance loss, do not enable if not necessary
        /// </summary>
        public LogRawHandler? LogRaw { get; set; }

        public DriverBase(IParameter parameter, ConnectMode mode)
        {
            connecter = CreateConnector(parameter, mode);
            Parameter = parameter;
            ConnectMode = mode;
        }

        public IParameter Parameter { get; }
        public ConnectMode ConnectMode { get; }

        private IConnector CreateConnector(IParameter parameter, ConnectMode mode) =>
            mode switch
            {
                ConnectMode.SerialPort => new SerialPortConnector(parameter),
                ConnectMode.Tcp => new TcpConnector(parameter),
                ConnectMode.Udp => new UdpConnector(parameter),
                _ => throw new ArgumentException($"Unsupported connection types `{mode}`"),
            };

        /// <summary>
        /// The size of the data cache received
        /// </summary>
        public int ReceivedBufferSize { get; set; } = 1024 * 1024;
        public bool Connected => connecter.Connected;

        /// <summary>
        /// Drive ID
        /// Serial port communication is usually a serial port name
        /// Network communications are generally local and remote IP addresses and port numbers
        /// </summary>
        public string DriverId => connecter.DriverId;
        public int ReadTimeout
        {
            get { return readTimeout; }
            set
            {
                readTimeout = value;
                if (connecter != null)
                {
                    connecter.ReadTimeout = value;
                }
            }
        }
        public int WriteTimeout
        {
            get { return writeTimeout; }
            set
            {
                writeTimeout = value;
                if (connecter != null)
                {
                    connecter.WriteTimeout = value;
                }
            }
        }

        /// <summary>
        /// Verify whether the received data is correct
        /// </summary>
        /// <param name="writeData">write data</param>
        /// <param name="readData">read data</param>
        /// <returns></returns>
        protected abstract bool ValidateReceivedData(byte[] writeData, byte[] readData, int size);

        /// <summary>
        /// Join the team and execute
        /// </summary>
        /// <param name="action"></param>
        protected void EnqueueExecute(Action action)
        {
            lock (_lock)
            {
                action.Invoke();
            }
        }

        /// <summary>
        /// Join the team and execute
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func"></param>
        /// <returns></returns>
        protected T EnqueueExecute<T>(Func<T> func)
        {
            lock (_lock)
            {
                return func.Invoke();
            }
        }

        /// <summary>
        /// The command is not locked
        /// </summary>
        /// <param name="writeData"></param>
        /// <returns></returns>
        protected byte[] NoLockExecute(byte[] writeData)
        {
            long start = Stopwatch.GetTimestamp();
            Write(writeData, 0, writeData.Length);
            int offset = 0;
            var readData = new byte[1024 * 10];
            while (true)
            {
                var len = Read(readData, offset, 1024);
                if (len > 0)
                {
                    offset += len;
                    if (ValidateReceivedData(writeData, readData, offset))
                    {
                        return readData.Slice(0, offset);
                    }
                }

                ThrowLoopTimeoutException(start);
            }
        }

        /// <summary>
        /// An exception is thrown for timeout
        /// </summary>
        /// <param name="inLoopTime"></param>
        /// <exception cref="LoopTimeoutException"></exception>
        private void ThrowLoopTimeoutException(double start)
        {
            double totalMilliseconds = (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
            if (totalMilliseconds > ReadTimeout)
            {
                DiscardBuffer();
                throw new LoopTimeoutException("Loop Read Data Timeout", DriverId);
            }
        }

        /// <summary>
        /// Execute an unconditional command not locked
        /// </summary>
        /// <param name="writeData"></param>
        protected void NoLockExecuteNoResponse(byte[] writeData)
        {
            connecter.Write(writeData, 0, writeData.Length);
        }

        public void Connect()
        {
            connecter.Connect();
        }

        public void Close()
        {
            connecter.Close();
        }

        public void Dispose()
        {
            connecter.Dispose();
        }

        public int Write(byte[] writeData, int offset, int size)
        {
            int cnt = connecter.Write(writeData, offset, size);
            if (LogRaw != null)
            {
                if (cnt == size)
                {
                    LogRaw.Invoke(DriverId, RW.W, writeData);
                }
                else
                {
                    LogRaw.Invoke(DriverId, RW.W, writeData.Slice(0, cnt));
                }
            }
            return cnt;
        }

        public int Read(byte[] buffer, int offset, int size)
        {
            var cnt = connecter.Read(buffer, offset, size);
            if (LogRaw != null)
            {
                if (cnt == size)
                {
                    LogRaw?.Invoke(DriverId, RW.W, buffer);
                }
                else
                {
                    LogRaw.Invoke(DriverId, RW.W, buffer.Slice(0, cnt));
                }
            }
            return cnt;
        }

        public void DiscardBuffer(int timeout = 100)
        {
            connecter.DiscardBuffer(timeout);
        }
    }
}
