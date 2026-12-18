using NNTU_Map.Models;
using NNTU_Map.Services;

namespace NNTU_Map.Controllers;

internal sealed class ScheduleContr(IDataSource source)
{
    public ScheduleMngr? Load(string name)
    {
        var data = source.LoadGroup(name);
        return data == null ? null : new ScheduleMngr(data);
    }
}
