using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Tests.Helpers;

namespace TrafficSimulation.Tests.Domain;

/// <summary>
/// Traffic that meets head-on at a junction must not lock itself up: lanes are counted per direction,
/// so a car waiting to leave a road does not occupy the lane that another car wants to enter.
/// </summary>
public class GridlockTests
{
    [Fact]
    public void OncomingQueuesAtACornerDoNotBlockEachOther()
    {
        // An L-shaped corner: the vertical road is drawn towards the corner, the horizontal one away
        // from it, exactly like the corner of a street grid drawn by hand.
        TestCity test = new();
        Intersection top = test.Node(0, 0);
        Intersection corner = test.Node(0, 100);
        Intersection right = test.Node(100, 100);
        Road vertical = test.AddTwoWayRoad(top, corner);
        Road horizontal = test.AddTwoWayRoad(corner, right);

        // A short queue on each road, both heading for the corner.
        Vehicle[] southbound =
        [
            test.PlaceVehicle(vertical, 90, isMovingForward: true),
            test.PlaceVehicle(vertical, 80, isMovingForward: true),
        ];
        Vehicle[] westbound =
        [
            test.PlaceVehicle(horizontal, 10, isMovingForward: false),
            test.PlaceVehicle(horizontal, 20, isMovingForward: false),
        ];

        test.City.Update(600);

        // Every car got round the corner at some point; none of them is still waiting at it.
        foreach (Vehicle vehicle in southbound.Concat(westbound))
        {
            Assert.False(
                IsWaitingAtCorner(vehicle, corner),
                $"A vehicle is still stuck at the corner on {(vehicle.CurrentRoad == vertical ? "the vertical" : "the horizontal")} road.");
        }
    }

    [Fact]
    public void FreeLanesIgnoreVehiclesTravellingTheOtherWay()
    {
        TestCity test = new();
        Intersection top = test.Node(0, 0);
        Intersection corner = test.Node(0, 100);
        Intersection right = test.Node(100, 100);
        Road vertical = test.AddTwoWayRoad(top, corner);
        Road horizontal = test.AddTwoWayRoad(corner, right);

        // This car stands at the corner end of the horizontal road, driving towards the corner.
        test.PlaceVehicle(horizontal, 2, isMovingForward: false);
        Vehicle entering = test.PlaceVehicle(vertical, 95, isMovingForward: true);

        // It drives the other way, so the lane leading away from the corner is still free.
        Assert.Equal([1], horizontal.GetFreeLanes(entering));
    }

    [Fact]
    public void FreeLanesLookAtTheEndTheVehicleActuallyEntersThrough()
    {
        // The second road is drawn towards the shared junction, so a car arriving from the first road
        // enters it at its end and drives backwards along it.
        TestCity test = new();
        Intersection left = test.Node(0, 0);
        Intersection middle = test.Node(100, 0);
        Intersection right = test.Node(200, 0);
        Road first = test.AddTwoWayRoad(left, middle);
        Road second = test.AddTwoWayRoad(right, middle);

        Vehicle entering = test.PlaceVehicle(first, 95, isMovingForward: true);

        // A car parked right behind the entry point, driving the same way the entering car will.
        test.PlaceVehicle(second, second.Length - 2, isMovingForward: false);

        Assert.Empty(second.GetFreeLanes(entering));
    }

    private static bool IsWaitingAtCorner(Vehicle vehicle, Intersection corner)
        => vehicle.ApproachedJunction == corner
           && vehicle.SpeedKph == 0
           && vehicle.DistanceToStopLine() < 10;
}
