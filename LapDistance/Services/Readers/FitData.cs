using Dynastream.Fit;

namespace LapDistance.Services.Readers
{
    /// <summary>
    /// Накопитель сообщений FIT-файла. Garmin FIT SDK читает файл потоком и
    /// сообщает о каждом сообщении событием; обработчики этого класса просто
    /// складывают нужные сообщения в списки.
    /// </summary>
    public class FitData
    {
        /// <summary>Точки записи (каждую секунду: пульс, скорость, дистанция, координаты).</summary>
        public List<RecordMesg> Records { get; } = new();

        /// <summary>Сводка по тренировке (обычно одна сессия в файле).</summary>
        public List<SessionMesg> Sessions { get; } = new();

        /// <summary>Круги (lap) – ручные и автоматические.</summary>
        public List<LapMesg> Laps { get; } = new();

        /// <summary>Заголовок файла: производитель, серийный номер, время создания.</summary>
        public List<FileIdMesg> FileIds { get; } = new();

        /// <summary>Сведения об устройствах (часы, датчик пульса ...).</summary>
        public List<DeviceInfoMesg> DeviceInfos { get; } = new();

        /// <summary>Сообщение Activity содержит локальное время – из него определяется часовой пояс.</summary>
        public List<ActivityMesg> Activities { get; } = new();

        public void OnRecordMesg(object sender, MesgEventArgs e) => Records.Add((RecordMesg)e.mesg);

        public void OnSessionMesg(object sender, MesgEventArgs e) => Sessions.Add((SessionMesg)e.mesg);

        public void OnLapMesg(object sender, MesgEventArgs e) => Laps.Add((LapMesg)e.mesg);

        public void OnFileIdMesg(object sender, MesgEventArgs e) => FileIds.Add((FileIdMesg)e.mesg);

        public void OnDeviceInfoMesg(object sender, MesgEventArgs e) => DeviceInfos.Add((DeviceInfoMesg)e.mesg);

        public void OnActivityMesg(object sender, MesgEventArgs e) => Activities.Add((ActivityMesg)e.mesg);
    }
}
