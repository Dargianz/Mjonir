using System;

namespace Mjonir.PropertyStore
{
    /// <summary>
    /// Raises <see cref="MjonirProperty.Notifying"/> where necessary.
    /// </summary>
    /// <remarks>
    /// Uses the disposable pattern to ensure that the closing Notifying call is made even in the
    /// presence of exceptions. 
    /// </remarks>
    internal struct PropertyNotifying : IDisposable
    {
        private readonly MjonirObject? _owner;
        private Action<MjonirObject, bool>? _notifying;

        private PropertyNotifying(MjonirObject owner, Action<MjonirObject, bool>? notifying)
        {
            _owner = owner;
            _notifying = notifying;
            notifying?.Invoke(owner, true);
        }

        public void Dispose()
        {
            if (_notifying is null)
                return;

            _notifying(_owner!, false);
            _notifying = null;
        }

        public static PropertyNotifying Start(MjonirObject owner, MjonirProperty property)
            => new(owner, property.Notifying);
    }
}
