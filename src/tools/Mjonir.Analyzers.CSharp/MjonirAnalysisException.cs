using System;
using System.Runtime.Serialization;

namespace Mjonir.Analyzers;

[Serializable]
public class MjonirAnalysisException : Exception
{
    public MjonirAnalysisException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }

    protected MjonirAnalysisException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }
}
