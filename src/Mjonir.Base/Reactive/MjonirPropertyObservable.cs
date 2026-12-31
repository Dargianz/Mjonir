using System;
using System.Collections.Generic;
using Mjonir.Data;

namespace Mjonir.Reactive
{
    internal class MjonirPropertyObservable<TSource,TResult> : LightweightObservableBase<TResult>, IDescription
    {
        private readonly WeakReference<MjonirObject> _target;
        private readonly MjonirProperty _property;
        private readonly Func<TSource, TResult>? _converter;
        private Optional<TResult> _value;

        public MjonirPropertyObservable(
            MjonirObject target,
            MjonirProperty property,
            Func<TSource,TResult>? converter = null)
        {
            _target = new WeakReference<MjonirObject>(target);
            _property = property;
            _converter = converter;
        }

        public string Description => $"{_target.GetType().Name}.{_property.Name}";

        protected override void Initialize()
        {
            if (_target.TryGetTarget(out var target))
            {
                if (_converter is { } converter)
                {
                    var unconvertedValue = (TSource)target.GetValue(_property)!;
                    _value = converter(unconvertedValue);
                    target.PropertyChanged += PropertyChanged_WithConversion;
                }
                else
                {
                    _value = (TResult)target.GetValue(_property)!;
                    target.PropertyChanged += PropertyChanged;
                }
            }
        }

        protected override void Deinitialize()
        {
            if (_target.TryGetTarget(out var target))
            {
                if (_converter is not null)
                {
                    target.PropertyChanged -= PropertyChanged_WithConversion;
                }
                else
                {
                    target.PropertyChanged -= PropertyChanged;
                }
            }

            _value = default;
        }

        protected override void Subscribed(IObserver<TResult> observer, bool first)
        {
            if (_value.HasValue)
                observer.OnNext(_value.Value);
        }

        private void PropertyChanged(object? sender, MjonirPropertyChangedEventArgs e)
        {
            if (e.Property == _property)
            {
                TResult newValue;

                if (e is MjonirPropertyChangedEventArgs<TResult> typed)
                {
                    newValue = MjonirObjectExtensions.GetValue(e.Sender, typed.Property);
                }
                else
                {
                    newValue = (TResult)e.Sender.GetValue(e.Property)!;
                }

                PublishNewValue(newValue);
            }
        }

        private void PropertyChanged_WithConversion(object? sender, MjonirPropertyChangedEventArgs e)
        {
            if (e.Property == _property)
            {
                TSource newValueRaw;

                if (e is MjonirPropertyChangedEventArgs<TSource> typed)
                {
                    newValueRaw = MjonirObjectExtensions.GetValue(e.Sender, typed.Property);
                }
                else
                {
                    newValueRaw = (TSource)e.Sender.GetValue(e.Property)!;
                }

                var newValue = _converter!(newValueRaw);

                PublishNewValue(newValue);
            }
        }

        private void PublishNewValue(TResult newValue)
        {
            if (!_value.HasValue ||
                !EqualityComparer<TResult>.Default.Equals(newValue, _value.Value))
            {
                _value = newValue;
                PublishNext(_value.Value!);
            }
        }
    }
}
