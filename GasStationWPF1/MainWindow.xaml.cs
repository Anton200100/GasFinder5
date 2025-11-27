using GasStationWPF1.Services;
using System.Windows;
using System.Linq;
using GasStationWPF1.Models;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Input;
using System.Diagnostics;

namespace GasStationWPF1
{
    public partial class MainWindow : Window
    {
        private DatabaseService db = new DatabaseService();
        private List<GasStation> AllStations = new List<GasStation>();

        public MainWindow()
        {
            InitializeComponent();

            var db = new DatabaseService();
            db.UpdatePlaceholderForAll(@"E:\курсач наносит ответный удар\photo_5256125894349229259_y.jpg");

            LoadStations();
        }

        private void LoadStations()
        {
            AllStations = db.GetGasStations();
            StationsList.ItemsSource = AllStations;
        }

        private void ApplyFilters()
        {
            // Защитный барьер от NullReference
            if (StationsList == null ||
                FuelFilter == null ||
                MaxPriceBox == null ||
                SearchBox == null ||
                AllStations == null)
                return;

            IEnumerable<GasStation> filtered = AllStations;

            // Безопасный поиск
            string search = SearchBox.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(s =>
                    (s.Name?.ToLower().Contains(search) == true) ||
                    (s.Address?.ToLower().Contains(search) == true));
            }

            // Безопасный фильтр по типу топлива
            if (FuelFilter.SelectedItem is ComboBoxItem item &&
                item.Content?.ToString() != "Все виды топлива")
            {
                string fuelType = item.Content.ToString();
                filtered = filtered.Where(s => s.FuelType == fuelType);
            }

            // Безопасный фильтр по цене
            if (double.TryParse(MaxPriceBox.Text, out double maxPrice) && maxPrice > 0)
            {
                // Отладочный вывод
                Debug.WriteLine($"Фильтруем по цене до: {maxPrice}");
                foreach (var station in filtered)
                {
                    Debug.WriteLine($"Станция: {station.Name}, Цена: {station.Price}, Тип: {station.Price.GetType()}");
                }

                filtered = filtered.Where(s => s.Price <= maxPrice);
            }

            StationsList.ItemsSource = filtered.ToList();
        }

        private void SearchBox_TextChanged(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void MaxPriceBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры и точку
            bool isDigit = char.IsDigit(e.Text, 0);
            bool isDot = e.Text == ".";

            // Если точка уже есть в тексте, запрещаем вторую
            bool dotAlreadyExists = (sender as TextBox)?.Text?.Contains(".") == true;

            e.Handled = !(isDigit || (isDot && !dotAlreadyExists));
        }
    }
}