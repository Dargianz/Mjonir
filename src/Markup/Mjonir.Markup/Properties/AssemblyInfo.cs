using System.Runtime.CompilerServices;
using Mjonir.Data;
using Mjonir.Metadata;

[assembly: XmlnsDefinition("https://github.com/Dargianz/Mjonir", "Mjonir.Data")]
[assembly: XmlnsDefinition("https://github.com/Dargianz/Mjonir", "Mjonir.Markup.Data")]

[assembly: TypeForwardedTo(typeof(CultureInfoIetfLanguageTagConverter))]
[assembly: TypeForwardedTo(typeof(MultiBinding))]
[assembly: TypeForwardedTo(typeof(RelativeSource))]
