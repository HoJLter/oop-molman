using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNTU_Map.Models;

namespace NNTU_Map.Tests;

[TestClass]
public class MapTests
{
    private readonly Building building = new()
    {
        Number = 2,
        Rooms = [new RoomAsset { Name = "А", Floor = 3 }]
    };

    [TestMethod]
    public void RoomWithoutFloorPlanIsUnavailable()
    {
        var map = new MapMngr([building]);
        Assert.IsNull(map.Find(2, "А"));
    }

    [TestMethod]
    public void SearchIgnoresCaseAndSpaces()
    {
        building.DefaultMaps[3] = "floor.png";
        var map = new MapMngr([building]);
        Assert.AreEqual(3, map.Find(2, " а ")?.Room.Floor);
    }

    [TestMethod]
    public void SearchIsLimitedToSelectedBuilding()
    {
        building.DefaultMaps[3] = "floor.png";
        var map = new MapMngr([building]);
        Assert.IsNull(map.Find(1, "А"));
    }

    [TestMethod]
    public void FloorsIncludeGroundLevelAndAreSorted()
    {
        building.DefaultMaps[3] = "upper.png";
        building.DefaultMaps[0] = "ground.png";
        var map = new MapMngr([building]);
        CollectionAssert.AreEqual(new[] { 0, 3 }, map.Floors(2));
        Assert.AreEqual("ground.png", map.Plan(2, 0));
    }
}
