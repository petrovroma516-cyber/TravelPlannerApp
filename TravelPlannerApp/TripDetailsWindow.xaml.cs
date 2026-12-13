using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TravelPlannerApp.Data;
using TravelPlannerApp.Models;

namespace TravelPlannerApp
{
    public partial class TripDetailsWindow : Window
    {
        private Trip currentTrip;
        private DatabaseHelper dbHelper;

        private int? editingRouteId = null;
        private int? editingChecklistItemId = null;
        private int? editingExpenseId = null;

        public TripDetailsWindow(Trip trip)
        {
            InitializeComponent();
            currentTrip = trip;
            dbHelper = new DatabaseHelper();

            // Заполняем шапку
            TxtTripTitle.Text = currentTrip.Title;
            TxtTripDestination.Text = $"Направление: {currentTrip.Destination}";

            LoadAllData();
        }

        private void LoadAllData()
        {
            // Загрузка маршрутов
            DgRoutes.ItemsSource = dbHelper.GetRoutes(currentTrip.TripID);

            // Загрузка чек-листа и обновление прогресса сборов
            var checklist = dbHelper.GetChecklist(currentTrip.TripID);
            LbChecklist.ItemsSource = checklist;
            UpdateChecklistProgress();

            // Загрузка расходов, расчет баланса и прогресса бюджета
            var expenses = dbHelper.GetExpenses(currentTrip.TripID);
            DgExpenses.ItemsSource = expenses;

            decimal totalSpent = expenses.Sum(e => e.Amount);
            decimal balance = currentTrip.Budget - totalSpent;
            TxtBudgetBalance.Text = $"{balance:N2} руб. (Потрачено: {totalSpent:N2} руб.)";
            TxtBudgetBalance.Foreground = balance >= 0 ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;

            UpdateBudgetProgress(totalSpent);
        }

        private void UpdateBudgetProgress(decimal totalSpent)
        {
            if (currentTrip.Budget <= 0)
            {
                PbBudget.Value = 0;
                TxtBudgetPercent.Text = "Бюджет не задан";
                PbBudget.Foreground = System.Windows.Media.Brushes.Gray;
                return;
            }

            double rawPercent = (double)(totalSpent / currentTrip.Budget) * 100.0;
            double clampedValue = Math.Max(0.0, Math.Min(100.0, rawPercent));

            PbBudget.Value = clampedValue;
            TxtBudgetPercent.Text = $"Потрачено: {rawPercent:0.#}%";

            if (rawPercent > 100.0)
                PbBudget.Foreground = System.Windows.Media.Brushes.Red;
            else if (rawPercent >= 80.0)
                PbBudget.Foreground = System.Windows.Media.Brushes.DarkOrange;
            else
                PbBudget.Foreground = System.Windows.Media.Brushes.Green;
        }

        private void UpdateChecklistProgress()
        {
            var items = LbChecklist.ItemsSource as IEnumerable<ChecklistItemModel>;
            if (items == null)
            {
                PbChecklist.Value = 0;
                TxtChecklistProgress.Text = "Собрано: 0 из 0 (0%)";
                return;
            }

            var list = items.ToList();
            int totalCount = list.Count;
            int completedCount = list.Count(i => i.IsCompleted);

            if (totalCount == 0)
            {
                PbChecklist.Value = 0;
                TxtChecklistProgress.Text = "Собрано: 0 из 0 (0%)";
                return;
            }

            double percent = (double)completedCount / totalCount * 100.0;
            PbChecklist.Value = percent;
            TxtChecklistProgress.Text = $"Собрано: {completedCount} из {totalCount} ({percent:0}%)";
        }

        // --- МАРШРУТЫ ---

        // Кнопка добавления маршрута
        private void BtnAddRoute_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewRoutePlace.Text) || !DpRouteDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Заполните название места и дату!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dbHelper.AddRoute(currentTrip.TripID, TxtNewRoutePlace.Text, DpRouteDate.SelectedDate.Value, TxtNewRouteNotes.Text);
            TxtNewRoutePlace.Clear();
            TxtNewRouteNotes.Clear();
            DpRouteDate.SelectedDate = null;
            editingRouteId = null;
            LoadAllData();
        }

        // Подгрузка выбранного маршрута в поля для редактирования
        private void BtnEditRoute_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is RouteItem route)
            {
                editingRouteId = route.RouteID;
                TxtNewRoutePlace.Text = route.PlaceName;
                DpRouteDate.SelectedDate = route.VisitDate;
                TxtNewRouteNotes.Text = route.Notes;
            }
        }

        // Сохранение изменений маршрута
        private void BtnSaveRouteEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!editingRouteId.HasValue)
            {
                MessageBox.Show("Сначала нажмите кнопку редактирования у нужной строки маршрута.", "Подсказка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtNewRoutePlace.Text) || !DpRouteDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Заполните название места и дату!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dbHelper.UpdateRoute(editingRouteId.Value, TxtNewRoutePlace.Text, DpRouteDate.SelectedDate.Value, TxtNewRouteNotes.Text);
            editingRouteId = null;
            TxtNewRoutePlace.Clear();
            TxtNewRouteNotes.Clear();
            DpRouteDate.SelectedDate = null;
            LoadAllData();
        }

        // Удаление маршрута
        private void BtnDeleteRoute_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int routeId)
            {
                var result = MessageBox.Show("Удалить выбранный пункт маршрута?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    dbHelper.DeleteRoute(routeId);
                    if (editingRouteId == routeId) editingRouteId = null;
                    LoadAllData();
                }
            }
        }

        // --- ЧЕК-ЛИСТ ---

        // Добавление пункта чек-листа
        private void BtnAddChecklistItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewChecklistItem.Text)) return;

            dbHelper.AddChecklistItem(currentTrip.TripID, TxtNewChecklistItem.Text);
            TxtNewChecklistItem.Clear();
            editingChecklistItemId = null;
            LoadAllData();
        }

        // Подгрузка пункта чек-листа в поле для редактирования
        private void BtnEditChecklistItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ChecklistItemModel item)
            {
                editingChecklistItemId = item.ItemID;
                TxtNewChecklistItem.Text = item.ItemName;
            }
        }

        // Сохранение изменений пункта чек-листа
        private void BtnSaveChecklistEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!editingChecklistItemId.HasValue)
            {
                MessageBox.Show("Сначала нажмите кнопку редактирования у нужного пункта чек-листа.", "Подсказка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtNewChecklistItem.Text))
            {
                MessageBox.Show("Введите текст пункта чек-листа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dbHelper.UpdateChecklistItemName(editingChecklistItemId.Value, TxtNewChecklistItem.Text);
            editingChecklistItemId = null;
            TxtNewChecklistItem.Clear();
            LoadAllData();
        }

        // Удаление пункта чек-листа
        private void BtnDeleteChecklistItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int itemId)
            {
                var result = MessageBox.Show("Удалить этот пункт из чек-листа?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    dbHelper.DeleteChecklistItem(itemId);
                    if (editingChecklistItemId == itemId) editingChecklistItemId = null;
                    LoadAllData();
                }
            }
        }

        // Изменение статуса чек-листа (галочка)
        private void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && cb.DataContext is ChecklistItemModel item)
            {
                dbHelper.UpdateChecklistItemStatus(item.ItemID, cb.IsChecked ?? false);
                UpdateChecklistProgress();
            }
        }

        // --- РАСХОДЫ ---

        // Добавление расхода
        private void BtnAddExpense_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtExpenseCategory.Text) || !decimal.TryParse(TxtExpenseAmount.Text, out decimal amount) || !DpExpenseDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Проверьте правильность заполнения полей расходов (сумма должна быть числом)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dbHelper.AddExpense(currentTrip.TripID, TxtExpenseCategory.Text, amount, DpExpenseDate.SelectedDate.Value, TxtExpenseDesc.Text);
            TxtExpenseCategory.Clear();
            TxtExpenseAmount.Clear();
            TxtExpenseDesc.Clear();
            DpExpenseDate.SelectedDate = null;
            editingExpenseId = null;
            LoadAllData();
        }

        // Подгрузка расхода в поля для редактирования
        private void BtnEditExpense_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ExpenseItem expense)
            {
                editingExpenseId = expense.ExpenseID;
                TxtExpenseCategory.Text = expense.Category;
                TxtExpenseAmount.Text = expense.Amount.ToString();
                DpExpenseDate.SelectedDate = expense.ExpenseDate;
                TxtExpenseDesc.Text = expense.Description;
            }
        }

        // Сохранение изменений расхода
        private void BtnSaveExpenseEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!editingExpenseId.HasValue)
            {
                MessageBox.Show("Сначала нажмите кнопку редактирования у нужного расхода.", "Подсказка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtExpenseCategory.Text) || !decimal.TryParse(TxtExpenseAmount.Text, out decimal amount) || !DpExpenseDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Проверьте правильность заполнения полей расходов (сумма должна быть числом)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dbHelper.UpdateExpense(editingExpenseId.Value, TxtExpenseCategory.Text, amount, DpExpenseDate.SelectedDate.Value, TxtExpenseDesc.Text);
            editingExpenseId = null;
            TxtExpenseCategory.Clear();
            TxtExpenseAmount.Clear();
            TxtExpenseDesc.Clear();
            DpExpenseDate.SelectedDate = null;
            LoadAllData();
        }

        // Удаление расхода
        private void BtnDeleteExpense_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int expenseId)
            {
                var result = MessageBox.Show("Удалить выбранную запись о расходе?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    dbHelper.DeleteExpense(expenseId);
                    if (editingExpenseId == expenseId) editingExpenseId = null;
                    LoadAllData();
                }
            }
        }
    }
}