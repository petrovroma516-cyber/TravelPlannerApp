using System;
using System.Windows;
using System.Windows.Controls;
using TravelPlannerApp.Data;
using System.Linq;

namespace TravelPlannerApp
{
    public partial class MainWindow : Window
    {
        private DatabaseHelper dbHelper;

        public MainWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadTrips();
        }

        // Загрузка списка поездок в ListBox
        private void LoadTrips()
        {
            var trips = dbHelper.GetAllTrips();
            LbTrips.ItemsSource = trips;

            // Управляем видимостью заглушки и списка
            if (trips == null || trips.Count == 0)
            {
                EmptyStatePanel.Visibility = Visibility.Visible;
                LbTrips.Visibility = Visibility.Collapsed;
            }
            else
            {
                EmptyStatePanel.Visibility = Visibility.Collapsed;
                LbTrips.Visibility = Visibility.Visible;
            }
        }

        // Кнопка добавления новой поездки (пока сделаем заглушку)
        private void BtnAddTrip_Click(object sender, RoutedEventArgs e)
        {
            AddTripWindow addWindow = new AddTripWindow();
            addWindow.ShowDialog();
            LoadTrips(); // Перезагружаем список поездок после закрытия окна добавления
        }

        // Кнопка открытия деталей поездки
        private void BtnOpenTrip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is int tripID)
            {
                // Находим саму поездку по ID из списка
                var trip = dbHelper.GetAllTrips().FirstOrDefault(t => t.TripID == tripID);
                if (trip != null)
                {
                    TripDetailsWindow detailsWindow = new TripDetailsWindow(trip);
                    detailsWindow.ShowDialog();
                    LoadTrips(); // Обновляем главное окно после закрытия
                }
            }
        }
        private void BtnDeleteTrip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int tripId)
            {
                var result = MessageBox.Show(
                    "Вы действительно хотите удалить эту поездку и все связанные с ней данные?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        dbHelper.DeleteTrip(tripId);
                        LoadTrips(); // Перезагружаем список и обновляем заглушку
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении поездки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}