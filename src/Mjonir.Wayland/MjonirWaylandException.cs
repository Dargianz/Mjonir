using System;
using Mjonir.Wayland.Server.Interop;

namespace Mjonir.Wayland;

public class MjonirWaylandException : Exception
{
    public MjonirWaylandException()
    {
    }

    public MjonirWaylandException(string? message) : base(message)
    {
    }

    public MjonirWaylandException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}

public class MjonirWaylandPollException : MjonirWaylandException
{
    public MjonirWaylandPollException() : base("poll failed")
    {
    }

    public MjonirWaylandPollException(string? message) : base(message)
    {
    }

    public MjonirWaylandPollException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}

public class MjonirWaylandNetworkException : MjonirWaylandException
{
    public MjonirWaylandNetworkException()
    {
    }

    public MjonirWaylandNetworkException(string? message) : base(message)
    {
    }

    public MjonirWaylandNetworkException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}

public class MjonirWaylandFlushException : MjonirWaylandNetworkException
{
    public MjonirWaylandFlushException()
    {
    }

    public MjonirWaylandFlushException(string? message) : base(message)
    {
    }

    public MjonirWaylandFlushException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    internal MjonirWaylandFlushException(UnsafeNativeMethods.Errno errno) : base("wl_display_flush failed, errno: " + errno)
    {
    }
}

public class MjonirWaylandReadException : MjonirWaylandNetworkException
{
    public MjonirWaylandReadException()
    {
    }

    public MjonirWaylandReadException(string? message) : base(message)
    {
    }

    public MjonirWaylandReadException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    internal MjonirWaylandReadException(UnsafeNativeMethods.Errno errno) : base("wl_display_read_events failed, errno: " + errno)
    {
    }
}

public class MjonirWaylandProtocolErrorException : MjonirWaylandException
{
    public MjonirWaylandProtocolErrorException() : base("protocol error")
    {
    }

    public MjonirWaylandProtocolErrorException(string? message) : base(message)
    {
    }

    public MjonirWaylandProtocolErrorException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    internal MjonirWaylandProtocolErrorException(uint errorCode, string errorMessage) : base($"protocol error: {errorCode} {errorMessage}")
    {
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public uint ErrorCode { get; }
    public string? ErrorMessage { get; }
}
