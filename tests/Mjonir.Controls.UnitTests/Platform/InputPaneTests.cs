using System;
using Mjonir.Controls.Platform;
using Mjonir.Controls.Presenters;
using Mjonir.Controls.Templates;
using Mjonir.Platform;
using Mjonir.Threading;
using Mjonir.UnitTests;
using Moq;
using Xunit;

namespace Mjonir.Controls.UnitTests.Platform
{
    public class InputPaneTests : ScopedTestBase
    {
        [Fact]
        public void InputPaneAwareView_Resizes_Content_When_Behavior_Resize()
        {
            var clock = new MockGlobalClock();
            using (UnitTestApplication.Start(TestServices.RealFocus.
                With(globalClock: clock)))
            {
                var inputPane = new TestInputPane(new Rect(0, 200, 200, 200));

                var border = new Border();

                var paneView = new InputPaneAwareDecorator()
                {
                    Child = border,
                    Height = 500,
                    Width = 200,
                    Behavior = InputPaneAwareBehavior.Resize
                };

                var impl = CreateMockTopLevelImpl(inputPane);
                var topLevel = new TestTopLevel(impl.Object)
                {
                    Template = CreateTopLevelTemplate(),
                    Content = paneView
                };

                topLevel.LayoutManager.ExecuteInitialLayoutPass();

                Assert.Equal(500, border.Bounds.Height);

                inputPane.Open();

                clock.Pulse(TimeSpan.FromSeconds(5));

                topLevel.LayoutManager.ExecuteLayoutPass();

                Assert.Equal(300, border.Bounds.Height);
            }
        }

        [Fact]
        public void InputPaneAwareView_Resizes_Content_When_Behavior_Pan()
        {
            var clock = new MockGlobalClock();
            using (UnitTestApplication.Start(TestServices.RealFocus.
                With(globalClock: clock)))
            {
                var inputPane = new TestInputPane(new Rect(0, 200, 200, 200));

                var border = new Border();

                var paneView = new InputPaneAwareDecorator()
                {
                    Child = border,
                    Height = 500,
                    Width = 200,
                    Behavior = InputPaneAwareBehavior.Pan
                };

                var impl = CreateMockTopLevelImpl(inputPane);
                var topLevel = new TestTopLevel(impl.Object)
                {
                    Template = CreateTopLevelTemplate(),
                    Content = paneView
                };

                topLevel.LayoutManager.ExecuteInitialLayoutPass();

                Assert.Equal(0, border.Bounds.Top);

                inputPane.Open();

                clock.Pulse(TimeSpan.FromSeconds(5));

                topLevel.LayoutManager.ExecuteLayoutPass();

                Assert.Equal(-200, border.Bounds.Top);
            }
        }

        internal static Control CreateScrollViewerTemplate(ScrollViewer control, INameScope scope)
        {
            return new Grid
            {
                Children =
                {
                    new Decorator()
                    {
                        Name = "PART_KeyboardAwareDecorator",
                        Child  = new ScrollContentPresenter
                        {
                            Name = "PART_ContentPresenter",
                        }.RegisterInNameScope(scope)
                    }.RegisterInNameScope(scope),
                },
            };
        }

        static Mock<ITopLevelImpl> CreateMockTopLevelImpl(TestInputPane inputPane)
        {
            var topLevel = new Mock<ITopLevelImpl>();
            topLevel.Setup(x => x.RenderScaling).Returns(1);
            topLevel.Setup(x => x.Compositor).Returns(RendererMocks.CreateDummyCompositor());
            topLevel.Setup(x => x.TryGetFeature(typeof(IInputPane))).Returns(inputPane);
            return topLevel;
        }

        private static FuncControlTemplate<TestTopLevel> CreateTopLevelTemplate()
        {
            return new FuncControlTemplate<TestTopLevel>((x, scope) =>
                new ContentPresenter
                {
                    Name = "PART_ContentPresenter",
                    [!ContentPresenter.ContentProperty] = x[!ContentControl.ContentProperty],
                }.RegisterInNameScope(scope));
        }

        private class TestInputPane(Rect openRect) : IInputPane
        {
            public InputPaneState State { get; private set; }

            public Rect OccludedRect { get; private set; }

            public event EventHandler<InputPaneStateEventArgs>? StateChanged;

            public void Open()
            {
                var oldRect = OccludedRect;
                OccludedRect = openRect;

                State = InputPaneState.Open;

                StateChanged?.Invoke(this, new InputPaneStateEventArgs(State, oldRect, OccludedRect));
            }

            public void Close()
            {
                var oldRect = OccludedRect;
                OccludedRect = default;

                State = InputPaneState.Closed;

                StateChanged?.Invoke(this, new InputPaneStateEventArgs(State, oldRect, OccludedRect));
            }
        }

        private class TestTopLevel(ITopLevelImpl impl) : TopLevel(impl)
        {

        }
    }
}
