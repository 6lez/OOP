namespace LapDistance.Attributes
{
    /// <summary>
    /// Пользовательский атрибут: отображать ли столбец для свойства.
    /// Пример: [ColumnVisible(false)] public int Id { get; set; }
    /// Свойство остаётся частью модели (и участвует в привязке данных),
    /// но столбец пользователю не показывается. По умолчанию столбец виден.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class ColumnVisibleAttribute : Attribute
    {
        /// <summary>true – показывать столбец, false – скрыть.</summary>
        public bool Value { get; set; }

        public ColumnVisibleAttribute(bool value)
        {
            Value = value;
        }
    }
}
