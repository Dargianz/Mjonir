using System;
using System.Runtime.CompilerServices;
using Mjonir.Controls;
using Mjonir.Platform;
using Mjonir.Styling;
using Mjonir.Threading;
using Mjonir.UnitTests;
using BenchmarkDotNet.Attributes;
using Moq;

namespace Mjonir.Benchmarks.Themes
{
    [MemoryDiagnoser]
    public class FluentBenchmark
    {
        private readonly IDisposable _app;
        private readonly TestRoot _root;

        public FluentBenchmark()
        {
            _app = CreateApp();
            _root = new TestRoot(true, null)
            {
                Renderer = new NullRenderer()
            };

            _root.LayoutManager.ExecuteInitialLayoutPass();
        }

        public void Dispose()
        {
            _app.Dispose();
        }

        [Benchmark()]
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateButton()
        {
            var button = new Button();
            _root.Child = button;
            _root.LayoutManager.ExecuteLayoutPass();
            Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
        }

        private static IDisposable CreateApp()
        {
            var services = new TestServices(
                theme: () => LoadFluentTheme());

            return UnitTestApplication.Start(services);
        }

        private static Styles LoadFluentTheme()
        {
            AssetLoader.RegisterResUriParsers();
            return new Styles
            {
                new Mjonir.Themes.Fluent.FluentTheme()
                {

                }
            };
        }
    }
}
