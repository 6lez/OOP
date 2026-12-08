namespace LapDistance.Services.Readers
{
    /// <summary>
    /// Исключение, означающее, что файл прочитан, но его содержимое
    /// не является корректным файлом тренировки (любого поддерживаемого формата).
    /// </summary>
    public class InvalidWorkoutFileException : Exception
    {
        public InvalidWorkoutFileException(string message) : base(message) { }
        public InvalidWorkoutFileException(string message, Exception inner) : base(message, inner) { }
    }
}
