using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNTU_Map.Controllers;
using NNTU_Map.Services;

namespace NNTU_Map.Tests;

[TestClass]
public class ControllerTests
{
    private readonly MainContr controller = new(
        new DataLoader(Path.Combine(AppContext.BaseDirectory, "Data")));
    private static readonly DateTime Date = new(2026, 11, 23);

    [TestMethod]
    public void ManualSearchReturnsCorrectFloor()
    {
        Assert.AreEqual(4, controller.Search(4, "4409")?.Room.Floor);
        Assert.IsNull(controller.Search(4, "99999"));
    }

    [TestMethod]
    public void LessonAndManualSearchLeadToSameRoom()
    {
        Assert.IsTrue(controller.SelectGroup("25-ист-1-2"));
        var lesson = controller.ForDate(Date)!.Items.First();
        Assert.AreEqual("Вычислительная математика", lesson.Subject);
        var place = controller.Locate(lesson);
        Assert.AreEqual("Assets/maps/4/4409.png", place?.Room.Image);
        Assert.AreEqual(controller.Search(4, "4409"), place);
    }

    [TestMethod]
    public void RemoteLectureHasNoRoom()
    {
        Assert.IsTrue(controller.SelectGroup("25-ИСТ-1-2"));
        var lecture = controller.ForDate(Date)!.Items.Single(i => i.Building == 0);
        Assert.IsNull(controller.Locate(lecture));
    }

    [TestMethod]
    public void UnknownGroupClearsPreviousSchedule()
    {
        Assert.IsTrue(controller.SelectGroup("25-ИСТ-1-2"));
        Assert.IsFalse(controller.SelectGroup("???"));
        Assert.IsNull(controller.ForDate(Date));
    }
}
