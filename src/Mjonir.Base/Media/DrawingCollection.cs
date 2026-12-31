using System.Collections.Generic;
using Mjonir.Collections;

namespace Mjonir.Media
{
    public sealed class DrawingCollection : MjonirList<Drawing>
    {
        public DrawingCollection()
        {
            ResetBehavior = ResetBehavior.Remove;
        }

        public DrawingCollection(IEnumerable<Drawing> items) : base(items)
        {
            ResetBehavior = ResetBehavior.Remove;
        }
    }
}
