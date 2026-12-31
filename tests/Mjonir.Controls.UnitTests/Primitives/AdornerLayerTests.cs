using Mjonir.Controls.Primitives;
using Mjonir.Diagnostics;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests.Primitives
{
    public class AdornerLayerTests : ScopedTestBase
    {
        [Fact]
        public void Reattaching_Adorned_Visual_Does_Not_Leak_Ancestor_PropertyChanged_Subscriptions()
        {
            var adorned = new Border();
            AdornerLayer.SetAdorner(adorned, new Border());
            var host = new Decorator();
            var root = new TestRoot { Child = new VisualLayerManager { Child = host } };

            host.Child = adorned;
            var expected = GetPropertyChangedSubscriberCount(root);

            for (var i = 0; i < 3; ++i)
            {
                host.Child = null;
                host.Child = adorned;
            }

            Assert.Equal(expected, GetPropertyChangedSubscriberCount(root));
        }

        private static int GetPropertyChangedSubscriberCount(MjonirObject o)
        {
            return ((IMjonirObjectDebug)o).GetPropertyChangedSubscribers()?.Length ?? 0;
        }
    }
}
