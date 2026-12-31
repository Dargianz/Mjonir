using System;

namespace Mjonir.Controls
{
    public class NativeMenuItemBase : MjonirObject
    {
        private NativeMenu? _parent;

        internal NativeMenuItemBase()
        {

        }

        public static readonly DirectProperty<NativeMenuItemBase, NativeMenu?> ParentProperty =
            MjonirProperty.RegisterDirect<NativeMenuItemBase, NativeMenu?>(nameof(Parent), o => o.Parent);

        public NativeMenu? Parent
        {
            get => _parent;
            internal set => SetAndRaise(ParentProperty, ref _parent, value);
        }
    }
}
