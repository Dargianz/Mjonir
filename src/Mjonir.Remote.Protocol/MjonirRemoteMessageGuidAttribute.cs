using System;

namespace Mjonir.Remote.Protocol
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class MjonirRemoteMessageGuidAttribute : Attribute
    {
        public Guid Guid { get; }

        public MjonirRemoteMessageGuidAttribute(string guid)
        {
            Guid = Guid.Parse(guid);
        }
    }
}
