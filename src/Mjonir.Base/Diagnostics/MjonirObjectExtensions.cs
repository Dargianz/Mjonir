namespace Mjonir.Diagnostics
{
    /// <summary>
    /// Defines diagnostic extensions on <see cref="MjonirObject"/>s.
    /// </summary>
    public static class MjonirObjectExtensions
    {
        /// <summary>
        /// Gets a diagnostic for a <see cref="MjonirProperty"/> on a <see cref="MjonirObject"/>.
        /// </summary>
        /// <param name="o">The object.</param>
        /// <param name="property">The property.</param>
        /// <returns>
        /// A <see cref="MjonirPropertyValue"/> that can be used to diagnose the state of the
        /// property on the object.
        /// </returns>
        public static MjonirPropertyValue GetDiagnostic(this MjonirObject o, MjonirProperty property)
        {
            return o.GetDiagnosticInternal(property);
        }

        /// <summary>
        /// Gets a value store diagnostics for a <see cref="MjonirObject"/>.
        /// </summary>
        /// <param name="avaloniaObject">The avalonia object.</param>
        public static ValueStoreDiagnostic GetValueStoreDiagnostic(this MjonirObject avaloniaObject)
        {
            return avaloniaObject.GetValueStore().GetStoreDiagnostic();
        }
    }
}
