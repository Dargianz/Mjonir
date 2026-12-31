using System;
using Mjonir.Metadata;

namespace Mjonir.Controls.Templates;

public interface ITypedDataTemplate : IDataTemplate
{
    [DataType]
    Type? DataType { get; }
}
