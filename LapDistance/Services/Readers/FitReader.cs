using System.Reflection;
using Dynastream.Fit;
using LapDistance.Data;
using DateTime = System.DateTime;   // в Dynastream.Fit есть собственный класс DateTime

namespace LapDistance.Services.Readers
{
    /// <summary>
    /// Реализация <see cref="IWorkoutReader"/> для файлов Garmin FIT (ПР5).
    /// Чтение – пакет NuGet Garmin.FIT.Sdk (Decode + MesgBroadcaster), затем
    /// сообщения Session / Lap / FileId / DeviceInfo / Activity преобразуются
    /// в те же сущности Workout и Lap, что и у JSON-файлов.
    /// </summary>
    public class FitReader : IWorkoutReader
    {
        public const string FormatName = "FIT";

        /// <summary>1 ккал = 4184 Дж (в сущности Workout энергия хранится в джоулях, как в JSON Suunto).</summary>
        private const double JoulesPerKcal = 4184;

        public WorkoutData Read(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Не указан путь к файлу.", nameof(fileName));

            FitData fit = ReadFitData(fileName);

            SessionMesg? session = fit.Sessions.FirstOrDefault();
            if (session == null)
                throw new InvalidWorkoutFileException("В FIT-файле отсутствует сообщение Session с информацией о тренировке.");

            // FIT хранит время в UTC; локальное смещение берём из сообщения Activity
            TimeSpan offset = GetUtcOffset(fit);

            Workout workout = MapWorkout(session, fit, fileName, offset);
            List<Lap> laps = MapLaps(fit.Laps, offset);

            if (workout.Distance <= 0 && fit.Records.Count > 0)
                workout.Distance = fit.Records.Max(r => r.GetDistance() ?? 0);

            // Дистанция автокруга – самая частая дистанция среди кругов, созданных по дистанции
            workout.AutoLapDistance = laps
                .Where(l => l.IsAutoLap)
                .GroupBy(l => Math.Round(l.Distance / 10) * 10)
                .OrderByDescending(g => g.Count())
                .Select(g => (double?)g.Key)
                .FirstOrDefault();

            return new WorkoutData(workout, laps, FormatName);
        }

        // ------------------------------------------------------------------
        //  Чтение файла средствами Garmin FIT SDK
        // ------------------------------------------------------------------

        private static FitData ReadFitData(string fileName)
        {
            var data = new FitData();

            var decode = new Decode();
            var broadcaster = new MesgBroadcaster();

            // Decode разбирает байты файла и генерирует события; MesgBroadcaster
            // превращает общее событие «сообщение» в типизированные (RecordMesgEvent и т.д.)
            decode.MesgEvent += broadcaster.OnMesg;
            decode.MesgDefinitionEvent += broadcaster.OnMesgDefinition;

            broadcaster.RecordMesgEvent += data.OnRecordMesg;
            broadcaster.SessionMesgEvent += data.OnSessionMesg;
            broadcaster.LapMesgEvent += data.OnLapMesg;
            broadcaster.FileIdMesgEvent += data.OnFileIdMesg;
            broadcaster.DeviceInfoMesgEvent += data.OnDeviceInfoMesg;
            broadcaster.ActivityMesgEvent += data.OnActivityMesg;

            using var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);

            if (stream.Length == 0)
                throw new InvalidWorkoutFileException("Файл пуст.");

            if (!decode.IsFIT(stream))
                throw new InvalidWorkoutFileException("Файл не является FIT-файлом: отсутствует заголовок «.FIT».");
            stream.Position = 0;

            try
            {
                if (!decode.Read(stream))
                    throw new InvalidWorkoutFileException("FIT-файл повреждён: не удалось прочитать его до конца.");
            }
            catch (FitException ex)
            {
                throw new InvalidWorkoutFileException("Ошибка разбора FIT-файла: " + ex.Message, ex);
            }

            return data;
        }

        // ------------------------------------------------------------------
        //  Session + служебные сообщения -> Workout
        // ------------------------------------------------------------------

        private static Workout MapWorkout(SessionMesg session, FitData fit, string fileName, TimeSpan offset)
        {
            Sport? sport = session.GetSport();
            SubSport? subSport = session.GetSubSport();

            float? elapsed = session.GetTotalElapsedTime();   // всё время, включая паузы
            float? timer = session.GetTotalTimerTime();       // «чистое» время без пауз
            double duration = timer ?? elapsed ?? 0;
            double? pause = elapsed.HasValue && timer.HasValue && elapsed.Value - timer.Value > 0.5
                ? elapsed.Value - timer.Value
                : null;

            double distance = session.GetTotalDistance() ?? 0;
            double? avgSpeed = session.GetEnhancedAvgSpeed() ?? session.GetAvgSpeed();
            if (avgSpeed is null && distance > 0 && duration > 0)
                avgSpeed = distance / duration;

            // Шаги: в FIT total_strides – число шаговых циклов (два шага = один цикл)
            uint? strides = session.GetTotalStrides() ?? session.GetTotalCycles();
            int? steps = strides.HasValue && IsStepSport(sport) ? (int)(strides.Value * 2) : null;

            FileIdMesg? fileId = fit.FileIds.FirstOrDefault();
            DeviceInfoMesg? device = fit.DeviceInfos.FirstOrDefault(d => d.GetDeviceIndex() == 0)
                                     ?? fit.DeviceInfos.FirstOrDefault();

            return new Workout
            {
                FileName = Path.GetFileName(fileName),
                ImportedAt = DateTime.Now,
                ActivityType = ToSuuntoActivityCode(sport, subSport),
                ActivityName = DescribeSport(sport, subSport, session.GetSportProfileNameAsString()),
                StartTime = ToLocal(session.GetStartTime(), offset) ?? DateTime.MinValue,
                UtcOffset = FormatOffset(offset),
                Duration = duration,
                PauseDuration = pause,
                Distance = distance,
                Energy = session.GetTotalCalories() is ushort kcal ? kcal * JoulesPerKcal : null,
                StepCount = steps,
                Ascent = session.GetTotalAscent(),
                Descent = session.GetTotalDescent(),
                AvgHeartRate = session.GetAvgHeartRate(),
                MaxHeartRate = session.GetMaxHeartRate(),
                AvgSpeed = avgSpeed,
                DeviceName = GetDeviceName(fileId, device),
                DeviceSerial = (device?.GetSerialNumber() ?? fileId?.GetSerialNumber())?.ToString(),
                DeviceSoftware = device?.GetSoftwareVersion() is float sw ? sw.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : null
            };
        }

        // ------------------------------------------------------------------
        //  LapMesg -> Lap
        // ------------------------------------------------------------------

        private static List<Lap> MapLaps(List<LapMesg> fitLaps, TimeSpan offset)
        {
            // Круг, завершённый остановкой тренировки (SessionEnd), считаем автокругом,
            // если все остальные круги – автоматические (по дистанции): это «неполный» автокруг
            bool allOthersAuto = fitLaps.Count > 1 &&
                fitLaps.Where(l => l.GetLapTrigger() != LapTrigger.SessionEnd)
                       .All(l => l.GetLapTrigger() == LapTrigger.Distance);

            var laps = new List<Lap>();
            int number = 1;

            foreach (LapMesg lap in fitLaps
                         .OrderBy(l => l.GetStartTime()?.GetDateTime() ?? DateTime.MaxValue)
                         .ThenBy(l => l.GetMessageIndex() ?? ushort.MaxValue))
            {
                double distance = lap.GetTotalDistance() ?? 0;
                if (distance <= 0)
                    continue;   // круги без дистанции (например, бадминтон) для варианта 9 не нужны

                LapTrigger? trigger = lap.GetLapTrigger();
                bool isAuto = trigger == LapTrigger.Distance ||
                              (trigger == LapTrigger.SessionEnd && allOthersAuto);

                laps.Add(new Lap
                {
                    Number = number++,
                    LapType = isAuto ? Lap.TypeAuto : Lap.TypeManual,
                    EndTime = ToLocal(lap.GetTimestamp(), offset),
                    Duration = lap.GetTotalTimerTime() ?? lap.GetTotalElapsedTime(),
                    Distance = distance,
                    AvgSpeed = lap.GetEnhancedAvgSpeed() ?? lap.GetAvgSpeed(),
                    AvgHeartRate = lap.GetAvgHeartRate()
                });
            }

            return laps;
        }

        // ------------------------------------------------------------------
        //  Вспомогательные методы
        // ------------------------------------------------------------------

        /// <summary>Смещение местного времени: разница между local_timestamp и timestamp сообщения Activity.</summary>
        private static TimeSpan GetUtcOffset(FitData fit)
        {
            ActivityMesg? activity = fit.Activities.FirstOrDefault(a => a.GetLocalTimestamp().HasValue);
            if (activity?.GetLocalTimestamp() is uint local && activity.GetTimestamp() is { } utc)
            {
                DateTime localTime = new Dynastream.Fit.DateTime(local).GetDateTime();
                TimeSpan diff = localTime - utc.GetDateTime();
                // округляем до 15 минут – FIT хранит время с точностью до секунды
                return TimeSpan.FromMinutes(Math.Round(diff.TotalMinutes / 15) * 15);
            }

            // В файле нет сведений о часовом поясе – используем пояс компьютера
            return TimeZoneInfo.Local.GetUtcOffset(DateTime.Now);
        }

        private static DateTime? ToLocal(Dynastream.Fit.DateTime? fitTime, TimeSpan offset)
        {
            if (fitTime == null) return null;
            DateTime utc = fitTime.GetDateTime();
            if (utc.Year < 2000) return null;   // «пустое» значение
            return DateTime.SpecifyKind(utc + offset, DateTimeKind.Unspecified);
        }

        private static string FormatOffset(TimeSpan offset)
        {
            string sign = offset < TimeSpan.Zero ? "-" : "+";
            offset = offset.Duration();
            return $"{sign}{offset.Hours:D2}:{offset.Minutes:D2}";
        }

        private static bool IsStepSport(Sport? sport) =>
            sport is Sport.Running or Sport.Walking or Sport.Hiking or Sport.Training or Sport.Generic
                  or Sport.Racket or Sport.Tennis or Sport.Basketball or Sport.Soccer;

        /// <summary>Русские названия видов спорта FIT (остальные выводятся по имени перечисления).</summary>
        private static readonly Dictionary<Sport, string> SportNames = new()
        {
            { Sport.Generic, "Тренировка" },
            { Sport.Running, "Бег" },
            { Sport.Cycling, "Велоспорт" },
            { Sport.Swimming, "Плавание" },
            { Sport.Walking, "Ходьба" },
            { Sport.Hiking, "Поход" },
            { Sport.Training, "Силовая тренировка" },
            { Sport.Tennis, "Теннис" },
            { Sport.Racket, "Ракеточный спорт" },
            { Sport.Basketball, "Баскетбол" },
            { Sport.Soccer, "Футбол" },
            { Sport.CrossCountrySkiing, "Беговые лыжи" },
            { Sport.AlpineSkiing, "Горные лыжи" },
            { Sport.Snowboarding, "Сноуборд" },
            { Sport.Rowing, "Гребля" },
            { Sport.Multisport, "Мультиспорт" },
            { Sport.Sailing, "Парусный спорт" },
            { Sport.Kayaking, "Каякинг" },
            { Sport.InlineSkating, "Ролики" },
            { Sport.IceSkating, "Коньки" },
            { Sport.Hiit, "Интервальная тренировка" },
        };

        private static readonly Dictionary<SubSport, string> SubSportNames = new()
        {
            { SubSport.Badminton, "Бадминтон" },
            { SubSport.Squash, "Сквош" },
            { SubSport.Pickleball, "Пиклбол" },
            { SubSport.Treadmill, "Беговая дорожка" },
            { SubSport.Trail, "Трейл" },
            { SubSport.Track, "Стадион" },
            { SubSport.IndoorCycling, "Велотренажёр" },
        };

        private static string DescribeSport(Sport? sport, SubSport? subSport, string? profileName)
        {
            string name;
            if (subSport.HasValue && SubSportNames.TryGetValue(subSport.Value, out string? sub))
                name = sub;                                        // Racket/Badminton -> «Бадминтон»
            else if (sport.HasValue && SportNames.TryGetValue(sport.Value, out string? known))
                name = known;
            else if (sport.HasValue)
                name = sport.Value.ToString();                     // имя перечисления FIT
            else
                name = "Не указан";

            profileName = profileName?.Trim();
            if (!string.IsNullOrEmpty(profileName) &&
                !string.Equals(profileName, name, StringComparison.OrdinalIgnoreCase))
                name += $" ({profileName})";

            return name;
        }

        /// <summary>
        /// Код вида активности в терминах Suunto (Header.ActivityType в JSON), чтобы фильтры ПР3
        /// («Бег: ActivityType == 3») одинаково работали для тренировок из JSON и FIT.
        /// </summary>
        private static int? ToSuuntoActivityCode(Sport? sport, SubSport? subSport)
        {
            if (subSport == SubSport.Badminton) return 34;
            return sport switch
            {
                Sport.Running => 3,
                Sport.Cycling => 4,
                Sport.InlineSkating => 6,
                Sport.Hiking => 9,
                Sport.Sailing => 10,
                Sport.Kayaking => 11,
                Sport.Walking => 12,
                Sport.CrossCountrySkiing => 15,
                Sport.AlpineSkiing => 16,
                Sport.Snowboarding => 17,
                Sport.Swimming => 18,
                Sport.Multisport => 1,
                _ => null
            };
        }

        private static string? GetDeviceName(FileIdMesg? fileId, DeviceInfoMesg? device)
        {
            string? product = device?.GetProductNameAsString();
            if (string.IsNullOrWhiteSpace(product))
                product = fileId?.GetProductNameAsString();

            string? manufacturer = ManufacturerName(device?.GetManufacturer() ?? fileId?.GetManufacturer());

            if (!string.IsNullOrWhiteSpace(product))
                return manufacturer != null && !product.StartsWith(manufacturer, StringComparison.OrdinalIgnoreCase)
                    ? $"{manufacturer} {product.Trim()}"
                    : product.Trim();

            ushort? productId = device?.GetProduct() ?? fileId?.GetProduct();
            if (manufacturer != null)
                return productId.HasValue ? $"{manufacturer} (модель {productId})" : manufacturer;

            return null;
        }

        /// <summary>
        /// Название производителя по коду: класс Dynastream.Fit.Manufacturer содержит константы
        /// (Garmin = 1, Suunto = 23, ...) – находим имя константы через Reflection (ПР4).
        /// </summary>
        private static string? ManufacturerName(ushort? code)
        {
            if (code == null) return null;
            FieldInfo? field = typeof(Manufacturer)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .FirstOrDefault(f => f.FieldType == typeof(ushort) && (ushort)f.GetValue(null)! == code.Value);
            return field?.Name ?? $"Производитель #{code}";
        }
    }
}
