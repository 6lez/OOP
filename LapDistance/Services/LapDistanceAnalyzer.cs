using LapDistance.Attributes;
using LapDistance.Data;

namespace LapDistance.Services
{
    /// <summary>Какие круги включать в анализ.</summary>
    public enum LapFilter
    {
        /// <summary>Ручные круги (Type = "Lap").</summary>
        Manual,
        /// <summary>Автокруги (Type = "Autolap").</summary>
        Auto,
        /// <summary>Все круги (Lap + Autolap).</summary>
        All
    }

    /// <summary>
    /// Строка таблицы анализа дистанции по кругам (вариант 9).
    /// Объекты этого класса отображаются в DataGridView через BindingSource;
    /// столбцы настраиваются автоматически по атрибутам (GridConfigurator.Configure&lt;LapDistanceRow&gt;).
    /// </summary>
    public class LapDistanceRow
    {
        /// <summary>Порядковый номер круга.</summary>
        [ColumnTitle("№ круга")]
        [ColumnWidth(60)]
        [ColumnFormat(ColumnAlign.Center)]
        public int Number { get; set; }

        /// <summary>Тип круга (ручной / автокруг).</summary>
        [ColumnTitle("Тип круга")]
        [ColumnWidth(85)]
        public string LapType { get; set; } = "";

        /// <summary>Время окончания круга.</summary>
        [ColumnTitle("Время окончания")]
        [ColumnWidth(95)]
        [ColumnFormat(ColumnAlign.Center)]
        public string EndTime { get; set; } = "";

        /// <summary>Продолжительность круга (мм:сс).</summary>
        [ColumnTitle("Длительность")]
        [ColumnWidth(85)]
        [ColumnFormat(ColumnAlign.Center)]
        public string DurationText { get; set; } = "";

        /// <summary>Дистанция круга, м.</summary>
        [ColumnTitle("Дистанция, м")]
        [ColumnWidth(95)]
        [ColumnFormat("N0")]
        public double Distance { get; set; }

        /// <summary>Отклонение дистанции круга от средней дистанции, м.</summary>
        [ColumnTitle("Отклонение от средней, м")]
        [ColumnWidth(110)]
        [ColumnFormat("+#,0;−#,0;0")]
        public double DeviationFromAverage { get; set; }

        /// <summary>Отклонение от средней дистанции, %.</summary>
        [ColumnTitle("Отклонение от средней, %")]
        [ColumnWidth(110)]
        [ColumnFormat("+0.0;−0.0;0.0")]
        public double DeviationFromAveragePercent { get; set; }

        /// <summary>Разница с предыдущим кругом, м (null для первого круга).</summary>
        [ColumnTitle("Разница с пред. кругом, м")]
        [ColumnWidth(110)]
        [ColumnFormat("+#,0;−#,0;0")]
        public double? DifferenceFromPrevious { get; set; }

        /// <summary>Доля круга в суммарной дистанции кругов, %.</summary>
        [ColumnTitle("Доля от общей дистанции, %")]
        [ColumnWidth(110)]
        [ColumnFormat("0.0")]
        public double ShareOfTotal { get; set; }

        /// <summary>Дистанция нарастающим итогом, м.</summary>
        [ColumnTitle("Нарастающим итогом, м")]
        [ColumnWidth(110)]
        [ColumnFormat("N0")]
        public double CumulativeDistance { get; set; }

        /// <summary>Средняя скорость на круге, км/ч (если есть).</summary>
        [ColumnTitle("Ср. скорость, км/ч")]
        [ColumnWidth(95)]
        [ColumnFormat("0.00")]
        public double? AverageSpeedKmh { get; set; }

        /// <summary>Примечание (самый длинный / короткий / неполный автокруг). Без ширины – растягивается.</summary>
        [ColumnTitle("Примечание")]
        public string Note { get; set; } = "";

        /// <summary>Служебные признаки для подсветки строк – в таблице не показываются.</summary>
        [ColumnVisible(false)]
        public bool IsLongest { get; set; }

        [ColumnVisible(false)]
        public bool IsShortest { get; set; }
    }

    /// <summary>Сводные показатели по кругам.</summary>
    public class LapDistanceSummary
    {
        public int Count { get; set; }
        public double TotalDistance { get; set; }
        public double AverageDistance { get; set; }
        public double MinDistance { get; set; }
        public int MinLapNumber { get; set; }
        public double MaxDistance { get; set; }
        public int MaxLapNumber { get; set; }
        /// <summary>Размах: разница между самым длинным и самым коротким кругом, м.</summary>
        public double Spread => MaxDistance - MinDistance;
        /// <summary>Размах в процентах от средней дистанции.</summary>
        public double SpreadPercent => AverageDistance > 0 ? Spread / AverageDistance * 100 : 0;
        /// <summary>Среднеквадратичное отклонение дистанции кругов, м.</summary>
        public double StdDeviation { get; set; }
    }

    /// <summary>Результат анализа.</summary>
    public class LapDistanceResult
    {
        public List<LapDistanceRow> Rows { get; } = new();
        public LapDistanceSummary? Summary { get; set; }
        public bool HasData => Rows.Count > 0;
    }

    /// <summary>
    /// Вариант 9. Анализ дистанции по кругам:
    /// сравнение пройденной дистанции по кругам, выявление различий между интервалами.
    /// Работает со списком кругов (Lap) – независимо от того, получены они
    /// из JSON-файла или прочитаны из базы данных.
    /// </summary>
    public static class LapDistanceAnalyzer
    {
        /// <summary>Отбирает круги по фильтру в порядке их окончания.</summary>
        public static List<Lap> FilterLaps(IEnumerable<Lap> laps, LapFilter filter)
        {
            IEnumerable<Lap> selected = filter switch
            {
                LapFilter.Manual => laps.Where(l => l.IsManualLap),
                LapFilter.Auto => laps.Where(l => l.IsAutoLap),
                _ => laps
            };

            return selected
                .OrderBy(l => l.EndTime ?? DateTime.MaxValue)
                .ThenBy(l => l.Number)
                .ToList();
        }

        public static bool HasManualLaps(IEnumerable<Lap> laps) => laps.Any(l => l.IsManualLap);

        public static bool HasAutoLaps(IEnumerable<Lap> laps) => laps.Any(l => l.IsAutoLap);

        /// <summary>Выполняет анализ дистанции по кругам.</summary>
        /// <param name="laps">Круги тренировки.</param>
        /// <param name="filter">Какие круги анализировать.</param>
        /// <param name="autoLapDistance">Настроенная дистанция автокруга, м (для пометки неполных).</param>
        public static LapDistanceResult Analyze(IEnumerable<Lap> laps, LapFilter filter, double? autoLapDistance)
        {
            var result = new LapDistanceResult();
            List<Lap> selected = FilterLaps(laps, filter);

            if (selected.Count == 0)
                return result;

            double total = selected.Sum(l => l.Distance);
            double average = total / selected.Count;
            double min = selected.Min(l => l.Distance);
            double max = selected.Max(l => l.Distance);
            double variance = selected.Average(l => Math.Pow(l.Distance - average, 2));

            double cumulative = 0;
            double? previous = null;
            int minLap = 0, maxLap = 0;

            for (int i = 0; i < selected.Count; i++)
            {
                Lap lap = selected[i];
                double distance = lap.Distance;
                cumulative += distance;

                var row = new LapDistanceRow
                {
                    Number = i + 1,
                    LapType = lap.IsAutoLap ? "Автокруг" : "Ручной",
                    EndTime = lap.EndTime?.ToString("HH:mm:ss") ?? "—",
                    DurationText = FormatDuration(lap.Duration),
                    Distance = distance,
                    DeviationFromAverage = distance - average,
                    DeviationFromAveragePercent = average > 0 ? (distance - average) / average * 100 : 0,
                    DifferenceFromPrevious = previous.HasValue ? distance - previous.Value : null,
                    ShareOfTotal = total > 0 ? distance / total * 100 : 0,
                    CumulativeDistance = cumulative,
                    AverageSpeedKmh = lap.AvgSpeed is double v ? v * 3.6 : null
                };

                var notes = new List<string>();
                // Отмечаем только первый круг с максимальной/минимальной дистанцией
                if (distance == max && maxLap == 0 && selected.Count > 1)
                {
                    row.IsLongest = true;
                    maxLap = row.Number;
                    notes.Add("самый длинный");
                }
                if (distance == min && minLap == 0 && selected.Count > 1)
                {
                    row.IsShortest = true;
                    minLap = row.Number;
                    notes.Add("самый короткий");
                }
                // Последний автокруг обычно короче заданной дистанции автокруга
                if (lap.IsAutoLap && autoLapDistance is > 0 && distance < autoLapDistance.Value * 0.98)
                    notes.Add($"неполный автокруг (из {autoLapDistance.Value:N0} м)");

                row.Note = string.Join(", ", notes);
                result.Rows.Add(row);
                previous = distance;
            }

            result.Summary = new LapDistanceSummary
            {
                Count = selected.Count,
                TotalDistance = total,
                AverageDistance = average,
                MinDistance = min,
                MinLapNumber = minLap == 0 ? 1 : minLap,
                MaxDistance = max,
                MaxLapNumber = maxLap == 0 ? 1 : maxLap,
                StdDeviation = Math.Sqrt(variance)
            };

            return result;
        }

        /// <summary>Форматирует длительность в секундах как ч:мм:сс или мм:сс.</summary>
        public static string FormatDuration(double? seconds)
        {
            if (seconds == null) return "—";
            var ts = TimeSpan.FromSeconds(seconds.Value);
            return ts.TotalHours >= 1
                ? $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}"
                : $"{ts.Minutes:D2}:{ts.Seconds:D2}";
        }
    }
}
