using TrafficSimulation.App.Rendering;
using TrafficSimulation.Engine;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Geometry;
using TrafficSimulation.Engine.Randomness;

namespace TrafficSimulation.Tests.Rendering;

public class LaneOffsetTests
{
    private const double LaneWidth = SimulationConstants.LaneWidthMetres;

    [Theory]
    [InlineData(1, 1, 0.5)]
    [InlineData(2, 1, 1.5)]
    [InlineData(2, 2, 0.5)]
    public void TwoWayLanesAreOnTheRightHalfOfTheRoad(int lanes, int lane, double expectedLanes)
    {
        Road road = CreateRoad(RoadType.TwoWay, lanes);

        foreach (bool forward in new[] { true, false })
        {
            Vehicle vehicle = Vehicle.Place(road, 50, lane, forward);

            Assert.Equal(expectedLanes * LaneWidth, CityMapRenderer.GetLaneOffsetMetres(vehicle), 9);
        }
    }

    [Theory]
    [InlineData(1, 1, 0)]
    [InlineData(2, 1, 0.5)]
    [InlineData(2, 2, -0.5)]
    [InlineData(3, 1, 1)]
    [InlineData(3, 3, -1)]
    public void OneWayLanesAreSpreadAroundTheCentreLine(int lanes, int lane, double expectedLanes)
    {
        Road road = CreateRoad(RoadType.OneWay, lanes);
        Vehicle vehicle = Vehicle.Place(road, 50, lane);

        Assert.Equal(expectedLanes * LaneWidth, CityMapRenderer.GetLaneOffsetMetres(vehicle), 9);
    }

    [Fact]
    public void VehiclesKeepToTheRightOfTheirDirectionOfTravel()
    {
        // The road runs east; the y axis points down, so "right" of an eastbound car is +y.
        Road road = CreateRoad(RoadType.TwoWay, 1);

        Vector2 eastbound = CityMapRenderer.GetVehicleCentre(Vehicle.Place(road, 50, 1, isMovingForward: true));
        Vector2 westbound = CityMapRenderer.GetVehicleCentre(Vehicle.Place(road, 50, 1, isMovingForward: false));

        Assert.Equal(0.5 * LaneWidth, eastbound.Y, 9);
        Assert.Equal(-0.5 * LaneWidth, westbound.Y, 9);
        Assert.Equal(50, eastbound.X, 9);
        Assert.Equal(50, westbound.X, 9);
    }

    private static Road CreateRoad(RoadType type, int lanes)
    {
        City city = new(new SystemRandomSource(1));
        Road road = city.CreateRoad(
            city.GetOrCreateIntersection(new Vector2(0, 0)),
            city.GetOrCreateIntersection(new Vector2(100, 0)));

        city.SetLanesPerDirection(road, lanes);
        city.SetRoadType(road, type);
        return road;
    }
}
