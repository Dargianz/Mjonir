using Mjonir.Controls;
using Mjonir.Metadata;
using Mjonir.Styling;

namespace Mjonir.Markup.Xaml.Templates
{
    [ControlTemplateScope]
    public class ItemsPanelTemplate : ITemplate<Panel?>
    {
        [Content]
        [TemplateContent]
        public object? Content { get; set; }

        public Panel? Build() => (Panel?)TemplateContent.Load(Content)?.Result;

        object? ITemplate.Build() => Build();
    }
}
