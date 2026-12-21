
using System.IO;
using System.Text.Json;
using KamAZServiceTest.Models;

namespace KamAZServiceTest.Services
{
    public class JsonDataService
    {
        private readonly string folderPath;
        private readonly string filePath;

        public JsonDataService()
        {
            // Папка для хранения данных
            folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            // JSON-файл
            filePath = Path.Combine(
                folderPath,
                "maintenance.json"
            );
        }

        // Загрузка записей из JSON
        public List<MaintenanceRecord> Load()
        {
            if (!File.Exists(filePath))
            {
                return new List<MaintenanceRecord>();
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<MaintenanceRecord>>(json)
                   ?? new List<MaintenanceRecord>();
        }

        // Сохранение записей в JSON
        public void Save(List<MaintenanceRecord> records)
        {
            Directory.CreateDirectory(folderPath);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(records, options);

            File.WriteAllText(filePath, json);
        }
    }
}
