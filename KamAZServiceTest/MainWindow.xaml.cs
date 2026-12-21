
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using KamAZServiceTest.Models;
using KamAZServiceTest.Services;

namespace KamAZServiceTest
{
    public partial class MainWindow : Window
    {
        private readonly JsonDataService dataService;
        private readonly ObservableCollection<MaintenanceRecord> records;

        public MainWindow()
        {
            InitializeComponent();

            dataService = new JsonDataService();

            records = new ObservableCollection<MaintenanceRecord>(
                dataService.Load()
            );

            MaintenanceDataGrid.ItemsSource = records;

            ServiceDatePicker.SelectedDate = DateTime.Today;
        }

        // Добавление новой записи
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            int mileage = int.Parse(MileageTextBox.Text);

            int nextId = records.Count == 0
                ? 1
                : records.Max(r => r.Id) + 1;

            MaintenanceRecord record = new MaintenanceRecord
            {
                Id = nextId,
                CarModel = CarModelTextBox.Text.Trim(),
                RegistrationNumber = RegistrationNumberTextBox.Text.Trim(),
                Mileage = mileage,
                WorkDescription = WorkDescriptionTextBox.Text.Trim(),
                ServiceDate = ServiceDatePicker.SelectedDate.Value
            };

            records.Add(record);

            SaveData();

            ClearFields();

            MessageBox.Show(
                "Запись успешно добавлена!",
                "Успешно",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        // Загрузка выбранной записи в поля
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MaintenanceDataGrid.SelectedItem is not MaintenanceRecord record)
            {
                MessageBox.Show("Выберите запись для редактирования.");
                return;
            }

            CarModelTextBox.Text = record.CarModel;
            RegistrationNumberTextBox.Text = record.RegistrationNumber;
            MileageTextBox.Text = record.Mileage.ToString();
            WorkDescriptionTextBox.Text = record.WorkDescription;
            ServiceDatePicker.SelectedDate = record.ServiceDate;
        }

        // Сохранение изменений
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (MaintenanceDataGrid.SelectedItem is not MaintenanceRecord record)
            {
                MessageBox.Show("Выберите запись для изменения.");
                return;
            }

            if (!ValidateInput())
                return;

            record.CarModel = CarModelTextBox.Text.Trim();
            record.RegistrationNumber = RegistrationNumberTextBox.Text.Trim();
            record.Mileage = int.Parse(MileageTextBox.Text);
            record.WorkDescription = WorkDescriptionTextBox.Text.Trim();
            record.ServiceDate = ServiceDatePicker.SelectedDate.Value;

            MaintenanceDataGrid.Items.Refresh();

            SaveData();

            ClearFields();

            MessageBox.Show(
                "Изменения успешно сохранены!",
                "Успешно",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        // Удаление записи
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MaintenanceDataGrid.SelectedItem is not MaintenanceRecord record)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                records.Remove(record);

                SaveData();

                ClearFields();
            }
        }

        // Проверка введённых данных
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(CarModelTextBox.Text))
            {
                MessageBox.Show("Введите модель автомобиля.");
                CarModelTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(RegistrationNumberTextBox.Text))
            {
                MessageBox.Show("Введите государственный номер.");
                RegistrationNumberTextBox.Focus();
                return false;
            }

            if (!int.TryParse(MileageTextBox.Text, out int mileage)
                || mileage < 0)
            {
                MessageBox.Show("Введите корректный пробег (целое неотрицательное число).");
                MileageTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(WorkDescriptionTextBox.Text))
            {
                MessageBox.Show("Укажите выполненные работы.");
                WorkDescriptionTextBox.Focus();
                return false;
            }

            if (ServiceDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату обслуживания.");
                return false;
            }

            if (ServiceDatePicker.SelectedDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Дата обслуживания не может быть в будущем.");
                return false;
            }

            return true;
        }

        // Сохранение данных
        private void SaveData()
        {
            try
            {
                dataService.Save(records.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения данных: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        // Очистка полей
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            CarModelTextBox.Clear();
            RegistrationNumberTextBox.Clear();
            MileageTextBox.Clear();
            WorkDescriptionTextBox.Clear();
            ServiceDatePicker.SelectedDate = DateTime.Today;

            MaintenanceDataGrid.SelectedItem = null;
        }
    }
}
