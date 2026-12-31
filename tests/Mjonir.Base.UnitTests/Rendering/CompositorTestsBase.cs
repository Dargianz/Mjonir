using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Disposables;
using System.Threading;
using System.Threading.Tasks;
using Mjonir.Controls;
using Mjonir.Controls.Embedding;
using Mjonir.Controls.Presenters;
using Mjonir.Controls.Templates;
using Mjonir.Data;
using Mjonir.Input;
using Mjonir.Input.Raw;
using Mjonir.Platform;
using Mjonir.Rendering;
using Mjonir.Rendering.Composition;
using Mjonir.Threading;
using Mjonir.UnitTests;
using Mjonir.VisualTree;
using Xunit;

namespace Mjonir.Base.UnitTests.Rendering;

public class CompositorTestsBase : ScopedTestBase
{
    protected class CompositorCanvas : CompositorTestServices
    {
        public Canvas Canvas { get; } = new();

        public CompositorCanvas()
        {
            TopLevel.Content = Canvas;
            RunJobs();
            Events.Reset();
        }
    }
}
