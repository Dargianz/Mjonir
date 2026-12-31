using System;

namespace Mjonir.Metadata
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class TrimSurroundingWhitespaceAttribute : Attribute
    {

    }
}
