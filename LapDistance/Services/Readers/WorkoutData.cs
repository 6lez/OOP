using LapDistance.Data;

namespace LapDistance.Services.Readers
{
    /// <summary>
    /// Результат чтения файла тренировки любого формата:
    /// одна тренировка и список её кругов (интервалов).
    /// Именно этот тип возвращает <see cref="IWorkoutReader.Read"/>.
    /// </summary>
    public class WorkoutData
    {
        /// <summary>Общая информация о тренировке (сущность БД).</summary>
        public Workout Workout { get; }

        /// <summary>Круги тренировки (сущности БД). Тот же список, что и <c>Workout.Laps</c>.</summary>
        public List<Lap> Laps { get; }

        /// <summary>Название формата, из которого прочитаны данные («JSON», «FIT») – для сообщений на форме.</summary>
        public string Format { get; }

        public WorkoutData(Workout workout, IEnumerable<Lap> laps, string format)
        {
            Workout = workout ?? throw new ArgumentNullException(nameof(workout));
            Format = format;

            // Круги связываются с тренировкой через навигационное свойство EF Core:
            // при сохранении Service<Workout>.Add(workout) они попадут в таблицу Laps автоматически.
            Workout.Laps = laps.ToList();
            Laps = Workout.Laps;
        }
    }
}
