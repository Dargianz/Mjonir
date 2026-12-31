using System;
using System.Runtime.CompilerServices;
using Xunit;
using Xunit.v3;

namespace Mjonir.Headless.XUnit;

/// <summary>
/// Identifies an xunit test that starts on Mjonir Dispatcher
/// such that awaited expressions resume on the test's "main thread".
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
[XunitTestCaseDiscoverer(typeof(MjonirFactDiscoverer))]
public sealed class MjonirFactAttribute(
    [CallerFilePath] string? sourceFilePath = null,
    [CallerLineNumber] int sourceLineNumber = -1)
    : FactAttribute(sourceFilePath, sourceLineNumber);
