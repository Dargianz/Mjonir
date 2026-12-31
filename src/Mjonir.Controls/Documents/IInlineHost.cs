using Mjonir.Collections;
using Mjonir.LogicalTree;

namespace Mjonir.Controls.Documents
{
    internal interface IInlineHost : ILogical
    {
        void Invalidate();

        IMjonirList<Visual> VisualChildren { get; }
    }
}
