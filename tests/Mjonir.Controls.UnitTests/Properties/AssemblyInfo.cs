using System.Reflection;
using Mjonir.UnitTests;
using Xunit;

[assembly: AssemblyTitle("Mjonir.Controls.UnitTests")]

// Don't run tests in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
[assembly: VerifyEmptyDispatcherAfterTest]
