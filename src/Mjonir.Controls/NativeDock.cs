namespace Mjonir.Controls
{
    /// <summary>
    /// Allows native menu support on platforms where a <see cref="NativeMenu"/> can be attached to the dock.
    /// </summary>
    public static class NativeDock
    {
        /// <summary>
        /// Defines the Menu attached property.
        /// </summary>
        public static readonly AttachedProperty<NativeMenu?> MenuProperty =
            MjonirProperty.RegisterAttached<MjonirObject, NativeMenu?>("Menu", typeof(NativeDock));

        /// <summary>
        /// Sets the value of the attached <see cref="MenuProperty"/>.
        /// </summary>
        /// <param name="o">The control to set the menu for.</param>
        /// <param name="menu">The menu to set.</param>
        public static void SetMenu(MjonirObject o, NativeMenu? menu) => o.SetValue(MenuProperty, menu);

        /// <summary>
        /// Gets the value of the attached <see cref="MenuProperty"/>.
        /// </summary>
        /// <param name="o">The control to get the menu for.</param>
        /// <returns>The menu of the control.</returns>
        public static NativeMenu? GetMenu(MjonirObject o) => o.GetValue(MenuProperty);
    }
}
