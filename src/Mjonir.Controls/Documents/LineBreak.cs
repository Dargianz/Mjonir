using System;
using System.Collections.Generic;
using System.Text;
using Mjonir.Media.TextFormatting;
using Mjonir.Metadata;

namespace Mjonir.Controls.Documents
{
    /// <summary>
    /// LineBreak element that forces a line breaking. 
    /// </summary>
    [TrimSurroundingWhitespace]
    public class LineBreak : Inline
    {
        /// <summary>
        /// Creates a new LineBreak instance.
        /// </summary>
        public LineBreak()
        {
        }

        internal override void BuildTextRun(IList<TextRun> textRuns)
        {
            var text = Environment.NewLine;

            var textRunProperties = CreateTextRunProperties();

            var textCharacters = new TextCharacters(text, textRunProperties);

            textRuns.Add(textCharacters);
        }

        internal override void AppendText(StringBuilder stringBuilder)
        {
            stringBuilder.Append(Environment.NewLine);
        }
    }
}

