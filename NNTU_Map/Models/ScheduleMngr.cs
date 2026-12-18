namespace NNTU_Map.Models;

public record Day(DateTime? Source, List<ScheduleItem> Items);

public sealed class ScheduleMngr(ScheduleData data)
{
    public Day ForDate(DateTime date)
    {
        date = date.Date;
        // День недели и чётность совпадают через 14 дней.
        var source = data.Items.Select(i => i.Date.Date)
            .Where(d => (date - d).Days % 14 == 0)
            .OrderBy(d => Math.Abs((date - d).Days))
            .ThenBy(d => d)
            .Select(d => (DateTime?)d).FirstOrDefault();

        var items = data.Items.Where(i => i.Date.Date == source)
            .OrderBy(i => i.Time.Split('—')[0].Trim().PadLeft(5, '0'),
                StringComparer.Ordinal)
            .Select(i => i with { Date = date }).ToList();
        return new Day(source, items);
    }
}
