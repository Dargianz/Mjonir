using System;
using Mjonir.Media.TextFormatting;

namespace Mjonir.Media
{
    internal sealed class TextNoneTrimming : TextTrimming
    {
        public override TextCollapsingProperties CreateCollapsingProperties(TextCollapsingCreateInfo createInfo)
        {
            throw new NotSupportedException();
        }

        public override string ToString()
        {
            return nameof(None);
        }
    }
}
