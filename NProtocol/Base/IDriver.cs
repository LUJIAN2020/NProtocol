using NProtocol.Enums;
using System;

namespace NProtocol.Base
{
    public delegate void LogRawHandler(string driverId, RW rw, byte[] data);
    public interface IDriver : IDisposable
    {
        LogRawHandler? LogRaw { get; set; }
        int ReadTimeout { get; set; }
        int WriteTimeout { get; set; }
        bool Connected { get; }
        string DriverId { get; }
        void Connect();
        void Close();
        int Write(byte[] writeData, int offset, int size);
        int Read(byte[] readData, int offset, int size);
        void DiscardBuffer(int timeout);
    }
}
