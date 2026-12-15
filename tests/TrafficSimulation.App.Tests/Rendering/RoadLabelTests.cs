using TrafficSimulation.App.Rendering;

namespace TrafficSimulation.Tests.Rendering;

public class RoadLabelTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(30, 30)]
    [InlineData(-60, -60)]
    [InlineData(180, 0)]
    [InlineData(150, -30)]
    [InlineData(-120, 60)]
    [InlineData(90, 90)]
    [InlineData(-90, 90)]
    public void LabelsAreNeverUpsideDown(double roadDegrees, double expectedDegrees)
    {
        double angle = CityMapRenderer.GetReadableTextAngle(roadDegrees * Math.PI / 180);

        Assert.Equal(expectedDegrees, angle * 180 / Math.PI, 9);
    }
}
