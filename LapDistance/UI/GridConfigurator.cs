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

            // Ширины в атрибутах заданы в «логических» пикселях (масштаб 100 %, 96 DPI).
            // На экранах с масштабом 125–200 % шрифт крупнее, поэтому ширину пересчитываем,
            // а минимальную ширину подбираем так, чтобы самое длинное слово заголовка не обрезалось.
            float dpiScale = grid.DeviceDpi / 96f;
            Font headerFont = grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font;
            int headerPadding = grid.ColumnHeadersDefaultCellStyle.Padding.Horizontal + 10;
            int MinWidthForTitle(string title) =>
                title.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                     .Select(word => TextRenderer.MeasureText(word, headerFont).Width)
                     .DefaultIfEmpty(0)
                     .Max() + headerPadding;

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

                // Ширина: из [ColumnWidth] (с учётом масштаба экрана и длины слов заголовка);
                // без атрибута – столбец занимает свободное место
                int titleWidth = MinWidthForTitle(meta.Title);
                if (meta.Width.HasValue)
                {
                    int width = Math.Max((int)Math.Round(meta.Width.Value * dpiScale), titleWidth);
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.MinimumWidth = Math.Min(width, Math.Max(40, titleWidth));
                    column.Width = width;
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    column.MinimumWidth = Math.Max((int)Math.Round(80 * dpiScale), titleWidth);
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
            grid.ScrollBars = ScrollBars.Both;          // если столбцы не помещаются – горизонтальная прокрутка
            grid.DefaultCellStyle.NullValue = "—";

            return columns;
        }
    }
}
