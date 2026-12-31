using System.Reflection;
using Xunit.v3;

namespace Mjonir.IntegrationTests.Win32.Infrastructure;

internal sealed class MjonirTestFramework : XunitTestFramework
{
    protected override ITestFrameworkExecutor CreateExecutor(Assembly assembly)
        => new MjonirTestFrameworkExecutor(new XunitTestAssembly(assembly, null, assembly.GetName().Version));
}
