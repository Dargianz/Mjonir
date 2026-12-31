using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Mjonir.Data;
using Mjonir.Data.Converters;
using Mjonir.Data.Core;
using Mjonir.Data.Core.ExpressionNodes;
using Mjonir.Data.Core.Parsers;

namespace Mjonir.Markup.Xaml.MarkupExtensions
{
    public sealed class CompiledBindingExtension : CompiledBinding
    {
        public CompiledBindingExtension()
        {
        }

        public CompiledBindingExtension(CompiledBindingPath path)
        {
            Path = path;
        }

        public CompiledBinding ProvideValue(IServiceProvider? provider)
        {
            return new CompiledBinding
            {
                Path = Path,
                Delay = Delay,
                Converter = Converter,
                ConverterCulture = ConverterCulture,
                ConverterParameter = ConverterParameter,
                TargetNullValue = TargetNullValue,
                FallbackValue = FallbackValue,
                Mode = Mode,
                Priority = Priority,
                StringFormat = StringFormat,
                Source = Source,
                DefaultAnchor = new WeakReference(provider?.GetDefaultAnchor()),
                UpdateSourceTrigger = UpdateSourceTrigger,
            };
        }

        public Type? DataType { get; set; }
    }
}
