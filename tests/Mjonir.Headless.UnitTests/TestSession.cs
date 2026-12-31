#nullable enable

using System;
using System.Threading.Tasks;

namespace Mjonir.Headless.UnitTests;

internal static class TestSession
{
    public static HeadlessUnitTestSession Start(
        MjonirTestIsolationLevel isolationLevel = MjonirTestIsolationLevel.PerTest,
        MjonirHeadlessPlatformOptions? options = null)
    {
        options ??= TestApplication.DefaultOptions();
        return HeadlessUnitTestSession.StartNew(() => TestApplication.BuildMjonirApp(options), isolationLevel);
    }

    /// <summary>
    /// A shared (PerAssembly) application is set up in the current locator scope and is never torn down.
    /// </summary>
    public static IDisposable? ScopeSharedApplication(MjonirTestIsolationLevel isolationLevel) =>
        isolationLevel == MjonirTestIsolationLevel.PerAssembly ? MjonirLocator.EnterScope() : null;

    /// <summary>
    /// Runs <paramref name="body"/> in a single dispatch of a new session, then disposes the session.
    /// </summary>
    public static async Task Run(Action body, MjonirHeadlessPlatformOptions? options = null)
    {
        await using var session = Start(options: options);
        await session.Dispatch(body, TestContext.Current.CancellationToken);
    }

    /// <inheritdoc cref="Run(Action, MjonirHeadlessPlatformOptions?)"/>
    public static async Task Run(Func<Task> body, MjonirHeadlessPlatformOptions? options = null)
    {
        await using var session = Start(options: options);
        await session.Dispatch(async () =>
        {
            await body();
            return 0;
        }, TestContext.Current.CancellationToken);
    }
}
