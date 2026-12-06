using System;
using System.Diagnostics;
using System.Text;
using NUnit.Framework;
using Assert = NUnit.Framework.Legacy.ClassicAssert;

namespace StructBenchmarking;
public class Benchmark : IBenchmark
{
    public double MeasureDurationInMs(ITask task, int repetitionCount)
    {
        task.Run();

        GC.Collect();
        GC.WaitForPendingFinalizers();

        var stopwatch = Stopwatch.StartNew();
        for (var i = 0; i < repetitionCount; i++)
            task.Run();
        stopwatch.Stop();

        return stopwatch.Elapsed.TotalMilliseconds / repetitionCount;
    }
}

[TestFixture]
public class RealBenchmarkUsageSample
{
    private const int StringLength = 10000;

    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {
        const int repetitionCount = 30000;
        var benchmark = new Benchmark();

        var constructorTime = benchmark.MeasureDurationInMs(new StringConstructorTask(), repetitionCount);
        var builderTime = benchmark.MeasureDurationInMs(new StringBuilderTask(), repetitionCount);

        Assert.Less(constructorTime, builderTime);
    }

    private sealed class StringBuilderTask : ITask
    {
        public void Run()
        {
            var builder = new StringBuilder();
            for (var i = 0; i < StringLength; i++)
                builder.Append('a');

            GC.KeepAlive(builder.ToString());
        }
    }

    private sealed class StringConstructorTask : ITask
    {
        public void Run()
        {
            GC.KeepAlive(new string('a', StringLength));
        }
    }
}
