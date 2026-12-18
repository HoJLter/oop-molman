namespace NNTU_Map.Models
{
    public class Building
    {
        public int Number { get; set; }
        public string Name { get; set; } = "";
        public Dictionary<int, string> DefaultMaps { get; set; } = new();
        public List<RoomAsset> Rooms { get; set; } = new();
    }

    public class BuildingCollection
    {
        public List<Building> Buildings { get; set; } = new();
    }
}