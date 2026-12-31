using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mjonir.Threading;
using Xunit.Sdk;
using Xunit.v3;

namespace Mjonir.Headless.XUnit;

internal sealed class MjonirTestRunner : XunitTestRunnerBase<MjonirTestRunnerContext, IXunitTest>
{
    public static MjonirTestRunner Instance { get; } = new();

    private MjonirTestRunner()
    {
    }

    public async ValueTask<RunSummary> Run(
        IXunitTest test,
        IMessageBus messageBus,
        object?[] constructorArguments,
        ExplicitOption explicitOption,
        ExceptionAggregator aggregator,
        CancellationTokenSource cancellationTokenSource,
        IReadOnlyCollection<IBeforeAfterTestAttribute> beforeAfterAttributes,
        HeadlessUnitTestSession session)
    {
        await using var ctxt = new MjonirTestRunnerContext(
            test,
            messageBus,
            explicitOption,
            aggregator,
            cancellationTokenSource,
            beforeAfterAttributes,
            constructorArguments,
            session
        );
        await ctxt.InitializeAsync();

        return await session.Dispatch(
            async () =>
            {
                var dispatcher = Dispatcher.UIThread;
                var summary = await Run(ctxt);
                dispatcher.RunJobs();
                return summary;
            },
            ctxt.CancellationTokenSource.Token);
    }
}
