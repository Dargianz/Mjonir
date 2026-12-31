using System;
using Xunit;
using Xunit.v3;

namespace Mjonir.Headless.XUnit;

/// <summary>
/// Identifies an xunit theory that starts on Mjonir Dispatcher
/// such that awaited expressions resume on the test's "main thread".
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
[XunitTestCaseDiscoverer(typeof(MjonirTheoryDiscoverer))]
public sealed class MjonirTheoryAttribute : TheoryAttribute;
