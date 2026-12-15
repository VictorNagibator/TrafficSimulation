using System.Windows;
using TrafficSimulation.App.Interaction;
using TrafficSimulation.App.Rendering;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Randomness;

namespace TrafficSimulation.Tests.Interaction;

public class MapInputControllerTests
{
    [Fact]
    public void FirstRoadCanBeDrawnOnAnEmptyMap()
    {
        (City city, MapInputController input, MapViewport viewport) = Create();

        DrawRoad(input, viewport, new Point(100, 100), new Point(400, 100));

        Assert.Single(city.Roads);
        Assert.Equal(2, city.Intersections.Count);
        Assert.Equal(MapTool.Select, input.Tool);
    }

    [Fact]
    public void MovingThePreviewDoesNotCreateJunctions()
    {
        (City city, MapInputController input, MapViewport viewport) = Create();
        Point start = new(100, 100);
        city.Editor.CreateRoad(
            city.GetOrCreateIntersection(viewport.ToWorld(start)),
            city.GetOrCreateIntersection(viewport.ToWorld(new Point(100, 400))));

        input.BeginRoadPlacement();
        input.OnLeftButtonDown(start, viewport);
        for (int x = 120; x <= 400; x += 20)
        {
            input.OnMouseMove(new Point(x, 150), viewport, isLeftButtonPressed: false);
        }

        Assert.Equal(2, city.Intersections.Count);
    }

    [Fact]
    public void CancellingARoadLeavesNothingBehind()
    {
        (City city, MapInputController input, MapViewport viewport) = Create();

        input.BeginRoadPlacement();
        input.OnLeftButtonDown(new Point(100, 100), viewport);
        input.OnMouseMove(new Point(300, 100), viewport, isLeftButtonPressed: false);
        input.CancelRoadPlacement();

        Assert.Empty(city.Roads);
        Assert.Empty(city.Intersections);
    }

    [Fact]
    public void RoadStartingAtTheEndOfAnotherSharesItsJunction()
    {
        (City city, MapInputController input, MapViewport viewport) = Create();

        DrawRoad(input, viewport, new Point(100, 100), new Point(400, 100));
        DrawRoad(input, viewport, new Point(400, 100), new Point(400, 400));

        Assert.Equal(2, city.Roads.Count);
        Assert.Equal(3, city.Intersections.Count);
        Assert.Same(city.Roads[0].EndIntersection, city.Roads[1].StartIntersection);
    }

    [Fact]
    public void RoadCanBeExtendedInAStraightLine()
    {
        (City city, MapInputController input, MapViewport viewport) = Create();

        DrawRoad(input, viewport, new Point(100, 100), new Point(400, 100));
        DrawRoad(input, viewport, new Point(400, 100), new Point(700, 100));

        // A click on the extension of a road is empty space, not a click on that road.
        Assert.Equal(2, city.Roads.Count);
        Assert.Equal(3, city.Intersections.Count);
        Assert.Same(city.Roads[0].EndIntersection, city.Roads[1].StartIntersection);
    }

    [Fact]
    public void ZeroLengthRoadIsNotCreated()
    {
        (City city, MapInputController input, MapViewport viewport) = Create();

        DrawRoad(input, viewport, new Point(100, 100), new Point(100, 100));

        Assert.Empty(city.Roads);
        Assert.Empty(city.Intersections);
    }

    private static (City City, MapInputController Input, MapViewport Viewport) Create()
    {
        City city = new(new SystemRandomSource(1));
        return (city, new MapInputController(city), new MapViewport());
    }

    /// <summary>Draws a road the way the user does: tool button, click, move, click.</summary>
    private static void DrawRoad(MapInputController input, MapViewport viewport, Point from, Point to)
    {
        input.BeginRoadPlacement();
        input.OnLeftButtonDown(from, viewport);
        input.OnMouseMove(to, viewport, isLeftButtonPressed: false);
        input.OnLeftButtonDown(to, viewport);
    }
}
