namespace LapDistance.Services.Readers
{
    /// <summary>
    /// Фабрика читателей файлов тренировок (ПР5): по расширению файла выбирает
    /// реализацию <see cref="IWorkoutReader"/>. Это единственное место в приложении,
    /// где известно, какие форматы поддерживаются; форма работает только с интерфейсом.
    /// Чтобы добавить новый формат (например, CSV), достаточно написать класс
    /// CsvReader : IWorkoutReader и добавить одну строку в switch.
    /// </summary>
    public class WorkoutReaderFactory
    {
        /// <summary>Расширения, которые умеет читать приложение.</summary>
        public IReadOnlyList<string> SupportedExtensions { get; } = new[] { ".json", ".fit" };

        /// <summary>Строка фильтра для OpenFileDialog, построенная по списку поддерживаемых форматов.</summary>
        public string FileDialogFilter =>
            "Все файлы тренировок (*.json;*.fit)|*.json;*.fit|" +
            "Suunto JSON (*.json)|*.json|" +
            "Garmin FIT (*.fit)|*.fit|" +
            "Все файлы (*.*)|*.*";

        /// <summary>Создаёт читатель, подходящий для файла.</summary>
        /// <exception cref="NotSupportedException">Расширение файла не поддерживается.</exception>
        public IWorkoutReader Create(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLowerInvariant();

            return extension switch
            {
                ".json" => new JsonReader(),
                ".fit" => new FitReader(),

                _ => throw new NotSupportedException(
                    $"Формат файла «{extension}» не поддерживается. " +
                    $"Поддерживаемые форматы: {string.Join(", ", SupportedExtensions)}.")
            };
        }

        /// <summary>Поддерживается ли файл (без создания читателя).</summary>
        public bool IsSupported(string fileName) =>
            SupportedExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant());
    }
}
