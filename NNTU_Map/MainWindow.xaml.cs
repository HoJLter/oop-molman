using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using NNTU_Map.Controllers;
using NNTU_Map.Models;
using NNTU_Map.Services;

namespace NNTU_Map;

public partial class MainWindow : Window
{
    private readonly MainContr controller = null!;
    private bool updating;

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data");
            controller = new MainContr(new DataLoader(path));
        }
        catch (Exception e) when (IsDataError(e))
        {
            MessageBox.Show("Не удалось открыть карту. " + e.Message);
            Application.Current.Shutdown();
            return;
        }
        BuildingComboBox.ItemsSource = controller.Buildings;
        BuildingComboBox.SelectedIndex = 0;
        GroupTextBox.Text = "25-ИСТ-1-2";
        ScheduleDatePicker.SelectedDate = DateTime.Today;
        GroupTextBox.TextChanged += (_, _) =>
        {
            controller.SelectGroup("");
            ShowDay();
        };
        SizeChanged += (_, _) => MapImage.MaxHeight = Math.Max(1, ActualHeight - 200);
    }

    private static bool IsDataError(Exception e) =>
        e is IOException or UnauthorizedAccessException or JsonException;

    private void BuildingComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BuildingComboBox.SelectedItem is not Building b) return;
        FloorComboBox.ItemsSource = controller.Floors(b.Number);
        FloorComboBox.SelectedIndex = 0;
    }

    private void FloorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (updating || FloorComboBox.SelectedItem is not int) return;
        SearchBox.Clear();
        Search();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!updating) Search();
    }

    private void Search()
    {
        if (BuildingComboBox.SelectedItem is not Building b ||
            FloorComboBox.SelectedItem is not int floor) return;
        string query = SearchBox.Text.Trim();
        var place = controller.Search(b.Number, query);
        if (place != null)
        {
            Display(place);
            return;
        }
        RoomNameText.Text = "—";
        RoomDescText.Text = $"Выберите аудиторию на этаже {floor}";
        StatusText.Text = query.Length == 0 ? "" : "Аудитория не найдена в корпусе";
        ShowImage(controller.Plan(b.Number, floor));
    }

    private void Display(Place place)
    {
        updating = true;
        try
        {
            BuildingComboBox.SelectedItem = place.Building;
            FloorComboBox.SelectedItem = place.Room.Floor;
            SearchBox.Text = place.Room.Name;
            RoomNameText.Text = place.Room.Name;
            RoomDescText.Text = place.Room.Description;
            StatusText.Text = "";
            ShowImage(place.Room.Image);
        }
        finally { updating = false; }
    }

    private MapAtlas? atlas;
    private string? currentResource;

    private void ShowImage(string? path)
    {
        MapImage.Source = null;
        if (string.IsNullOrEmpty(path)) return;
        try
        {
            string building = Path.GetFileName(Path.GetDirectoryName(path))!;
            string resource = $"maps/{building}.map";
            if (currentResource != resource || atlas == null)
            {
                using var file = typeof(MainWindow).Assembly.GetManifestResourceStream(resource)
                    ?? throw new FileNotFoundException(resource);
                atlas = new MapAtlas(file);
                currentResource = resource;
            }
            var plan = atlas.Read(Path.GetFileName(path));
            MapImage.Source = BitmapSource.Create(plan.Width, plan.Height, 96, 96,
                System.Windows.Media.PixelFormats.Bgra32, null, plan.Bgra, plan.Width * 4);
        }
        catch (IOException)
        {
            StatusText.Text = "Изображение недоступно";
        }
    }

    private void LoadGroup()
    {
        try
        {
            if (!controller.SelectGroup(GroupTextBox.Text))
            {
                ScheduleList.ItemsSource = null;
                TodaySummaryText.Text = "Группа не найдена";
                return;
            }
            ShowDay();
        }
        catch (Exception e) when (IsDataError(e))
        {
            ScheduleList.ItemsSource = null;
            TodaySummaryText.Text = "Ошибка чтения расписания";
        }
    }

    private void ShowDay()
    {
        var date = ScheduleDatePicker.SelectedDate;
        var day = date.HasValue ? controller.ForDate(date.Value) : null;
        ScheduleList.ItemsSource = day?.Items;
        TodaySummaryText.Text = day switch
        {
            null => date == null ? "Выберите дату" : "Введите группу и нажмите Enter",
            { Items.Count: 0 } => "Занятий нет",
            _ => $"Пар: {day.Items.Count}. Первая в {day.Items[0].Time}" +
                (day.Source == date ? "" : $" (образец от {day.Source:dd.MM.yyyy})")
        };
    }

    private void ScheduleList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ScheduleList.SelectedItem is not ScheduleItem item) return;
        var place = controller.Locate(item);
        if (place == null)
        {
            TodaySummaryText.Text = "Для занятия нет аудитории на карте";
            return;
        }
        Display(place);
        MainTabs.SelectedIndex = 0;
    }

    private void GroupTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        LoadGroup();
        e.Handled = true;
    }

    private void SearchGroupBtn_Click(object sender, RoutedEventArgs e) => LoadGroup();

    private void ScheduleDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        => ShowDay();

    private void PrevWeekBtn_Click(object sender, RoutedEventArgs e)
        => ShiftWeek(-7);

    private void NextWeekBtn_Click(object sender, RoutedEventArgs e)
        => ShiftWeek(7);

    private void ShiftWeek(int days)
    {
        var date = ScheduleDatePicker.SelectedDate ?? DateTime.Today;
        long ticks = date.Ticks + days * TimeSpan.TicksPerDay;
        if (ticks >= DateTime.MinValue.Ticks && ticks <= DateTime.MaxValue.Ticks)
            ScheduleDatePicker.SelectedDate = date.AddDays(days);
    }
}
