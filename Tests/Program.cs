using NNTU_Map.Models;
using NNTU_Map.Controllers;
using NNTU_Map.Services;

static void Check(bool ok, string name)
{
    if (!ok) throw new Exception(name);
    Console.WriteLine("OK " + name);
}

var date = new DateTime(2026, 11, 23);
var data = new ScheduleData
{
    Items = [
        new() { Date = date, Time = "12:00" },
        new() { Date = date, Time = "9:00" },
        new() { Date = date.AddDays(14), Time = "11:00" }
    ]
};
var m = new ScheduleMngr(data);
Check(m.ForDate(date).Items.First().Time == "9:00", "Сортировка");
Check(m.ForDate(date.AddDays(7)).Items.Count == 0, "Чётность");
Check(m.ForDate(date.AddDays(14)).Items.Count == 1, "Точная дата");
var day = m.ForDate(date.AddDays(28));
Check(day.Source == date.AddDays(14) &&
    day.Items.Single().Date == date.AddDays(28) &&
    data.Items.Last().Date == date.AddDays(14), "Копия");
var b = new Building { Number = 2 };
b.Rooms.Add(new RoomAsset { Floor = 3, Name = "А" });
var map = new MapMngr([b]);
Check(map.Find(2, "А") == null, "Нет плана");
b.DefaultMaps[3] = "map.png";
Check(map.Find(2, " а ")?.Room.Floor == 3, "Регистр");
Check(map.Find(1, "А") == null, "Другой корпус");

var path = Path.Combine(AppContext.BaseDirectory, "Data");
var c = new MainContr(new DataLoader(path));
Check(c.Search(4, "4409")?.Room.Floor == 4 &&
    c.Search(4, "99999") == null, "Ф1. Поиск");
Check(c.SelectGroup("25-ист-1-2"), "Загрузка");
var list = c.ForDate(date)!.Items;
Check(list[0].Subject == "Вычислительная математика" &&
    c.Locate(list[0])?.Room.Image == "Assets/maps/4/4409.png",
    "Ф2. Переход из расписания");
Check(list[1].Building == 0 && c.Locate(list[1]) == null,
    "Ф3. Дистанционное занятие");
Check(!c.SelectGroup("???") && c.ForDate(date) == null,
    "Сброс предыдущей группы");
