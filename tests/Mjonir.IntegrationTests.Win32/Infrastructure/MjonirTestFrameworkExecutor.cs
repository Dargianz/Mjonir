using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit.Internal;
using Xunit.Sdk;
using Xunit.v3;

namespace Mjonir.IntegrationTests.Win32.Infrastructure;

internal sealed class MjonirTestFrameworkExecutor(IXunitTestAssembly testAssembly)
    : ITestFrameworkExecutor
{
    public async ValueTask RunTestCases(
        IReadOnlyCollection<ITestCase> testCases,
        IMessageSink executionMessageSink,
        ITestFrameworkExecutionOptions executionOptions,
        CancellationToken? cancellationToken = null)
    {
        var seed = executionOptions.Seed() ?? testAssembly.ModuleVersionID.GetHashCode();
        Randomizer.Seed = seed == int.MinValue ? int.MaxValue : Math.Abs(seed);
        var executor = new XunitTestFrameworkExecutor(testAssembly);

        var dispatcher = await AppManager.EnsureAppInitializedAsync().ConfigureAwait(false);

        try
        {
            await dispatcher
                .InvokeAsync(async () =>
                {
                    using (new PreserveWorkingFolder(testAssembly))
                    using (new InvariantCultureScope())
                    {
                        await executor
                            .RunTestCases(
                                testCases.Cast<IXunitTestCase>().ToArray(),
                                executionMessageSink,
                                executionOptions,
                                cancellationToken.GetValueOrDefault())
                            .ConfigureAwait(false);
                    }
                })
                .ConfigureAwait(false);
        }
        finally
        {
            AppManager.Stop();
        }
    }
}
