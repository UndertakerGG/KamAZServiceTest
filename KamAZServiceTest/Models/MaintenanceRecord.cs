
namespace KamAZServiceTest.Models
{
    public class MaintenanceRecord
    {
        // Уникальный номер записи
        public int Id { get; set; }

        // Модель автомобиля
        public string CarModel { get; set; } = string.Empty;

        // Государственный регистрационный номер
        public string RegistrationNumber { get; set; } = string.Empty;

        // Пробег автомобиля
        public int Mileage { get; set; }

        // Описание выполненных работ
        public string WorkDescription { get; set; } = string.Empty;

        // Дата технического обслуживания
        public DateTime ServiceDate { get; set; } = DateTime.Today;
    }
}
