using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LapDistance.Attributes;

namespace LapDistance.Data
{
    /// <summary>
    /// Сущность базы данных: тренировка (общая информация из Header JSON-файла).
    /// Таблица Workouts.
    ///
    /// Атрибуты [ColumnTitle], [ColumnWidth], [ColumnVisible], [ColumnFormat] описывают,
    /// как свойство должно отображаться в DataGridView; столбцы создаются автоматически
    /// (GridConfigurator.Configure&lt;Workout&gt;). Чтобы изменить заголовок или ширину
    /// столбца, достаточно поменять атрибут – код формы менять не нужно.
    /// Порядок столбцов = порядок объявления свойств.
    /// </summary>
    public class Workout
    {
        [Key]
        [ColumnTitle("Id")]
        [ColumnWidth(45)]
        [ColumnFormat(ColumnAlign.Center)]
        public int Id { get; set; }

        /// <summary>Дата и время начала (локальное время часов).</summary>
        [ColumnTitle("Дата и время")]
        [ColumnWidth(120)]
        [ColumnFormat("dd.MM.yyyy HH:mm", ColumnAlign.Center)]
        public DateTime StartTime { get; set; }

        /// <summary>Название вида активности.</summary>
        [MaxLength(100)]
        [ColumnTitle("Вид активности")]
        [ColumnWidth(150)]
        public string ActivityName { get; set; } = "";

        /// <summary>Продолжительность в виде ч:мм:сс (вычисляемое, для таблицы).</summary>
        [NotMapped]
        [ColumnTitle("Длительность")]
        [ColumnWidth(85)]
        [ColumnFormat(ColumnAlign.Center)]
        public string DurationText => TimeSpan.FromSeconds(Duration).ToString(@"h\:mm\:ss");

        /// <summary>Дистанция, м.</summary>
        [ColumnTitle("Дистанция, м")]
        [ColumnWidth(95)]
        [ColumnFormat("N0")]
        public double Distance { get; set; }

        /// <summary>Количество кругов (вычисляемое, для таблицы).</summary>
        [NotMapped]
        [ColumnTitle("Кругов")]
        [ColumnWidth(60)]
        [ColumnFormat(ColumnAlign.Center)]
        public int LapCount => Laps.Count;

        [ColumnTitle("Шагов")]
        [ColumnWidth(70)]
        [ColumnFormat("N0")]
        public int? StepCount { get; set; }

        /// <summary>Средний пульс, уд/мин.</summary>
        [ColumnTitle("Пульс ср.")]
        [ColumnWidth(70)]
        [ColumnFormat("0")]
        public double? AvgHeartRate { get; set; }

        /// <summary>Максимальный пульс, уд/мин.</summary>
        [ColumnTitle("Пульс макс.")]
        [ColumnWidth(75)]
        [ColumnFormat("0")]
        public double? MaxHeartRate { get; set; }

        /// <summary>Энергозатраты, Дж.</summary>
        [ColumnTitle("Энергия, Дж")]
        [ColumnWidth(95)]
        [ColumnFormat("N0")]
        public double? Energy { get; set; }

        /// <summary>Имя исходного JSON-файла. Без [ColumnWidth] – столбец растягивается на свободное место.</summary>
        [MaxLength(260)]
        [ColumnTitle("Файл")]
        public string FileName { get; set; } = "";

        // ---------- Свойства, которые в таблице не показываются ----------

        /// <summary>Код вида активности Suunto (3 – бег, 12 – ходьба, 34 – бадминтон ...).</summary>
        [ColumnVisible(false)]
        public int? ActivityType { get; set; }

        /// <summary>Когда тренировка была импортирована в базу.</summary>
        [ColumnVisible(false)]
        public DateTime ImportedAt { get; set; }

        /// <summary>Смещение часового пояса, например "+05:00".</summary>
        [MaxLength(6)]
        [ColumnVisible(false)]
        public string? UtcOffset { get; set; }

        /// <summary>Продолжительность, с (в таблице показывается DurationText).</summary>
        [ColumnVisible(false)]
        public double Duration { get; set; }

        /// <summary>Длительность пауз, с.</summary>
        [ColumnVisible(false)]
        public double? PauseDuration { get; set; }

        /// <summary>Набор высоты, м.</summary>
        [ColumnVisible(false)]
        public double? Ascent { get; set; }

        /// <summary>Сброс высоты, м.</summary>
        [ColumnVisible(false)]
        public double? Descent { get; set; }

        /// <summary>Средняя скорость, м/с.</summary>
        [ColumnVisible(false)]
        public double? AvgSpeed { get; set; }

        [MaxLength(100)]
        [ColumnVisible(false)]
        public string? DeviceName { get; set; }

        [MaxLength(50)]
        [ColumnVisible(false)]
        public string? DeviceSerial { get; set; }

        [MaxLength(50)]
        [ColumnVisible(false)]
        public string? DeviceSoftware { get; set; }

        /// <summary>Настроенная дистанция автокруга, м (нужна для пометки неполных автокругов).</summary>
        [ColumnVisible(false)]
        public double? AutoLapDistance { get; set; }

        /// <summary>Круги тренировки (данные индивидуального варианта 9).</summary>
        [ColumnVisible(false)]
        public List<Lap> Laps { get; set; } = new();

        /// <summary>Дистанция в километрах.</summary>
        [NotMapped]
        [ColumnVisible(false)]
        public double DistanceKm => Distance / 1000;

        /// <summary>Подпись для выпадающего списка сохранённых тренировок.</summary>
        [NotMapped]
        [ColumnVisible(false)]
        public string DisplayName =>
            $"{StartTime:dd.MM.yyyy HH:mm}  —  {ActivityName}, {Distance:N0} м, {Laps.Count} кругов  ({FileName})";
    }
}
