namespace LapDistance.Services.Readers
{
    /// <summary>
    /// Единый контракт чтения файла тренировки (ПР5).
    /// Каждый поддерживаемый формат (JSON Suunto, FIT Garmin, ...) – отдельный класс,
    /// реализующий этот интерфейс. Форма работает только с интерфейсом и не знает,
    /// какой именно формат читается.
    /// </summary>
    public interface IWorkoutReader
    {
        /// <summary>
        /// Читает файл тренировки и возвращает её в формате, общем для всего приложения:
        /// сущность <see cref="Data.Workout"/> и список кругов <see cref="Data.Lap"/>.
        /// </summary>
        /// <param name="fileName">Полный путь к файлу.</param>
        /// <exception cref="InvalidWorkoutFileException">Файл не является корректным файлом тренировки.</exception>
        /// <exception cref="IOException">Ошибка чтения файла.</exception>
        WorkoutData Read(string fileName);
    }
}
