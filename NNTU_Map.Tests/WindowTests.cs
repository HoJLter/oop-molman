using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNTU_Map.Models;

namespace NNTU_Map.Tests;

// ЛР № 4. Проверяем действия через элементы формы в потоке STA.
[TestClass]
public class WindowTests
{
    [STATestMethod]
    public void SearchChangesFloorAndDisplaysPlan()
    {
        var window = new MainWindow();
        try
        {
            var buildings = (ComboBox)window.FindName("BuildingComboBox");
            buildings.SelectedItem = buildings.Items.Cast<Building>().Single(b => b.Number == 4);
            var search = (TextBox)window.FindName("SearchBox");
            search.Text = "4409";

            Assert.AreEqual(4, ((ComboBox)window.FindName("FloorComboBox")).SelectedItem);
            Assert.AreEqual("4409", ((TextBlock)window.FindName("RoomNameText")).Text);
            Assert.IsNotNull(((Image)window.FindName("MapImage")).Source);

            search.Text = "99999";
            Assert.AreEqual("—", ((TextBlock)window.FindName("RoomNameText")).Text);
            Assert.IsNotNull(((Image)window.FindName("MapImage")).Source);
        }
        finally { window.Close(); }
    }

    [STATestMethod]
    public void DoubleClickOpensOnlyAnInPersonLesson()
    {
        var window = new MainWindow();
        try
        {
            var tabs = (TabControl)window.FindName("MainTabs");
            tabs.SelectedIndex = 1;
            ((TextBox)window.FindName("GroupTextBox")).Text = "25-ИСТ-1-2";
            ((DatePicker)window.FindName("ScheduleDatePicker")).SelectedDate = new DateTime(2026, 11, 23);
            ((Button)window.FindName("SearchGroupBtn")).RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));
            var list = (ListBox)window.FindName("ScheduleList");
            Assert.AreEqual(2, list.Items.Count);

            DoubleClick(list, 1);
            Assert.AreEqual(1, tabs.SelectedIndex);
            DoubleClick(list, 0);
            Assert.AreEqual(0, tabs.SelectedIndex);
            Assert.AreEqual("4409", ((TextBox)window.FindName("SearchBox")).Text);
        }
        finally { window.Close(); }
    }

    private static void DoubleClick(ListBox list, int index)
    {
        list.SelectedIndex = index;
        list.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
        {
            RoutedEvent = Control.MouseDoubleClickEvent
        });
    }
}
