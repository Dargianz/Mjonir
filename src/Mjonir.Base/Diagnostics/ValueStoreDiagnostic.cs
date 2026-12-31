using System.Collections.Generic;
using Mjonir.Metadata;
using Mjonir.Styling;

namespace Mjonir.Diagnostics;

[PrivateApi]
public class ValueStoreDiagnostic
{
    /// <summary>
    /// Currently applied frames.
    /// </summary>
    public IReadOnlyList<IValueFrameDiagnostic> AppliedFrames { get; }

    internal ValueStoreDiagnostic(IReadOnlyList<IValueFrameDiagnostic> appliedFrames)
    {
        AppliedFrames = appliedFrames;
    }
}
