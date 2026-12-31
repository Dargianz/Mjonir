namespace Mjonir.Controls.Primitives
{
    /// <summary>
    /// Specifies the type of Mjonir.Controls.Primitives.ScrollBar.Scroll event
    /// that occurred.
    /// </summary>
    public enum ScrollEventType
    {
        /// <summary>
        /// Specifies that the Mjonir.Controls.Primitives.Thumb moved a specified
        /// distance, as determined by the value of Mjonir.Controls.Primitives.RangeBase.SmallChange.
        /// The Mjonir.Controls.Primitives.Thumb moved to the left for a horizontal
        /// Mjonir.Controls.Primitives.ScrollBar or upward for a vertical Mjonir.Controls.Primitives.ScrollBar.
        /// </summary>
        SmallDecrement = 0,
        /// <summary>
        /// Specifies that the Mjonir.Controls.Primitives.Thumb moved a specified
        /// distance, as determined by the value of Mjonir.Controls.Primitives.RangeBase.SmallChange.
        /// The Mjonir.Controls.Primitives.Thumb moved to the right for a horizontal
        /// Mjonir.Controls.Primitives.ScrollBar or downward for a vertical Mjonir.Controls.Primitives.ScrollBar.
        /// </summary>
        SmallIncrement = 1,
        /// <summary>
        /// Specifies that the Mjonir.Controls.Primitives.Thumb moved a specified
        /// distance, as determined by the value of Mjonir.Controls.Primitives.RangeBase.LargeChange.
        /// The Mjonir.Controls.Primitives.Thumb moved to the left for a horizontal
        /// Mjonir.Controls.Primitives.ScrollBar or upward for a vertical Mjonir.Controls.Primitives.ScrollBar.
        /// </summary>
        LargeDecrement = 2,
        /// <summary>
        /// Specifies that the Mjonir.Controls.Primitives.Thumb moved a specified
        /// distance, as determined by the value of Mjonir.Controls.Primitives.RangeBase.LargeChange.
        /// The Mjonir.Controls.Primitives.Thumb moved to the right for a horizontal
        /// Mjonir.Controls.Primitives.ScrollBar or downward for a vertical Mjonir.Controls.Primitives.ScrollBar.
        /// </summary>
        LargeIncrement = 3,
        /// <summary>
        /// The Mjonir.Controls.Primitives.Thumb was dragged and caused a Mjonir.UIElement.MouseMove
        /// event. A Mjonir.Controls.Primitives.ScrollBar.Scroll event of this Mjonir.Controls.Primitives.ScrollEventType
        /// may occur more than one time when the Mjonir.Controls.Primitives.Thumb
        /// is dragged in the Mjonir.Controls.Primitives.ScrollBar.
        /// </summary>
        ThumbTrack = 4,
        /// <summary>
        /// Specifies that the Mjonir.Controls.Primitives.Thumb was dragged to a
        /// new position and is now no longer being dragged by the user.
        /// </summary>
        EndScroll = 5
    }
}
