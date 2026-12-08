using System.Collections;
using System.Drawing.Drawing2D;

namespace LapDistance.UI
{
    /// <summary>
    /// Фильтрация и сортировка DataGridView «как в Excel»: щелчок по заголовку столбца
    /// открывает список значений с флажками, строкой поиска и кнопками сортировки.
    ///
    /// Работает с любой таблицей, столбцы которой созданы GridConfigurator (ПР4):
    /// значения берутся через Reflection по DataPropertyName, формат – из столбца,
    /// отфильтрованный список передаётся в тот же BindingSource, что и раньше.
    ///
    /// Использование:
    ///   _filter = new GridFilter(dgvLaps);
    ///   _filter.SetData(rows);            // вместо bindingSource.DataSource = rows
    /// </summary>
    public class GridFilter
    {
        private readonly DataGridView _grid;
        private readonly FilterEngine _engine = new();

        /// <summary>Вызывается после каждого изменения фильтра или сортировки пользователем.</summary>
        public event EventHandler? Changed;

        /// <summary>Всего строк (до фильтрации).</summary>
        public int TotalCount => _engine.All.Count;

        /// <summary>Строк после фильтрации.</summary>
        public int ShownCount { get; private set; }

        public bool IsActive => _engine.IsFiltered;

        public bool IsSorted => _engine.SortProperty != null;

        public bool SortDescending => _engine.SortDescending;

        /// <summary>Заголовок столбца сортировки.</summary>
        public string SortColumnTitle => _engine.SortProperty == null ? "" : TitleOf(_engine.SortProperty);

        /// <summary>Краткое описание активных фильтров: «Тип круга»: Ручной; «Дистанция, м»: 4 значения.</summary>
        public string Description => string.Join("; ", _engine.Filters.Select(kv =>
            kv.Value.Count <= 3
                ? $"«{TitleOf(kv.Key)}»: {string.Join(", ", kv.Value.OrderBy(v => v))}"
                : $"«{TitleOf(kv.Key)}»: {kv.Value.Count} значения"));

        public GridFilter(DataGridView grid)
        {
            _grid = grid;

            // Справа в заголовке оставляем место под значок фильтра
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 0, 14, 0);

            _grid.ColumnHeaderMouseClick += OnHeaderClick;
            _grid.CellPainting += OnCellPainting;
            _grid.ColumnAdded += (_, e) => PrepareColumn(e.Column);
            foreach (DataGridViewColumn column in _grid.Columns)
                PrepareColumn(column);
        }

        /// <summary>
        /// Задаёт данные таблицы. Список попадает в BindingSource таблицы (grid.DataSource)
        /// уже отфильтрованным; при новых данных фильтры сбрасываются
        /// (keepState = true – сохранить фильтры, если тип строк не изменился).
        /// </summary>
        public void SetData(IList? items, bool keepState = false)
        {
            _engine.SetItems(items, keepState);
            foreach (DataGridViewColumn column in _grid.Columns)
                PrepareColumn(column);

            Apply(raiseChanged: false);
        }

        /// <summary>Снимает все фильтры и сортировку.</summary>
        public void Clear()
        {
            _engine.Filters.Clear();
            _engine.SortProperty = null;
            Apply(raiseChanged: true);
        }

        // ------------------------------------------------------------------

        private void PrepareColumn(DataGridViewColumn column)
        {
            column.HeaderCell.ToolTipText = "Щёлкните: сортировка и фильтр по значениям";
            if (!string.IsNullOrEmpty(column.DataPropertyName))
                _engine.SetFormat(column.DataPropertyName, column.DefaultCellStyle.Format);
        }

        private string TitleOf(string property) =>
            _grid.Columns.Cast<DataGridViewColumn>()
                 .FirstOrDefault(c => c.DataPropertyName == property)?.HeaderText ?? property;

        private void Apply(bool raiseChanged)
        {
            IList result = _engine.Apply();
            ShownCount = result.Count;

            // Данные по-прежнему идут через BindingSource (ПР4): меняется только его DataSource
            if (_grid.DataSource is BindingSource source)
                source.DataSource = _engine.ItemType == null && result.Count == 0 ? null : result;
            else
                _grid.DataSource = result;

            _grid.Invalidate();   // перерисовать значки в заголовках

            if (raiseChanged)
                Changed?.Invoke(this, EventArgs.Empty);
        }

        private void OnHeaderClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.ColumnIndex < 0) return;
            if (_engine.ItemType == null || _engine.All.Count == 0) return;

            DataGridViewColumn column = _grid.Columns[e.ColumnIndex];
            string property = column.DataPropertyName;
            if (string.IsNullOrEmpty(property)) return;

            _engine.Filters.TryGetValue(property, out HashSet<string>? current);

            var popup = new FilterPopup(
                title: column.HeaderText,
                values: _engine.DistinctValues(property),
                selected: current,
                anyFilterActive: _engine.IsFiltered,
                sortState: _engine.SortProperty == property ? _engine.SortDescending : null);

            popup.SortRequested += (_, descending) =>
            {
                _engine.SortProperty = property;
                _engine.SortDescending = descending;
                Apply(raiseChanged: true);
            };
            popup.ClearRequested += (_, _) =>
            {
                _engine.Filters.Remove(property);
                Apply(raiseChanged: true);
            };
            popup.ClearAllRequested += (_, _) => Clear();
            popup.Applied += (_, allowed) =>
            {
                if (allowed == null) _engine.Filters.Remove(property);
                else _engine.Filters[property] = allowed;
                Apply(raiseChanged: true);
            };

            Rectangle header = _grid.GetCellDisplayRectangle(e.ColumnIndex, -1, false);
            popup.Width = Math.Max(popup.Width, Math.Min(header.Width, 400));
            popup.Show(_grid, new Point(header.Left, header.Bottom));
        }

        /// <summary>Рисует заголовок стандартно и добавляет значок: ▼ (есть фильтр – воронка), ▲/▼ сортировки.</summary>
        private void OnCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1 || e.ColumnIndex < 0 || e.Graphics == null) return;

            e.PaintBackground(e.CellBounds, true);
            e.PaintContent(e.CellBounds);

            DataGridViewColumn column = _grid.Columns[e.ColumnIndex];
            string property = column.DataPropertyName;
            bool filtered = _engine.Filters.ContainsKey(property);
            bool sorted = _engine.SortProperty == property;
            bool hasData = _engine.All.Count > 0;

            Rectangle b = e.CellBounds;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Значок фильтра – в правом нижнем углу
            int size = 9;
            int x = b.Right - size - 4;
            int y = b.Bottom - size - 4;

            if (filtered)
            {
                using var brush = new SolidBrush(Color.FromArgb(28, 94, 176));
                Point[] funnel =
                {
                    new(x, y), new(x + size, y),
                    new(x + size / 2 + 2, y + size / 2), new(x + size / 2 + 2, y + size),
                    new(x + size / 2 - 1, y + size),     new(x + size / 2 - 1, y + size / 2)
                };
                e.Graphics.FillPolygon(brush, funnel);
            }
            else if (hasData)
            {
                using var brush = new SolidBrush(Color.FromArgb(140, 140, 140));
                Point[] triangle = { new(x + 1, y + 3), new(x + size - 1, y + 3), new(x + size / 2, y + size - 1) };
                e.Graphics.FillPolygon(brush, triangle);
            }

            // Стрелка сортировки – в правом верхнем углу
            if (sorted)
            {
                using var brush = new SolidBrush(Color.FromArgb(28, 94, 176));
                int ax = b.Right - size - 4, ay = b.Top + 3, w = 8, h = 5;
                Point[] arrow = _engine.SortDescending
                    ? new Point[] { new(ax, ay), new(ax + w, ay), new(ax + w / 2, ay + h) }
                    : new Point[] { new(ax, ay + h), new(ax + w, ay + h), new(ax + w / 2, ay) };
                e.Graphics.FillPolygon(brush, arrow);
            }

            e.Handled = true;
        }

        // ------------------------------------------------------------------
        //  Выпадающее окно фильтра
        // ------------------------------------------------------------------

        /// <summary>Окно под заголовком столбца: сортировка, очистка, поиск, список значений с флажками.</summary>
        private sealed class FilterPopup : ToolStripDropDown
        {
            private const string SelectAllText = "(Выделить все)";

            private readonly List<string> _allValues;
            private readonly Dictionary<string, bool> _checked;
            private readonly TextBox _txtSearch;
            private readonly CheckedListBox _list;
            private readonly Button _btnOk;
            private bool _updating;

            /// <summary>Аргумент – true для сортировки по убыванию.</summary>
            public event EventHandler<bool>? SortRequested;
            public event EventHandler? ClearRequested;
            public event EventHandler? ClearAllRequested;
            /// <summary>Аргумент – множество разрешённых значений; null – фильтр по столбцу снять.</summary>
            public event EventHandler<HashSet<string>?>? Applied;

            public FilterPopup(string title, List<string> values, HashSet<string>? selected, bool anyFilterActive, bool? sortState)
            {
                _allValues = values;
                _checked = values.ToDictionary(v => v, v => selected == null || selected.Contains(v));

                const int width = 270;
                var panel = new Panel { Size = new Size(width, 356), BackColor = SystemColors.Window };

                Button MakeButton(string text, int top, bool enabled = true)
                {
                    var button = new Button
                    {
                        Text = text,
                        Left = 6, Top = top, Width = width - 12, Height = 25,
                        FlatStyle = FlatStyle.Flat,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Enabled = enabled,
                        TabStop = false
                    };
                    button.FlatAppearance.BorderSize = 0;
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 241, 251);
                    panel.Controls.Add(button);
                    return button;
                }

                Button btnAsc = MakeButton("▲  Сортировка по возрастанию", 4);
                Button btnDesc = MakeButton("▼  Сортировка по убыванию", 30);
                if (sortState == false) btnAsc.Font = new Font(btnAsc.Font, FontStyle.Bold);
                if (sortState == true) btnDesc.Font = new Font(btnDesc.Font, FontStyle.Bold);
                btnAsc.Click += (_, _) => { SortRequested?.Invoke(this, false); Close(); };
                btnDesc.Click += (_, _) => { SortRequested?.Invoke(this, true); Close(); };

                panel.Controls.Add(new Label { Left = 6, Top = 59, Width = width - 12, Height = 1, BorderStyle = BorderStyle.Fixed3D });

                Button btnClear = MakeButton($"Очистить фильтр из «{title}»", 64, enabled: selected != null);
                Button btnClearAll = MakeButton("Сбросить все фильтры таблицы", 90, enabled: anyFilterActive);
                btnClear.Click += (_, _) => { ClearRequested?.Invoke(this, EventArgs.Empty); Close(); };
                btnClearAll.Click += (_, _) => { ClearAllRequested?.Invoke(this, EventArgs.Empty); Close(); };

                panel.Controls.Add(new Label { Left = 6, Top = 119, Width = width - 12, Height = 1, BorderStyle = BorderStyle.Fixed3D });

                _txtSearch = new TextBox { Left = 6, Top = 125, Width = width - 12, PlaceholderText = "Поиск…" };
                _txtSearch.TextChanged += (_, _) => Fill(_txtSearch.Text);
                _txtSearch.KeyDown += OnKeyDown;
                panel.Controls.Add(_txtSearch);

                _list = new CheckedListBox
                {
                    Left = 6, Top = 151, Width = width - 12, Height = 168,
                    CheckOnClick = true,
                    IntegralHeight = false,
                    BorderStyle = BorderStyle.FixedSingle
                };
                _list.ItemCheck += OnItemCheck;
                _list.KeyDown += OnKeyDown;
                panel.Controls.Add(_list);

                _btnOk = new Button { Text = "ОК", Left = width - 12 - 160, Top = 325, Width = 76, Height = 25 };
                var btnCancel = new Button { Text = "Отмена", Left = width - 12 - 76, Top = 325, Width = 76, Height = 25 };
                _btnOk.Click += (_, _) => ApplyAndClose();
                btnCancel.Click += (_, _) => Close();
                panel.Controls.Add(_btnOk);
                panel.Controls.Add(btnCancel);

                var host = new ToolStripControlHost(panel) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = panel.Size };
                Items.Add(host);
                Padding = Padding.Empty;
                Margin = Padding.Empty;
                AutoSize = false;
                Size = new Size(panel.Width + 2, panel.Height + 2);
                DropShadowEnabled = true;

                Opened += (_, _) => _txtSearch.Focus();
                Fill("");
            }

            /// <summary>Заполняет список значениями, подходящими под строку поиска.</summary>
            private void Fill(string search)
            {
                _updating = true;
                _list.BeginUpdate();
                _list.Items.Clear();

                List<string> visible = string.IsNullOrEmpty(search)
                    ? _allValues
                    : _allValues.Where(v => v.Contains(search, StringComparison.CurrentCultureIgnoreCase)).ToList();

                // Как в Excel: результаты поиска автоматически отмечаются
                if (!string.IsNullOrEmpty(search))
                    foreach (string v in visible) _checked[v] = true;

                _list.Items.Add(SelectAllText, visible.Count > 0 && visible.All(v => _checked[v]));
                foreach (string v in visible)
                    _list.Items.Add(v, _checked[v]);

                _list.EndUpdate();
                _updating = false;
                UpdateOkButton();
            }

            private void OnItemCheck(object? sender, ItemCheckEventArgs e)
            {
                if (_updating) return;
                bool value = e.NewValue == CheckState.Checked;

                if (e.Index == 0)
                {
                    _updating = true;
                    for (int i = 1; i < _list.Items.Count; i++)
                    {
                        _list.SetItemChecked(i, value);
                        _checked[(string)_list.Items[i]] = value;
                    }
                    _updating = false;
                }
                else
                {
                    _checked[(string)_list.Items[e.Index]] = value;
                }

                // Флажок «(Выделить все)» и кнопка ОК обновляются после того, как изменение применится
                BeginInvoke(() =>
                {
                    _updating = true;
                    bool all = true;
                    for (int i = 1; i < _list.Items.Count; i++) all &= _list.GetItemChecked(i);
                    _list.SetItemChecked(0, all && _list.Items.Count > 1);
                    _updating = false;
                    UpdateOkButton();
                });
            }

            private void UpdateOkButton()
            {
                bool any = false;
                for (int i = 1; i < _list.Items.Count && !any; i++) any = _list.GetItemChecked(i);
                _btnOk.Enabled = any;
            }

            private void OnKeyDown(object? sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter && _btnOk.Enabled) { ApplyAndClose(); e.Handled = true; e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.Escape) { Close(); e.Handled = true; }
                else if (e.KeyCode == Keys.Down && sender == _txtSearch && _list.Items.Count > 0) { _list.Focus(); _list.SelectedIndex = 0; }
            }

            private void ApplyAndClose()
            {
                var allowed = new HashSet<string>();
                for (int i = 1; i < _list.Items.Count; i++)
                    if (_list.GetItemChecked(i))
                        allowed.Add((string)_list.Items[i]);

                if (allowed.Count == 0) return;

                // Все значения отмечены и поиск пуст – фильтр по столбцу не нужен
                bool noFilter = string.IsNullOrEmpty(_txtSearch.Text) && allowed.Count == _allValues.Count;
                Applied?.Invoke(this, noFilter ? null : allowed);
                Close();
            }
        }
    }
}
