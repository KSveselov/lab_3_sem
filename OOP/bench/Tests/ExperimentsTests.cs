using System.Linq;
using NUnit.Framework;

namespace StructBenchmarking;

[TestFixture]
public class ExperimentsTests
{
	[TestCase(false, "Create array", 14.0, 7.0)]
	[TestCase(true, "Call method with argument", 21.0, 28.0)]
	public void BuildChartData_UsesBenchmarkResultsForEachFieldCount(
		bool measureMethodCall, string title, double classTime, double structTime)
	{
		const int repetitionCount = 7;
		var benchmark = new ExperimentBenchmark();
		var chart = measureMethodCall
			? Experiments.BuildChartDataForMethodCall(benchmark, repetitionCount)
			: Experiments.BuildChartDataForArrayCreation(benchmark, repetitionCount);

		Assert.That(chart.Title, Is.EqualTo(title));
		Assert.That(chart.ClassPoints.Select(point => (point.FieldsCount, point.AverageTime)),
			Is.EqualTo(Constants.FieldCounts.Select(fieldCount => (fieldCount, classTime))));
		Assert.That(chart.StructPoints.Select(point => (point.FieldsCount, point.AverageTime)),
			Is.EqualTo(Constants.FieldCounts.Select(fieldCount => (fieldCount, structTime))));
	}

	private sealed class ExperimentBenchmark : IBenchmark
	{
		public double MeasureDurationInMs(ITask task, int repetitionCount)
		{
			return task switch
			{
				ClassArrayCreationTask => 2 * repetitionCount,
				StructArrayCreationTask => repetitionCount,
				MethodCallWithClassArgumentTask => 3 * repetitionCount,
				MethodCallWithStructArgumentTask => 4 * repetitionCount,
				_ => throw new AssertionException($"Unexpected task: {task.GetType().Name}")
			};
		}
	}
}
