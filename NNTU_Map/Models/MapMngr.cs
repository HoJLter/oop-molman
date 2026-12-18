namespace NNTU_Map.Models;

public sealed record Place(Building Building, RoomAsset Room);

public sealed class MapMngr(IReadOnlyList<Building> buildings)
{
    public IReadOnlyList<Building> Buildings { get; } = buildings;

    private Building? Get(int number) =>
        Buildings.FirstOrDefault(b => b.Number == number);

    public int[] Floors(int number) =>
        Get(number)?.DefaultMaps.Keys.Order().ToArray() ?? [];

    public string? Plan(int number, int floor) =>
        Get(number)?.DefaultMaps.GetValueOrDefault(floor);

    public Place? Find(int number, string name)
    {
        var building = Get(number);
        if (building == null || string.IsNullOrWhiteSpace(name))
            return null;
        var room = building.Rooms.FirstOrDefault(r =>
            r.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (room == null || !building.DefaultMaps.ContainsKey(room.Floor))
            return null;
        return new Place(building, room);
    }
}
