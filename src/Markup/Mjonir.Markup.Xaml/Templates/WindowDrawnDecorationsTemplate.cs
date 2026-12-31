using System;
using Mjonir.Controls.Chrome;
using Mjonir.Controls.Templates;
using Mjonir.Metadata;
using Mjonir.Styling;

namespace Mjonir.Markup.Xaml.Templates;

[ControlTemplateScope]
public class WindowDrawnDecorationsTemplate : IWindowDrawnDecorationsTemplate, ITemplate
{
    [Content]
    [TemplateContent(TemplateResultType = typeof(WindowDrawnDecorationsContent))]
    public object? Content { get; set; }

    public TemplateResult<WindowDrawnDecorationsContent> Build() =>
        TemplateContent.Load<WindowDrawnDecorationsContent>(Content)
        ?? throw new InvalidOperationException();

    object? ITemplate.Build() => Build().Result;
}
