using System.Linq;
using Mjonir.Controls.Presenters;
using Mjonir.Controls.Primitives;
using Mjonir.Controls.Templates;
using Mjonir.Styling;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests
{
    public class UserControlTests : ScopedTestBase
    {
        [Fact]
        public void Should_Be_Styled_As_UserControl()
        {
            var target = new UserControl();
            var root = new TestRoot
            {
                Styles =
                {
                    new Style(x => x.OfType<UserControl>())
                    {
                        Setters =
                        {
                            new Setter(TemplatedControl.TemplateProperty, GetTemplate())
                        }
                    }
                },
                Child = target,
            };

            Assert.NotNull(target.Template);
        }

        private static FuncControlTemplate GetTemplate()
        {
            return new FuncControlTemplate<UserControl>((parent, scope) =>
            {
                return new Border
                {
                    Background = new Media.SolidColorBrush(0xffffffff),
                    Child = new ContentPresenter
                    {
                        Name = "PART_ContentPresenter",
                        [~ContentPresenter.ContentProperty] = parent[~ContentControl.ContentProperty],
                    }.RegisterInNameScope(scope)
                };
            });
        }
    }
}
