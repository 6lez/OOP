using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LapDistance.Attributes;

namespace LapDistance.Data
{
    /// <summary>
    /// Сущность базы данных: круг тренировки (окно Windows типа Lap / Autolap).
    /// Таблица Laps. Хранит данные, необходимые для варианта 9 (дистанция по кругам).
    /// Отображение в DataGridView задаётся атрибутами (см. Workout).
    /// </summary>
    public class Lap
    {
        public const string TypeManual = "Lap";
        public const string TypeAuto = "Autolap";

        [Key]
        [ColumnTitle("Id")]
        [ColumnWidth(45)]
        [ColumnFormat(ColumnAlign.Center)]
        public int Id { get; set; }

        /// <summary>Внешний ключ на тренировку.</summary>
        [ColumnTitle("Id трен.")]
        [ColumnWidth(60)]
        [ColumnFormat(ColumnAlign.Center)]
        public int WorkoutId { get; set; }

        /// <summary>Название тренировки, к которой относится круг (если она загружена).</summary>
        [NotMapped]
        [ColumnTitle("Тренировка")]
        [ColumnWidth(170)]
        public string WorkoutName => Workout == null ? $"#{WorkoutId}" : $"{Workout.StartTime:dd.MM.yyyy} {Workout.ActivityName}";

        /// <summary>Порядковый номер круга в тренировке (по времени окончания).</summary>
        [ColumnTitle("№")]
        [ColumnWidth(45)]
        [ColumnFormat(ColumnAlign.Center)]
        public int Number { get; set; }

        /// <summary>Тип круга: "Lap" (ручной) или "Autolap" (автокруг).</summary>
        [MaxLength(20)]
        [ColumnTitle("Тип")]
        [ColumnWidth(70)]
        public string LapType { get; set; } = TypeManual;

        /// <summary>Время окончания круга (локальное время часов).</summary>
        [ColumnTitle("Окончание")]
        [ColumnWidth(130)]
        [ColumnFormat("dd.MM.yyyy HH:mm:ss", ColumnAlign.Center)]
        public DateTime? EndTime { get; set; }

        /// <summary>Продолжительность круга, с.</summary>
        [ColumnTitle("Длительность, с")]
        [ColumnWidth(100)]
        [ColumnFormat("0.0")]
        public double? Duration { get; set; }

        /// <summary>Дистанция круга, м — основной показатель варианта 9.</summary>
        [ColumnTitle("Дистанция, м")]
        [ColumnWidth(95)]
        [ColumnFormat("N0")]
        public double Distance { get; set; }

        /// <summary>Средняя скорость, км/ч (вычисляемое, для таблицы).</summary>
        [NotMapped]
        [ColumnTitle("Скорость, км/ч")]
        [ColumnWidth(100)]
        [ColumnFormat("0.00")]
        public double? AvgSpeedKmh => AvgSpeed * 3.6;

        /// <summary>Средний пульс на круге, уд/мин. Без [ColumnWidth] – растягивается.</summary>
        [ColumnTitle("Пульс ср., уд/мин")]
        [ColumnFormat("0")]
        public double? AvgHeartRate { get; set; }

        // ---------- Свойства, которые в таблице не показываются ----------

        /// <summary>Средняя скорость на круге, м/с (в таблице показывается AvgSpeedKmh).</summary>
        [ColumnVisible(false)]
        public double? AvgSpeed { get; set; }

        /// <summary>Навигационное свойство на тренировку.</summary>
        [ColumnVisible(false)]
        public Workout? Workout { get; set; }

        [NotMapped]
        [ColumnVisible(false)]
        public bool IsAutoLap => string.Equals(LapType, TypeAuto, StringComparison.OrdinalIgnoreCase);

        [NotMapped]
        [ColumnVisible(false)]
        public bool IsManualLap => !IsAutoLap;
    }
}
