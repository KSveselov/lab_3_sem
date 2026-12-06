using System;
using System.Collections.Generic;

namespace StructBenchmarking;

public class Experiments
{
	public static ChartData BuildChartDataForArrayCreation(
		IBenchmark benchmark, int repetitionsCount)
	{
		var (classPoints, structPoints) = MeasureTasks(benchmark, repetitionsCount,
			fieldCount => (new ClassArrayCreationTask(fieldCount), new StructArrayCreationTask(fieldCount)));

		return new ChartData
		{
			Title = "Create array",
			ClassPoints = classPoints,
			StructPoints = structPoints,
		};
	}

	public static ChartData BuildChartDataForMethodCall(
		IBenchmark benchmark, int repetitionsCount)
	{
		var (classPoints, structPoints) = MeasureTasks(benchmark, repetitionsCount,
			fieldCount => (new MethodCallWithClassArgumentTask(fieldCount),
				new MethodCallWithStructArgumentTask(fieldCount)));

		return new ChartData
		{
			Title = "Call method with argument",
			ClassPoints = classPoints,
			StructPoints = structPoints,
		};
	}

	private static (List<ExperimentResult> ClassPoints, List<ExperimentResult> StructPoints) MeasureTasks(
		IBenchmark benchmark, int repetitionsCount, Func<int, (ITask ClassTask, ITask StructTask)> createTasks)
	{
		var classPoints = new List<ExperimentResult>();
		var structPoints = new List<ExperimentResult>();

		foreach (var fieldCount in Constants.FieldCounts)
		{
			var (classTask, structTask) = createTasks(fieldCount);
			var classTime = benchmark.MeasureDurationInMs(classTask, repetitionsCount);
			var structTime = benchmark.MeasureDurationInMs(structTask, repetitionsCount);

			classPoints.Add(new ExperimentResult(fieldCount, classTime));
			structPoints.Add(new ExperimentResult(fieldCount, structTime));
		}

		return (classPoints, structPoints);
	}
}
