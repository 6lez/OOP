using System.Text.Json;
using LapDistance.Data;
using LapDistance.Models;

namespace LapDistance.Services.Readers
{
    /// <summary>
    /// Реализация <see cref="IWorkoutReader"/> для JSON-файлов часов Suunto (ПР1).
    /// Десериализация – System.Text.Json, преобразование в сущности – <see cref="WorkoutMapper"/>.
    /// </summary>
    public class JsonReader : IWorkoutReader
    {
        public const string FormatName = "JSON";

        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            // В файлах встречаются числа в виде строк и запятые в конце – разрешаем их
            NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString,
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        public WorkoutData Read(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Не указан путь к файлу.", nameof(fileName));

            // 1. Чтение содержимого файла
            string json = File.ReadAllText(fileName);
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidWorkoutFileException("Файл пуст.");

            // 2. Десериализация JSON -> объекты модели (Models)
            SuuntoWorkoutFile? file;
            try
            {
                file = JsonSerializer.Deserialize<SuuntoWorkoutFile>(json, Options);
            }
            catch (JsonException ex)
            {
                throw new InvalidWorkoutFileException("Содержимое файла имеет некорректный формат JSON. " + ex.Message, ex);
            }

            // 3. Проверка, что это действительно файл тренировки Suunto
            if (file?.DeviceLog == null)
                throw new InvalidWorkoutFileException(
                    "Файл не содержит раздел \"DeviceLog\" – это не файл тренировки Suunto.");
            if (file.DeviceLog.Header == null)
                throw new InvalidWorkoutFileException(
                    "В файле отсутствует раздел \"Header\" с общей информацией о тренировке.");

            // 4. Модель JSON -> сущности БД (Workout + Lap)
            Workout workout = WorkoutMapper.FromJson(file, Path.GetFileName(fileName));
            return new WorkoutData(workout, workout.Laps, FormatName);
        }
    }
}
