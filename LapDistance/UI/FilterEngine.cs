using System.Collections;
using System.Globalization;
using System.Reflection;

namespace LapDistance.UI
{
    /// <summary>
    /// Логика фильтра «как в Excel», не зависящая от элементов управления:
    /// чтение значений свойств через Reflection, их форматирование в текст
    /// (так же, как показывает DataGridView), отбор и сортировка строк.
    /// Выделена отдельно, чтобы её можно было проверять без формы.
    /// </summary>
    public class FilterEngine
    {
        /// <summary>Подпись для пустых значений (null) в списке значений фильтра.</summary>
        public const string EmptyText = "(Пусто)";

        private readonly Dictionary<string, PropertyInfo?> _properties = new();
        private readonly Dictionary<string, string?> _formats = new();

        /// <summary>Тип элементов текущего списка.</summary>
        public Type? ItemType { get; private set; }

        /// <summary>Полный (неотфильтрованный) список строк.</summary>
        public IList All { get; private set; } = Array.Empty<object>();

        /// <summary>Активные фильтры: имя свойства → множество разрешённых значений (в текстовом виде).</summary>
        public Dictionary<string, HashSet<string>> Filters { get; } = new();

        /// <summary>Свойство, по которому выполняется сортировка (null – без сортировки).</summary>
        public string? SortProperty { get; set; }

        public bool SortDescending { get; set; }

        public bool IsFiltered => Filters.Count > 0;

        /// <summary>Задаёт новый список. Фильтры и сортировка сбрасываются при смене типа элементов или по запросу.</summary>
        public void SetItems(IList? items, bool keepState)
        {
            All = items ?? Array.Empty<object>();
            Type? type = ResolveItemType(All);

            if (!keepState || type != ItemType)
            {
                Filters.Clear();
                SortProperty = null;
                SortDescending = false;
            }

            if (type != ItemType)
                _properties.Clear();
            ItemType = type;
        }

        /// <summary>Строка формата для свойства (из DefaultCellStyle.Format соответствующего столбца).</summary>
        public void SetFormat(string property, string? format) => _formats[property] = format;

        /// <summary>Значение свойства объекта (Reflection: PropertyInfo.GetValue).</summary>
        public object? GetValue(object item, string property)
        {
            if (ItemType == null) return null;
            if (!_properties.TryGetValue(property, out PropertyInfo? info))
            {
                info = ItemType.GetProperty(property, BindingFlags.Public | BindingFlags.Instance);
                _properties[property] = info;
            }
            return info?.GetValue(item);
        }

        /// <summary>Текстовый ключ значения – то, что пользователь видит в ячейке и в списке фильтра.</summary>
        public string KeyOf(object item, string property)
        {
            _formats.TryGetValue(property, out string? format);
            return Format(GetValue(item, property), format);
        }

        /// <summary>Форматирует значение так же, как DataGridView с заданным форматом столбца.</summary>
        public static string Format(object? value, string? format)
        {
            if (value == null || value is DBNull) return EmptyText;
            if (value is string s) return s.Length == 0 ? EmptyText : s;
            if (value is bool b) return b ? "Да" : "Нет";

            if (!string.IsNullOrEmpty(format) && value is IFormattable formattable)
            {
                try { return formattable.ToString(format, CultureInfo.CurrentCulture); }
                catch (FormatException) { /* формат не подходит к типу – выводим как есть */ }
            }

            return Convert.ToString(value, CultureInfo.CurrentCulture) is { Length: > 0 } text ? text : EmptyText;
        }

        /// <summary>
        /// Различные значения свойства среди строк, прошедших фильтры ВСЕХ ОСТАЛЬНЫХ столбцов
        /// (как в Excel: список сужается по мере наложения фильтров). Отсортированы по исходному значению.
        /// </summary>
        public List<string> DistinctValues(string property)
        {
            IEnumerable<object> rows = All.Cast<object>();
            foreach (var (prop, allowed) in Filters)
                if (prop != property)
                    rows = rows.Where(r => allowed.Contains(KeyOf(r, prop)));

            return rows
                .Select(r => (Raw: GetValue(r, property), Key: KeyOf(r, property)))
                .GroupBy(x => x.Key)
                .Select(g => g.First())
                .OrderBy(x => x.Raw, ValueComparer.Instance)
                .Select(x => x.Key)
                .ToList();
        }

        /// <summary>Применяет фильтры и сортировку. Результат – типизированный List&lt;T&gt; (нужен для привязки по DataPropertyName).</summary>
        public IList Apply()
        {
            IEnumerable<object> rows = All.Cast<object>();

            foreach (var (prop, allowed) in Filters)
                rows = rows.Where(r => allowed.Contains(KeyOf(r, prop)));

            if (SortProperty != null)
            {
                string sortProp = SortProperty;
                rows = SortDescending
                    ? rows.OrderByDescending(r => GetValue(r, sortProp), ValueComparer.Instance)
                    : rows.OrderBy(r => GetValue(r, sortProp), ValueComparer.Instance);
            }

            if (ItemType == null)
                return All;   // пустой список – возвращаем как есть

            var typed = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(ItemType))!;
            foreach (object row in rows)
                typed.Add(row);
            return typed;
        }

        private static Type? ResolveItemType(IList items)
        {
            Type listType = items.GetType();
            if (listType.IsArray)
            {
                Type? element = listType.GetElementType();
                return element == typeof(object) && items.Count == 0 ? null : element;   // Array.Empty<object>() – «нет данных»
            }
            if (listType.IsGenericType) return listType.GetGenericArguments()[0];
            return items.Count > 0 ? items[0]?.GetType() : null;
        }

        /// <summary>Сравнение «сырых» значений: null – первыми, сравнимые типы – через IComparable, иначе по тексту.</summary>
        private sealed class ValueComparer : IComparer<object?>
        {
            public static readonly ValueComparer Instance = new();

            public int Compare(object? x, object? y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (x == null || x is DBNull) return -1;
                if (y == null || y is DBNull) return 1;

                if (x.GetType() == y.GetType() && x is IComparable comparable)
                    return comparable.CompareTo(y);

                return string.Compare(Convert.ToString(x, CultureInfo.CurrentCulture),
                                      Convert.ToString(y, CultureInfo.CurrentCulture),
                                      StringComparison.CurrentCultureIgnoreCase);
            }
        }
    }
}
