using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Mjonir.Markup.Xaml.PortableXaml
{
    [DataContract]
    class MjonirResourceXamlInfo
    {
        [DataMember]
        public Dictionary<string, string> ClassToResourcePathIndex { get; set; } = new Dictionary<string, string>();
    }
}
