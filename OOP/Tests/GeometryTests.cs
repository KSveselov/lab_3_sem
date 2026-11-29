using NUnit.Framework;

namespace Geometry.Tests;

[TestFixture]
public class GeometryTests
{
    [TestCase(1, 2, 5)]
    [TestCase(4, 6, 0)]
    public void GetLength_WhenGivenSegment_ReturnsDistanceBetweenEndpoints(
        double endX, double endY, double expected)
    {
        var segment = new Segment
        {
            begin = new Vector { X = 4, Y = 6 },
            end = new Vector { X = endX, Y = endY }
        };

        Assert.That(Geometry.GetLength(segment), Is.EqualTo(expected));
    }

    [TestCase(0.1, 0.2, true)]
    [TestCase(0.2, 0.4, true)]
    [TestCase(0.3, 0.6, true)]
    [TestCase(0.2, 0.3, false)]
    [TestCase(0.2, 0.40000000000001, false)]
    [TestCase(0.4, 0.8, false)]
    public void IsVectorInSegment_WhenSegmentHasLength_ChecksLineAndBounds(
        double x, double y, bool expected)
    {
        var segment = new Segment
        {
            begin = new Vector { X = 0.3, Y = 0.6 },
            end = new Vector { X = 0.1, Y = 0.2 }
        };

        Assert.That(Geometry.IsVectorInSegment(new Vector { X = x, Y = y }, segment),
            Is.EqualTo(expected));
    }

    [TestCase(2, true)]
    [TestCase(3, false)]
    public void IsVectorInSegment_WhenEndpointsCoincide_AcceptsOnlyThatPoint(double x, bool expected)
    {
        var point = new Vector { X = 2, Y = 4 };
        var segment = new Segment { begin = point, end = point };

        Assert.That(Geometry.IsVectorInSegment(new Vector { X = x, Y = 4 }, segment),
            Is.EqualTo(expected));
    }
}
