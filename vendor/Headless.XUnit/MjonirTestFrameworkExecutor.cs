using System.Threading.Tasks;
using Xunit.v3;

namespace Mjonir.Headless.XUnit;

internal sealed class MjonirTestFrameworkExecutor(IXunitTestAssembly testAssembly)
    : XunitTestFrameworkExecutor(testAssembly)
{
    private readonly HeadlessUnitTestSession _session = HeadlessUnitTestSession.GetOrStartForAssembly(testAssembly.Assembly);

    protected override ITestFrameworkDiscoverer CreateDiscoverer()
        => new MjonirTestFrameworkDiscoverer(TestAssembly);

    public override async ValueTask DisposeAsync()
    {
        await _session.DisposeAsync();
        await base.DisposeAsync();
    }
}
