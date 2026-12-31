using Mjonir.Controls;
using Mjonir.Metadata;
using Mjonir.Styling;

namespace Mjonir.Markup.Xaml.Templates
{
    public class Template : ITemplate<Control?>
    {
        [Content]
        [TemplateContent]
        public object? Content { get; set; }

        public Control? Build() => TemplateContent.Load(Content)?.Result;

        object? ITemplate.Build() => Build();
    }
}
