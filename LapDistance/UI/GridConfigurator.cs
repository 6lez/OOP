using LapDistance.Attributes;

namespace LapDistance.UI
{
    /// <summary>
    /// Автоматическая настройка DataGridView на основании пользовательских атрибутов
    /// модели, прочитанных с помощью Reflection.
    ///
    /// Схема: Модель → Атрибуты → Reflection → PropertyInfo → Метаданные свойства
    ///        → Настройка DataGridView → BindingSource → Отображение данных.
    ///
    /// Метод обобщённый, поэтому один и тот же код настраивает таблицы для любых
    /// сущностей: Configure&lt;Workout&gt;(grid), Configure&lt;Lap&gt;(grid), Configure&lt;LapDistanceRow&gt;(grid).
    /// </summary>
    public static class GridConfigurator
    {
        /// <summary>Создаёт столбцы таблицы для свойств типа T согласно их атрибутам.</summary>
        /// <returns>Прочитанные метаданные (например, для вывода в отладочную панель).</returns>
        public static List<ColumnMetadata> Configure<T>(DataGridView grid)
        {
            // Столбцы создаём сами, а не автоматически из источника данных
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.Columns.Clear();

            // Reflection: свойства модели и их атрибуты
            List<ColumnMetadata> columns = ColumnMetadata.Read<T>();

            foreach (ColumnMetadata meta in columns)
            {
                var column = new DataGridViewTextBoxColumn
                {
                    // Связь столбца со свойством объекта: благодаря DataPropertyName
                    // столбец берёт значение из свойства с тем же именем у элементов BindingSource
                    DataPropertyName = meta.PropertyName,
                    Name = "col" + meta.PropertyName,

                    // Заголовок: из [ColumnTitle] либо имя свойства
                    HeaderText = meta.Title,

                    // Видимость: из [ColumnVisible], по умолчанию true
                    Visible = meta.Visible,

                    ReadOnly = true,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };

                // Ширина: из [ColumnWidth]; без атрибута – столбец занимает свободное место
                if (meta.Width.HasValue)
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.Width = meta.Width.Value;
                    column.MinimumWidth = Math.Min(meta.Width.Value, 40);
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    column.MinimumWidth = 80;
                }

                // Формат и выравнивание: из [ColumnFormat] (дополнительный атрибут)
                if (meta.Format != null)
                    column.DefaultCellStyle.Format = meta.Format;
                column.DefaultCellStyle.Alignment = meta.Alignment switch
                {
                    ColumnAlign.Center => DataGridViewContentAlignment.MiddleCenter,
                    ColumnAlign.Right => DataGridViewContentAlignment.MiddleRight,
                    _ => DataGridViewContentAlignment.MiddleLeft
                };

                grid.Columns.Add(column);
            }

            // Если ни у одного видимого столбца нет Fill – последний видимый растягиваем,
            // чтобы справа не оставалось пустого места
            DataGridViewColumn? lastVisible = grid.Columns.Cast<DataGridViewColumn>().LastOrDefault(c => c.Visible);
            if (lastVisible != null && !grid.Columns.Cast<DataGridViewColumn>().Any(c => c.Visible && c.AutoSizeMode == DataGridViewAutoSizeColumnMode.Fill))
            {
                lastVisible.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                lastVisible.MinimumWidth = lastVisible.Width;
            }

            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.DefaultCellStyle.NullValue = "—";

            return columns;
        }
    }
}
