namespace LapDistance.Attributes
{
    /// <summary>
    /// Пользовательский атрибут: заголовок столбца DataGridView для свойства модели.
    /// Пример: [ColumnTitle("Дистанция, м")] public double Distance { get; set; }
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class ColumnTitleAttribute : Attribute
    {
        /// <summary>Текст заголовка столбца.</summary>
        public string Value { get; set; }

        public ColumnTitleAttribute(string value)
        {
            Value = value;
        }
    }
}
