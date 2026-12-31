using System;

namespace Mjonir.Reactive
{
    internal class MjonirPropertyChangedObservable :
        LightweightObservableBase<MjonirPropertyChangedEventArgs>,
        IDescription
    {
        private readonly WeakReference<MjonirObject> _target;
        private readonly MjonirProperty _property;

        public MjonirPropertyChangedObservable(
            MjonirObject target,
            MjonirProperty property)
        {
            _target = new WeakReference<MjonirObject>(target);
            _property = property;
        }

        public string Description => $"{_target.GetType().Name}.{_property.Name}";

        protected override void Initialize()
        {
            if (_target.TryGetTarget(out var target))
            {
                target.PropertyChanged += PropertyChanged;
            }
        }

        protected override void Deinitialize()
        {
            if (_target.TryGetTarget(out var target))
            {
                target.PropertyChanged -= PropertyChanged;
            }
        }

        private void PropertyChanged(object? sender, MjonirPropertyChangedEventArgs e)
        {
            if (e.Property == _property)
            {
                PublishNext(e);
            }
        }
    }
}
