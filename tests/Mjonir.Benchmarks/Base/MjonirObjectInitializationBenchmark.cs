using Mjonir.Controls;
using BenchmarkDotNet.Attributes;

namespace Mjonir.Benchmarks.Base
{
    [MemoryDiagnoser]
    public class MjonirObjectInitializationBenchmark
    {
        [Benchmark]
        public Button InitializeButton()
        {
            return new Button();
        }
    }
}
