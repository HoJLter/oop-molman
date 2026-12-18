using System.IO;
using System.Text.Json;
using NNTU_Map.Models;

namespace NNTU_Map.Services;

public interface IDataSource
{
    List<Building> LoadBuildings();
    ScheduleData? LoadGroup(string name);
}

public sealed class DataLoader(string directory) : IDataSource
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public List<Building> LoadBuildings()
    {
        var file = Path.Combine(directory, "Buildings.json");
        return Read<BuildingCollection>(file).Buildings;
    }

    public ScheduleData? LoadGroup(string name)
    {
        var folder = Path.Combine(directory, "schedules");
        var file = Directory.EnumerateFiles(folder, "*.json")
            .FirstOrDefault(f => string.Equals(
                Path.GetFileNameWithoutExtension(f), name.Trim(),
                StringComparison.OrdinalIgnoreCase));
        return file == null ? null : Read<ScheduleData>(file);
    }

    private static T Read<T>(string file) where T : class
    {
        var json = File.ReadAllText(file);
        return JsonSerializer.Deserialize<T>(json, Options)
            ?? throw new JsonException("Пустой файл данных");
    }
}
