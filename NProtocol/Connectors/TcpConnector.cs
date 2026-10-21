using NProtocol.Extensions;
using System;
using System.Net;
using System.Net.Sockets;

namespace NProtocol.Connectors
{
    public class TcpConnector : IConnector
    {
        private int readTimeout = 1000;
        private int writeTimeout = 1000;
        private Socket client = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        public EtherNetParameter Parameter { get; set; }
        public EndPoint? Local => client != null ? client.LocalEndPoint : default;
        public EndPoint? Remote => client != null ? client.RemoteEndPoint : default;
        private int sendBufferSize = 8192;
        public int SendBufferSize
        {
            get { return sendBufferSize; }
            set
            {
                sendBufferSize = value;
                if (client != null)
                {
                    client.SendBufferSize = value;
                }
            }
        }
        public TcpConnector(IParameter parameter)
        {
            if (parameter is EtherNetParameter para)
            {
                Parameter = para;
            }
            else
            {
                throw new ArgumentException("Type error. The parameter type is not the tcp network parameter type", nameof(parameter));
            }
        }
        public void Connect()
        {
            client.SendTimeout = WriteTimeout;
            client.ReceiveTimeout = ReadTimeout;
            client.Connect(Parameter.IP, Parameter.Port);
        }
        public void Close()
        {
            client.Close();
        }
        public void Dispose()
        {
            client.SafeClose();
        }
        public int Read(byte[] buffer, int offset, int size)
        {
            return client.Receive(buffer, offset, size, SocketFlags.None);
        }
        public int Write(byte[] buffer, int offset, int size)
        {
            return client.Send(buffer, offset, size, SocketFlags.None);
        }
        public bool Connected => client != null && client.Connected;
        public string DriverId => $"LocalEndPoint:{Local},RemoteEndPoint:{Remote}";
        public int ReadTimeout
        {
            get { return readTimeout; }
            set
            {
                readTimeout = value;
                if (client != null)
                {
                    client.ReceiveTimeout = value;
                }
            }
        }
        public int WriteTimeout
        {
            get { return writeTimeout; }
            set
            {
                writeTimeout = value;
                if (client != null)
                {
                    client.SendTimeout = value;
                }
            }
        }
        public void DiscardBuffer(int timeout = 100)
        {
            client.DiscardBuffer(timeout);
        }
    }
}
