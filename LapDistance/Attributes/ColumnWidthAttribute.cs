namespace LapDistance.Attributes
{
    /// <summary>
    /// Пользовательский атрибут: ширина столбца DataGridView в пикселях.
    /// Пример: [ColumnWidth(120)] public double Distance { get; set; }
    /// Если атрибут не задан, столбец растягивается на свободное место (Fill).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class ColumnWidthAttribute : Attribute
    {
        /// <summary>Ширина столбца, px.</summary>
        public int Value { get; set; }

        public ColumnWidthAttribute(int value)
        {
            Value = value;
        }
    }
}
