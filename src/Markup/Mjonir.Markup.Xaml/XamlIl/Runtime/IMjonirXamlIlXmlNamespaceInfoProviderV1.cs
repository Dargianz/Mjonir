using System.Collections.Generic;

namespace Mjonir.Markup.Xaml.XamlIl.Runtime
{
    public interface IMjonirXamlIlXmlNamespaceInfoProvider
    {
        IReadOnlyDictionary<string, IReadOnlyList<MjonirXamlIlXmlNamespaceInfo>> XmlNamespaces { get; }
    }

    public class MjonirXamlIlXmlNamespaceInfo
    {
        public string ClrNamespace { get; set; } = string.Empty;
        public string ClrAssemblyName { get; set; } = string.Empty;
    }
}
