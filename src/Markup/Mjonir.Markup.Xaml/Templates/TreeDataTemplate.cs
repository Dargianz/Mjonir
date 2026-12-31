using System;
using Mjonir.Controls;
using Mjonir.Controls.Templates;
using Mjonir.Data;
using Mjonir.Metadata;
using Mjonir.Reactive;

namespace Mjonir.Markup.Xaml.Templates
{
    public class TreeDataTemplate : ITreeDataTemplate, ITypedDataTemplate
    {
        [DataType]
        public Type? DataType { get; set; }

        [Content]
        [TemplateContent]
        public object? Content { get; set; }

        [AssignBinding]
        public BindingBase? ItemsSource { get; set; }

        public bool Match(object? data)
        {
            if (DataType == null)
            {
                return true;
            }
            else
            {
                return DataType.IsInstanceOfType(data);
            }
        }

        public IDisposable BindChildren(MjonirObject target, MjonirProperty targetProperty, object item)
        {
            return ItemsSource is not null ?
                target.Bind(targetProperty, ItemsSource) :
                Disposable.Empty;
        }

        public Control? Build(object? data)
        {
            var visualTreeForItem = TemplateContent.Load(Content)?.Result;
            if (visualTreeForItem != null)
            {
                visualTreeForItem.DataContext = data;
            }

            return visualTreeForItem;
        }
    }
}
