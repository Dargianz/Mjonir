using System.Collections.Generic;
using Mjonir.Data;
using Mjonir.Metadata;

namespace Mjonir.Diagnostics;

[PrivateApi]
public record ValueEntryDiagnostic(MjonirProperty Property, object? Value);

[PrivateApi]
[NotClientImplementable]
public interface IValueFrameDiagnostic
{
    public enum FrameType
    {
        Unknown = 0,
        Local,
        Theme,
        Style,
        Template
    }

    object? Source { get; } 
    FrameType Type { get; }
    bool IsActive { get; }
    BindingPriority Priority { get; }
    IEnumerable<ValueEntryDiagnostic> Values { get; } 
}
