using Mjonir.IntegrationTests.Win32.Infrastructure;
using Xunit;

[assembly: TestFramework(typeof(MjonirTestFramework))]
[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly, DisableTestParallelization = true)]
