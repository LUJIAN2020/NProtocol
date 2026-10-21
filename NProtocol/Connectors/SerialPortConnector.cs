using System;
using System.IO.Ports;

namespace NProtocol.Connectors
{
    public class SerialPortConnector : IConnector
    {
        private int writeTimeout = 1000;
        private int readTimeout = 1000;
        private readonly SerialPort serialPort = new();
        public SerialPortParameter Parameter { get; }
        public string DriverId => serialPort.PortName;
        public bool Connected => serialPort.IsOpen;
        public int ReadTimeout
        {
            get { return readTimeout; }
            set
            {
                readTimeout = value;
                if (serialPort != null)
                {
                    serialPort.ReadTimeout = value;
                }
            }
        }
        public int WriteTimeout
        {
            get { return writeTimeout; }
            set
            {
                writeTimeout = value;
                if (serialPort != null)
                {
                    serialPort.WriteTimeout = value;
                }
            }
        }
        public SerialPortConnector(IParameter parameter)
        {
            if (parameter is SerialPortParameter para)
            {
                Parameter = para;
                serialPort.PortName = para.PortName;
                serialPort.BaudRate = para.BaudRate;
                serialPort.Parity = para.Parity;
                serialPort.DataBits = para.DataBits;
                serialPort.StopBits = para.StopBits;
                serialPort.ReadTimeout = ReadTimeout;
                serialPort.WriteTimeout = WriteTimeout;
            }
            else
            {
                throw new ArgumentException("Type error. The parameter type is not the serial port parameter type.", nameof(parameter));
            }
        }
        public void Connect()
        {
            if (serialPort.IsOpen)
                return;
            serialPort.WriteTimeout = WriteTimeout;
            serialPort.ReadTimeout = ReadTimeout;
            serialPort.Open();
            serialPort.DiscardInBuffer();
            serialPort.DiscardOutBuffer();
        }
        public void Close()
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }
        public void Dispose()
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
            serialPort.Dispose();
        }
        public int Read(byte[] buffer, int offset, int size)
        {
            int len = serialPort.BytesToRead;
            if (len > 0)
            {
                return serialPort.Read(buffer, offset, len);
            }
            return len;
        }
        public int Write(byte[] buffer, int offset, int size)
        {
            serialPort.Write(buffer, offset, size);
            return size;
        }
        public void DiscardBuffer(int timeout = 100)
        {
            serialPort.DiscardInBuffer();
            serialPort.DiscardOutBuffer();
        }
    }
}
