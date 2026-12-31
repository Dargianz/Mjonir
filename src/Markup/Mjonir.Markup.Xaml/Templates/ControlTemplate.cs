using System;
using Mjonir.Controls;
using Mjonir.Controls.Primitives;
using Mjonir.Controls.Templates;
using Mjonir.Metadata;

namespace Mjonir.Markup.Xaml.Templates
{
    public class ControlTemplate : IControlTemplate
    {
        [Content]
        [TemplateContent]
        public object? Content { get; set; }

        public Type? TargetType { get; set; }

        public TemplateResult<Control>? Build(TemplatedControl control) => TemplateContent.Load(Content);
    }
}
