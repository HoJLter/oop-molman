using System.IO.Compression;
using System.Text;

namespace NNTU_Map.Services;

// Одинаковые блоки разных планов корпуса хранятся один раз.
public sealed class MapAtlas
{
    private const int Side = 64;
    private const int TileBytes = Side * Side * 4;
    private readonly Dictionary<string, Plan> plans = new(StringComparer.OrdinalIgnoreCase);
    private readonly byte[] pixels;
    private record Plan(int Width, int Height, int[] Tiles);

    public MapAtlas(Stream file)
    {
        using var reader = new BinaryReader(file);
        byte[] index = reader.ReadBytes(reader.ReadInt32());
        using var stream = new BrotliStream(new MemoryStream(index), CompressionMode.Decompress);
        using var entries = new BinaryReader(stream);
        int count = entries.ReadInt32();
        int maxId = 0;
        for (int i = 0; i < count; i++)
        {
            var name = Encoding.UTF8.GetString(entries.ReadBytes(entries.ReadInt32()));
            int width = entries.ReadInt32();
            int height = entries.ReadInt32();
            var ids = new int[Blocks(width) * Blocks(height)];
            for (int j = 0; j < ids.Length; j++)
            {
                ids[j] = entries.ReadInt32();
                maxId = Math.Max(maxId, ids[j]);
            }
            plans.Add(name, new Plan(width, height, ids));
        }
        using var blocks = new BrotliStream(file, CompressionMode.Decompress);
        pixels = new byte[checked((maxId + 1) * TileBytes)];
        blocks.ReadExactly(pixels);
    }

    private static int Blocks(int size) => (size + Side - 1) / Side;

    public (int Width, int Height, byte[] Bgra) Read(string name)
    {
        if (!plans.TryGetValue(name, out var plan))
            throw new FileNotFoundException(name);

        int w = plan.Width, h = plan.Height;
        var image = new byte[w * h * 4];
        int tile = 0;
        for (int y = 0; y < h; y += Side)
        for (int x = 0; x < w; x += Side)
        {
            int offset = plan.Tiles[tile++] * TileBytes;
            int length = Math.Min(Side, w - x) * 4;
            for (int row = 0; row < Math.Min(Side, h - y); row++)
                Buffer.BlockCopy(pixels, offset + row * Side * 4,
                    image, ((y + row) * w + x) * 4, length);
        }
        return (w, h, image);
    }
}
