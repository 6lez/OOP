using System.Reflection;

namespace LapDistance.Attributes
{
    /// <summary>
    /// Метаданные одного столбца, прочитанные с помощью Reflection
    /// из свойства модели и его атрибутов.
    /// Схема: Модель → Атрибуты → Reflection → PropertyInfo → Метаданные свойства.
    /// </summary>
    public sealed class ColumnMetadata
    {
        /// <summary>Свойство модели (PropertyInfo), из которого получены метаданные.</summary>
        public PropertyInfo Property { get; }

        /// <summary>Имя свойства – используется как DataPropertyName столбца.</summary>
        public string PropertyName => Property.Name;

        /// <summary>Заголовок столбца: из [ColumnTitle] или имя свойства, если атрибута нет.</summary>
        public string Title { get; }

        /// <summary>Ширина из [ColumnWidth] или null, если не задана.</summary>
        public int? Width { get; }

        /// <summary>Видимость из [ColumnVisible]; по умолчанию true.</summary>
        public bool Visible { get; }

        /// <summary>Строка формата из [ColumnFormat] или null.</summary>
        public string? Format { get; }

        /// <summary>Выравнивание из [ColumnFormat]; по умолчанию – слева.</summary>
        public ColumnAlign Alignment { get; }

        /// <summary>Какие атрибуты реально заданы (для отладочного вывода / демонстрации).</summary>
        public string AttributesSummary { get; }

        private ColumnMetadata(PropertyInfo property)
        {
            Property = property;

            // Чтение пользовательских атрибутов свойства
            ColumnTitleAttribute? title = property.GetCustomAttribute<ColumnTitleAttribute>();
            ColumnWidthAttribute? width = property.GetCustomAttribute<ColumnWidthAttribute>();
            ColumnVisibleAttribute? visible = property.GetCustomAttribute<ColumnVisibleAttribute>();
            ColumnFormatAttribute? format = property.GetCustomAttribute<ColumnFormatAttribute>();

            Title = title?.Value ?? property.Name;   // нет атрибута – имя свойства
            Width = width?.Value;
            Visible = visible?.Value ?? true;        // нет атрибута – столбец виден
            Format = format?.Format;
            Alignment = format?.Alignment ?? ColumnAlign.Left;

            var parts = new List<string>();
            if (title != null) parts.Add($"[ColumnTitle(\"{title.Value}\")]");
            if (width != null) parts.Add($"[ColumnWidth({width.Value})]");
            if (visible != null) parts.Add($"[ColumnVisible({visible.Value.ToString().ToLower()})]");
            if (format != null) parts.Add($"[ColumnFormat({(format.Format == null ? "" : $"\"{format.Format}\", ")}{format.Alignment})]");
            AttributesSummary = parts.Count == 0 ? "(атрибутов нет)" : string.Join(" ", parts);
        }

        /// <summary>
        /// Получает метаданные всех открытых свойств типа T в порядке их объявления.
        /// </summary>
        public static List<ColumnMetadata> Read<T>() => Read(typeof(T));

        /// <summary>Получает метаданные всех открытых свойств указанного типа.</summary>
        public static List<ColumnMetadata> Read(Type type)
        {
            // Reflection: все открытые экземплярные свойства типа
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            return properties
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)   // без индексаторов
                .OrderBy(p => p.MetadataToken)                                  // порядок объявления в классе
                .Select(p => new ColumnMetadata(p))
                .ToList();
        }
    }
}
