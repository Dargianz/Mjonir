using Mjonir.Collections;

namespace Mjonir.Controls.Primitives
{
    /// <summary>
    /// Provides calculated values for use with the <see cref="PipsPager"/>'s control theme or template.
    /// </summary>
    public class PipsPagerTemplateSettings : MjonirObject
    {
        private MjonirList<int> _pips;

        internal PipsPagerTemplateSettings()
        {
            _pips = new MjonirList<int>();
        }

        public static readonly DirectProperty<PipsPagerTemplateSettings, MjonirList<int>> PipsProperty =
            MjonirProperty.RegisterDirect<PipsPagerTemplateSettings, MjonirList<int>>(
                nameof(Pips),
                o => o.Pips);

        /// <summary>
        /// Gets the collection of pips indices.
        /// </summary>
        public MjonirList<int> Pips
        {
            get => _pips;
        }
    }
}
