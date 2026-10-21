using System;

namespace NProtocol.Connectors
{
    public interface IConnector : IDisposable
    {
        bool Connected { get; }
        int ReadTimeout { get; set; }
        int WriteTimeout { get; set; }
        string DriverId { get; }
        void Connect();
        void Close();
        int Read(byte[] buffer, int offset, int size);
        int Write(byte[] buffer, int offset, int size);
        void DiscardBuffer(int timeout);
    }
}
