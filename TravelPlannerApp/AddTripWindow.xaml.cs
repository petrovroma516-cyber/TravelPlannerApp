using System;
using System.Windows;
using TravelPlannerApp.Data;

namespace TravelPlannerApp
{
    public partial class AddTripWindow : Window
    {
        private DatabaseHelper dbHelper;

        public AddTripWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void BtnBrowseImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "Изображения (*.jpg;*.png)|*.jpg;*.png|Все файлы (*.*)|*.*";

            // Сразу открываем папку Images проекта для удобства
            if (System.IO.Directory.Exists("Images"))
            {
                openFileDialog.InitialDirectory = System.IO.Path.GetFullPath("Images");
            }

            if (openFileDialog.ShowDialog() == true)
            {
                TxtImagePath.Text = openFileDialog.FileName;
            }
        }
        private void BtnSaveTrip_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) ||
                string.IsNullOrWhiteSpace(TxtDestination.Text) ||
                !DpStartDate.SelectedDate.HasValue ||
                !DpEndDate.SelectedDate.HasValue ||
                !decimal.TryParse(TxtBudget.Text, out decimal budget))
            {
                MessageBox.Show("Пожалуйста, заполните все поля корректно (бюджет должен быть числом)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Передаем Текст из TxtImagePath последним параметром в базу данных
            dbHelper.AddTrip(TxtTitle.Text, TxtDestination.Text, DpStartDate.SelectedDate.Value, DpEndDate.SelectedDate.Value, budget, TxtImagePath.Text);

            MessageBox.Show("Поездка успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
    }
}