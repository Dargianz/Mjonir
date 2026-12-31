using System;
using Mjonir.Controls;
using Mjonir.Controls.Templates;

namespace Mjonir.Markup.Xaml.Templates
{
    public static class TemplateContent
    {
        public static TemplateResult<Control>? Load(object? templateContent)
            => Load<Control>(templateContent);

        public static TemplateResult<T>? Load<T>(object? templateContent)
            => templateContent switch
            {
                IDeferredContent deferred => (TemplateResult<T>?)deferred.Build(null),
                Func<IServiceProvider?, object?> deferred => (TemplateResult<T>?)deferred(null),
                null => null,
                _ => throw new ArgumentException($"Unexpected content {templateContent.GetType()}", nameof(templateContent))
            };
    }
}
