using System.Reflection;
using Xunit.v3;

namespace Mjonir.Headless.XUnit;

internal sealed class MjonirTestFramework : XunitTestFramework
{
    protected override ITestFrameworkDiscoverer CreateDiscoverer(Assembly assembly)
        => new MjonirTestFrameworkDiscoverer(new XunitTestAssembly(assembly, null, assembly.GetName().Version));

    protected override ITestFrameworkExecutor CreateExecutor(Assembly assembly)
        => new MjonirTestFrameworkExecutor(new XunitTestAssembly(assembly, null, assembly.GetName().Version));
}
