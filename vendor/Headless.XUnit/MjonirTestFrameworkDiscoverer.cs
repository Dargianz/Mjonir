using Xunit;
using Xunit.v3;

namespace Mjonir.Headless.XUnit;

internal sealed class MjonirTestFrameworkDiscoverer : XunitTestFrameworkDiscoverer
{
    public MjonirTestFrameworkDiscoverer(
        IXunitTestAssembly testAssembly,
        IXunitTestCollectionFactory? collectionFactory = null)
        : base(testAssembly, collectionFactory)
    {
        DiscovererTypeCache[typeof(FactAttribute)] = typeof(MjonirFactDiscoverer);
        DiscovererTypeCache[typeof(TheoryAttribute)] = typeof(MjonirTheoryDiscoverer);
    }
}
