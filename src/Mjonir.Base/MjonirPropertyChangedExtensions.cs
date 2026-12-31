namespace Mjonir
{
    /// <summary>
    /// Provides extensions for <see cref="MjonirPropertyChangedEventArgs"/>.
    /// </summary>
    public static class MjonirPropertyChangedExtensions
    {
        /// <summary>
        /// Gets a typed value from <see cref="MjonirPropertyChangedEventArgs.OldValue"/>.
        /// </summary>
        /// <typeparam name="T">The value type.</typeparam>
        /// <param name="e">The event args.</param>
        /// <returns>The value.</returns>
        public static T GetOldValue<T>(this MjonirPropertyChangedEventArgs e)
        {
            return ((MjonirPropertyChangedEventArgs<T>)e).OldValue.GetValueOrDefault()!;
        }

        /// <summary>
        /// Gets a typed value from <see cref="MjonirPropertyChangedEventArgs.NewValue"/>.
        /// </summary>
        /// <typeparam name="T">The value type.</typeparam>
        /// <param name="e">The event args.</param>
        /// <returns>The value.</returns>
        public static T GetNewValue<T>(this MjonirPropertyChangedEventArgs e)
        {
            return ((MjonirPropertyChangedEventArgs<T>)e).NewValue.GetValueOrDefault()!;
        }

        /// <summary>
        /// Gets a typed value from <see cref="MjonirPropertyChangedEventArgs.OldValue"/> and
        /// <see cref="MjonirPropertyChangedEventArgs.NewValue"/>.
        /// </summary>
        /// <typeparam name="T">The value type.</typeparam>
        /// <param name="e">The event args.</param>
        /// <returns>The value.</returns>
        public static (T oldValue, T newValue) GetOldAndNewValue<T>(this MjonirPropertyChangedEventArgs e)
        {
            var ev = (MjonirPropertyChangedEventArgs<T>)e;
            return (ev.OldValue.GetValueOrDefault()!, ev.NewValue.GetValueOrDefault()!);
        }
    }
}
