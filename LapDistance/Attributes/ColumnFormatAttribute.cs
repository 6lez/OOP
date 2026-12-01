namespace LapDistance.Attributes
{
    /// <summary>Выравнивание содержимого столбца.</summary>
    public enum ColumnAlign
    {
        Left,
        Center,
        Right
    }

    /// <summary>
    /// Дополнительный (сверх задания) атрибут: формат значения и выравнивание столбца.
    /// Пример: [ColumnFormat("N0", ColumnAlign.Right)] public double Distance { get; set; }
    /// Строка формата передаётся в DataGridViewCellStyle.Format (как в ToString()).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class ColumnFormatAttribute : Attribute
    {
        /// <summary>Строка формата ("N0", "0.00", "dd.MM.yyyy HH:mm", ...). null – формат по умолчанию.</summary>
        public string? Format { get; set; }

        /// <summary>Выравнивание содержимого ячеек.</summary>
        public ColumnAlign Alignment { get; set; }

        public ColumnFormatAttribute(string? format, ColumnAlign alignment = ColumnAlign.Right)
        {
            Format = format;
            Alignment = alignment;
        }

        public ColumnFormatAttribute(ColumnAlign alignment)
        {
            Format = null;
            Alignment = alignment;
        }
    }
}
