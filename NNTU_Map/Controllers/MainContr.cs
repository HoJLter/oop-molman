using NNTU_Map.Models;
using NNTU_Map.Services;

namespace NNTU_Map.Controllers;

public sealed class MainContr
{
    private readonly MapMngr map;
    private readonly ScheduleContr loader;
    private ScheduleMngr? schedule;

    public MainContr(IDataSource source)
    {
        map = new MapMngr(source.LoadBuildings());
        loader = new ScheduleContr(source);
    }

    public IReadOnlyList<Building> Buildings => map.Buildings;

    public int[] Floors(int number) => map.Floors(number);

    public string? Plan(int number, int floor) =>
        map.Plan(number, floor);

    public Place? Search(int number, string name) =>
        map.Find(number, name);

    public void ClearGroup() => schedule = null;

    public bool SelectGroup(string name)
    {
        ClearGroup();
        if (!string.IsNullOrWhiteSpace(name))
            schedule = loader.Load(name);
        return schedule != null;
    }

    public Day? ForDate(DateTime date) =>
        schedule?.ForDate(date);

    public Place? Locate(ScheduleItem item) =>
        map.Find(item.Building, item.Room);
}
