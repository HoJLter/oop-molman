using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNTU_Map.Models;

namespace NNTU_Map.Tests;

[TestClass]
public class ScheduleTests
{
    private static readonly DateTime Date = new(2026, 11, 23);
    private readonly ScheduleData data = new()
    {
        Items = [
            new() { Date = Date, Time = "12:00" },
            new() { Date = Date, Time = "9:00" },
            new() { Date = Date.AddDays(14), Time = "11:00" }
        ]
    };

    [TestMethod]
    public void SortsByStartTime()
    {
        var day = new ScheduleMngr(data).ForDate(Date);
        CollectionAssert.AreEqual(new[] { "9:00", "12:00" },
            day.Items.Select(item => item.Time).ToArray());
    }

    [TestMethod]
    public void OppositeWeekIsNotATemplate()
    {
        var day = new ScheduleMngr(data).ForDate(Date.AddDays(7));
        Assert.IsNull(day.Source);
        Assert.AreEqual(0, day.Items.Count);
    }

    [TestMethod]
    public void ExactDateTakesPriority()
    {
        var day = new ScheduleMngr(data).ForDate(Date.AddDays(14));
        Assert.AreEqual("11:00", day.Items.Single().Time);
    }

    [TestMethod]
    public void TemplateDoesNotChangeOriginalDate()
    {
        var day = new ScheduleMngr(data).ForDate(Date.AddDays(28));
        Assert.AreEqual(Date.AddDays(14), day.Source);
        Assert.AreEqual(Date.AddDays(28), day.Items.Single().Date);
        Assert.AreEqual(Date.AddDays(14), data.Items.Last().Date);
    }

    [TestMethod]
    public void EarlierTemplateWinsAtEqualDistance()
    {
        data.Items.Add(new ScheduleItem { Date = Date.AddDays(42) });
        var day = new ScheduleMngr(data).ForDate(Date.AddDays(28));
        Assert.AreEqual(Date.AddDays(14), day.Source);
    }
}
