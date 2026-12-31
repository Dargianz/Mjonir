using System;
using Mjonir.Data.Core;
using Mjonir.Diagnostics;

namespace Mjonir.Data
{
    internal class IndexerBinding : BindingBase
    {
        public IndexerBinding(
            MjonirObject source,
            MjonirProperty property,
            BindingMode mode)
        {
            Source = source;
            Property = property;
            Mode = mode;
        }

        public MjonirProperty Property { get; }

        private MjonirObject Source { get; }
        private BindingMode Mode { get; }

        internal override BindingExpressionBase CreateInstance(
            MjonirObject target,
            MjonirProperty? targetProperty,
            object? anchor)
        {
            return new IndexerBindingExpression(Source, Property, target, targetProperty, Mode);
        }
    }
}
