namespace NNTU_Map.Models
{
    public record ScheduleItem
    {
        public DateTime Date { get; set; }
        public string Time { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Teacher { get; set; } = "";
        public int Building { get; set; }
        public string Room { get; set; } = "";
        public string Type { get; set; } = "lecture";
    }

    public class ScheduleData
    {
        public string Group { get; set; } = "";
        public List<ScheduleItem> Items { get; set; } = new();
    }
}