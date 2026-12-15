using TrafficSimulation.Engine;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Geometry;
using TrafficSimulation.Engine.Randomness;

namespace TrafficSimulation.Tests.Simulation;

public class CityEditorHitTestTests
{
    private const double Tolerance = 1;

    [Fact]
    public void FindRoadAt_HitsTheEdgeOfAWideRoad()
    {
        (City city, Road road) = CreateRoad(lanesPerDirection: 3);
        double nearEdge = (road.Width / 2) - 0.5;

        Assert.Same(road, city.Editor.FindRoadAt(new Vector2(50, nearEdge), Tolerance));
    }

    [Fact]
    public void FindRoadAt_IgnoresPointsBesideTheRoad()
    {
        (City city, Road road) = CreateRoad(lanesPerDirection: 1);
        double outside = (road.Width / 2) + Tolerance + 0.5;

        Assert.Null(city.Editor.FindRoadAt(new Vector2(50, outside), Tolerance));
    }

    [Fact]
    public void FindRoadAt_IgnoresPointsOnTheExtensionOfTheRoad()
    {
        (City city, _) = CreateRoad(lanesPerDirection: 1);

        Assert.Null(city.Editor.FindRoadAt(new Vector2(150, 0), Tolerance));
    }

    [Fact]
    public void FindIntersectionAt_HitsTheEdgeOfALargeJunction()
    {
        (City city, Road road) = CreateRoad(lanesPerDirection: 4);
        Intersection junction = road.EndIntersection;
        double insideSquare = junction.HalfWidth - 0.5;

        Assert.Same(junction, city.Editor.FindIntersectionAt(new Vector2(100, insideSquare), Tolerance));
    }

    private static (City City, Road Road) CreateRoad(int lanesPerDirection)
    {
        City city = new(new SystemRandomSource(1));
        Road road = city.CreateRoad(
            city.GetOrCreateIntersection(new Vector2(0, 0)),
            city.GetOrCreateIntersection(new Vector2(100, 0)));

        city.SetLanesPerDirection(road, lanesPerDirection);
        return (city, road);
    }
}
