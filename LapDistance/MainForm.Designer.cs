namespace LapDistance
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lapRowBindingSource = new BindingSource(components);
            workoutBindingSource = new BindingSource(components);
            lapBindingSource = new BindingSource(components);
            tableMain = new TableLayoutPanel();
            panelTop = new FlowLayoutPanel();
            btnOpenFile = new Button();
            lblFileCaption = new Label();
            lblFileName = new Label();
            btnSaveToDb = new Button();
            lblDataSource = new Label();
            panelDb = new FlowLayoutPanel();
            lblSavedCaption = new Label();
            cmbSavedWorkouts = new ComboBox();
            btnLoadFromDb = new Button();
            grpInfo = new GroupBox();
            tableInfo = new TableLayoutPanel();
            lblActivityCaption = new Label();
            lblActivity = new Label();
            lblDateCaption = new Label();
            lblDate = new Label();
            lblDurationCaption = new Label();
            lblDuration = new Label();
            lblDistanceCaption = new Label();
            lblDistance = new Label();
            lblEnergyCaption = new Label();
            lblEnergy = new Label();
            lblStepsCaption = new Label();
            lblSteps = new Label();
            lblAscentCaption = new Label();
            lblAscent = new Label();
            lblHrCaption = new Label();
            lblHr = new Label();
            lblSpeedCaption = new Label();
            lblSpeed = new Label();
            lblDeviceCaption = new Label();
            lblDevice = new Label();
            tabMain = new TabControl();
            tabLaps = new TabPage();
            grpLaps = new GroupBox();
            tableLaps = new TableLayoutPanel();
            panelLapFilter = new FlowLayoutPanel();
            lblLapFilterCaption = new Label();
            cmbLapFilter = new ComboBox();
            lblSummary = new Label();
            dgvLaps = new DataGridView();
            tabService = new TabPage();
            tableService = new TableLayoutPanel();
            panelFilter = new FlowLayoutPanel();
            lblEntityCaption = new Label();
            cmbEntityType = new ComboBox();
            lblFilterCaption = new Label();
            cmbFilter = new ComboBox();
            lblMinDistance = new Label();
            numMinDistance = new NumericUpDown();
            btnApplyFilter = new Button();
            panelFind = new FlowLayoutPanel();
            lblFindCaption = new Label();
            numFindId = new NumericUpDown();
            btnFindById = new Button();
            lblFilterResult = new Label();
            splitService = new SplitContainer();
            dgvEntities = new DataGridView();
            grpMetadata = new GroupBox();
            txtMetadata = new TextBox();
            grpMessages = new GroupBox();
            txtMessages = new TextBox();
            openFileDialog = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)lapRowBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lapBindingSource).BeginInit();
            tableMain.SuspendLayout();
            panelTop.SuspendLayout();
            panelDb.SuspendLayout();
            grpInfo.SuspendLayout();
            tableInfo.SuspendLayout();
            tabMain.SuspendLayout();
            tabLaps.SuspendLayout();
            grpLaps.SuspendLayout();
            tableLaps.SuspendLayout();
            panelLapFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLaps).BeginInit();
            tabService.SuspendLayout();
            tableService.SuspendLayout();
            panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMinDistance).BeginInit();
            panelFind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFindId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitService).BeginInit();
            splitService.Panel1.SuspendLayout();
            splitService.Panel2.SuspendLayout();
            splitService.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEntities).BeginInit();
            grpMetadata.SuspendLayout();
            grpMessages.SuspendLayout();
            SuspendLayout();
            // 
            // tableMain
            // 
            tableMain.ColumnCount = 1;
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableMain.Controls.Add(panelTop, 0, 0);
            tableMain.Controls.Add(panelDb, 0, 1);
            tableMain.Controls.Add(grpInfo, 0, 2);
            tableMain.Controls.Add(tabMain, 0, 3);
            tableMain.Controls.Add(grpMessages, 0, 4);
            tableMain.Dock = DockStyle.Fill;
            tableMain.Location = new Point(0, 0);
            tableMain.Margin = new Padding(3, 4, 3, 4);
            tableMain.Name = "tableMain";
            tableMain.Padding = new Padding(9, 11, 9, 11);
            tableMain.RowCount = 5;
            tableMain.RowStyles.Add(new RowStyle());
            tableMain.RowStyles.Add(new RowStyle());
            tableMain.RowStyles.Add(new RowStyle());
            tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            tableMain.Size = new Size(1239, 1041);
            tableMain.TabIndex = 0;
            // 
            // panelTop
            // 
            panelTop.AutoSize = true;
            panelTop.Controls.Add(btnOpenFile);
            panelTop.Controls.Add(lblFileCaption);
            panelTop.Controls.Add(lblFileName);
            panelTop.Controls.Add(btnSaveToDb);
            panelTop.Controls.Add(lblDataSource);
            panelTop.Dock = DockStyle.Fill;
            panelTop.Location = new Point(9, 11);
            panelTop.Margin = new Padding(0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1221, 53);
            panelTop.TabIndex = 0;
            panelTop.WrapContents = false;
            // 
            // btnOpenFile
            // 
            btnOpenFile.AutoSize = true;
            btnOpenFile.Location = new Point(3, 4);
            btnOpenFile.Margin = new Padding(3, 4, 3, 4);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Padding = new Padding(7, 3, 7, 3);
            btnOpenFile.Size = new Size(256, 45);
            btnOpenFile.TabIndex = 0;
            btnOpenFile.Text = "Открыть файл тренировки...";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // lblFileCaption
            // 
            lblFileCaption.Anchor = AnchorStyles.Left;
            lblFileCaption.AutoSize = true;
            lblFileCaption.Location = new Point(276, 16);
            lblFileCaption.Margin = new Padding(14, 0, 3, 0);
            lblFileCaption.Name = "lblFileCaption";
            lblFileCaption.Size = new Size(48, 20);
            lblFileCaption.TabIndex = 1;
            lblFileCaption.Text = "Файл:";
            // 
            // lblFileName
            // 
            lblFileName.Anchor = AnchorStyles.Left;
            lblFileName.AutoSize = true;
            lblFileName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFileName.ForeColor = SystemColors.GrayText;
            lblFileName.Location = new Point(330, 16);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(128, 20);
            lblFileName.TabIndex = 2;
            lblFileName.Text = "файл не выбран";
            // 
            // btnSaveToDb
            // 
            btnSaveToDb.AutoSize = true;
            btnSaveToDb.Enabled = false;
            btnSaveToDb.Location = new Point(488, 4);
            btnSaveToDb.Margin = new Padding(27, 4, 3, 4);
            btnSaveToDb.Name = "btnSaveToDb";
            btnSaveToDb.Padding = new Padding(7, 3, 7, 3);
            btnSaveToDb.Size = new Size(160, 45);
            btnSaveToDb.TabIndex = 3;
            btnSaveToDb.Text = "Сохранить в БД";
            btnSaveToDb.UseVisualStyleBackColor = true;
            btnSaveToDb.Click += btnSaveToDb_Click;
            // 
            // lblDataSource
            // 
            lblDataSource.Anchor = AnchorStyles.Left;
            lblDataSource.AutoSize = true;
            lblDataSource.Location = new Point(665, 16);
            lblDataSource.Margin = new Padding(14, 0, 3, 0);
            lblDataSource.Name = "lblDataSource";
            lblDataSource.Size = new Size(0, 20);
            lblDataSource.TabIndex = 4;
            // 
            // panelDb
            // 
            panelDb.AutoSize = true;
            panelDb.Controls.Add(lblSavedCaption);
            panelDb.Controls.Add(cmbSavedWorkouts);
            panelDb.Controls.Add(btnLoadFromDb);
            panelDb.Dock = DockStyle.Fill;
            panelDb.Location = new Point(9, 64);
            panelDb.Margin = new Padding(0);
            panelDb.Name = "panelDb";
            panelDb.Size = new Size(1221, 53);
            panelDb.TabIndex = 4;
            panelDb.WrapContents = false;
            // 
            // lblSavedCaption
            // 
            lblSavedCaption.Anchor = AnchorStyles.Left;
            lblSavedCaption.AutoSize = true;
            lblSavedCaption.Location = new Point(3, 16);
            lblSavedCaption.Name = "lblSavedCaption";
            lblSavedCaption.Size = new Size(195, 20);
            lblSavedCaption.TabIndex = 0;
            lblSavedCaption.Text = "Сохранённые тренировки:";
            // 
            // cmbSavedWorkouts
            // 
            cmbSavedWorkouts.Anchor = AnchorStyles.Left;
            cmbSavedWorkouts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSavedWorkouts.Enabled = false;
            cmbSavedWorkouts.FormattingEnabled = true;
            cmbSavedWorkouts.Location = new Point(204, 12);
            cmbSavedWorkouts.Margin = new Padding(3, 4, 3, 4);
            cmbSavedWorkouts.Name = "cmbSavedWorkouts";
            cmbSavedWorkouts.Size = new Size(639, 28);
            cmbSavedWorkouts.TabIndex = 1;
            // 
            // btnLoadFromDb
            // 
            btnLoadFromDb.AutoSize = true;
            btnLoadFromDb.Enabled = false;
            btnLoadFromDb.Location = new Point(849, 4);
            btnLoadFromDb.Margin = new Padding(3, 4, 3, 4);
            btnLoadFromDb.Name = "btnLoadFromDb";
            btnLoadFromDb.Padding = new Padding(7, 3, 7, 3);
            btnLoadFromDb.Size = new Size(171, 45);
            btnLoadFromDb.TabIndex = 2;
            btnLoadFromDb.Text = "Загрузить из БД";
            btnLoadFromDb.UseVisualStyleBackColor = true;
            btnLoadFromDb.Click += btnLoadFromDb_Click;
            // 
            // grpInfo
            // 
            grpInfo.AutoSize = true;
            grpInfo.Controls.Add(tableInfo);
            grpInfo.Dock = DockStyle.Fill;
            grpInfo.Location = new Point(9, 117);
            grpInfo.Margin = new Padding(0, 0, 0, 8);
            grpInfo.Name = "grpInfo";
            grpInfo.Padding = new Padding(9, 5, 9, 11);
            grpInfo.Size = new Size(1221, 186);
            grpInfo.TabIndex = 1;
            grpInfo.TabStop = false;
            grpInfo.Text = "Общая информация о тренировке";
            // 
            // tableInfo
            // 
            tableInfo.AutoSize = true;
            tableInfo.ColumnCount = 4;
            tableInfo.ColumnStyles.Add(new ColumnStyle());
            tableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableInfo.ColumnStyles.Add(new ColumnStyle());
            tableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableInfo.Controls.Add(lblActivityCaption, 0, 0);
            tableInfo.Controls.Add(lblActivity, 1, 0);
            tableInfo.Controls.Add(lblDateCaption, 2, 0);
            tableInfo.Controls.Add(lblDate, 3, 0);
            tableInfo.Controls.Add(lblDurationCaption, 0, 1);
            tableInfo.Controls.Add(lblDuration, 1, 1);
            tableInfo.Controls.Add(lblDistanceCaption, 2, 1);
            tableInfo.Controls.Add(lblDistance, 3, 1);
            tableInfo.Controls.Add(lblEnergyCaption, 0, 2);
            tableInfo.Controls.Add(lblEnergy, 1, 2);
            tableInfo.Controls.Add(lblStepsCaption, 2, 2);
            tableInfo.Controls.Add(lblSteps, 3, 2);
            tableInfo.Controls.Add(lblAscentCaption, 0, 3);
            tableInfo.Controls.Add(lblAscent, 1, 3);
            tableInfo.Controls.Add(lblHrCaption, 2, 3);
            tableInfo.Controls.Add(lblHr, 3, 3);
            tableInfo.Controls.Add(lblSpeedCaption, 0, 4);
            tableInfo.Controls.Add(lblSpeed, 1, 4);
            tableInfo.Controls.Add(lblDeviceCaption, 2, 4);
            tableInfo.Controls.Add(lblDevice, 3, 4);
            tableInfo.Dock = DockStyle.Fill;
            tableInfo.Location = new Point(9, 25);
            tableInfo.Margin = new Padding(3, 4, 3, 4);
            tableInfo.Name = "tableInfo";
            tableInfo.RowCount = 5;
            tableInfo.RowStyles.Add(new RowStyle());
            tableInfo.RowStyles.Add(new RowStyle());
            tableInfo.RowStyles.Add(new RowStyle());
            tableInfo.RowStyles.Add(new RowStyle());
            tableInfo.RowStyles.Add(new RowStyle());
            tableInfo.Size = new Size(1203, 150);
            tableInfo.TabIndex = 0;
            // 
            // lblActivityCaption
            // 
            lblActivityCaption.AutoSize = true;
            lblActivityCaption.Location = new Point(3, 0);
            lblActivityCaption.Name = "lblActivityCaption";
            lblActivityCaption.Padding = new Padding(0, 5, 9, 5);
            lblActivityCaption.Size = new Size(129, 30);
            lblActivityCaption.TabIndex = 0;
            lblActivityCaption.Text = "Вид активности:";
            // 
            // lblActivity
            // 
            lblActivity.AutoSize = true;
            lblActivity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblActivity.Location = new Point(203, 0);
            lblActivity.Name = "lblActivity";
            lblActivity.Padding = new Padding(0, 5, 9, 5);
            lblActivity.Size = new Size(33, 30);
            lblActivity.TabIndex = 1;
            lblActivity.Text = "—";
            // 
            // lblDateCaption
            // 
            lblDateCaption.AutoSize = true;
            lblDateCaption.Location = new Point(609, 0);
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.Padding = new Padding(0, 5, 9, 5);
            lblDateCaption.Size = new Size(167, 30);
            lblDateCaption.TabIndex = 2;
            lblDateCaption.Text = "Дата и время начала:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDate.Location = new Point(800, 0);
            lblDate.Name = "lblDate";
            lblDate.Padding = new Padding(0, 5, 9, 5);
            lblDate.Size = new Size(33, 30);
            lblDate.TabIndex = 3;
            lblDate.Text = "—";
            // 
            // lblDurationCaption
            // 
            lblDurationCaption.AutoSize = true;
            lblDurationCaption.Location = new Point(3, 30);
            lblDurationCaption.Name = "lblDurationCaption";
            lblDurationCaption.Padding = new Padding(0, 5, 9, 5);
            lblDurationCaption.Size = new Size(164, 30);
            lblDurationCaption.TabIndex = 4;
            lblDurationCaption.Text = "Продолжительность:";
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDuration.Location = new Point(203, 30);
            lblDuration.Name = "lblDuration";
            lblDuration.Padding = new Padding(0, 5, 9, 5);
            lblDuration.Size = new Size(33, 30);
            lblDuration.TabIndex = 5;
            lblDuration.Text = "—";
            // 
            // lblDistanceCaption
            // 
            lblDistanceCaption.AutoSize = true;
            lblDistanceCaption.Location = new Point(609, 30);
            lblDistanceCaption.Name = "lblDistanceCaption";
            lblDistanceCaption.Padding = new Padding(0, 5, 9, 5);
            lblDistanceCaption.Size = new Size(96, 30);
            lblDistanceCaption.TabIndex = 6;
            lblDistanceCaption.Text = "Дистанция:";
            // 
            // lblDistance
            // 
            lblDistance.AutoSize = true;
            lblDistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDistance.Location = new Point(800, 30);
            lblDistance.Name = "lblDistance";
            lblDistance.Padding = new Padding(0, 5, 9, 5);
            lblDistance.Size = new Size(33, 30);
            lblDistance.TabIndex = 7;
            lblDistance.Text = "—";
            // 
            // lblEnergyCaption
            // 
            lblEnergyCaption.AutoSize = true;
            lblEnergyCaption.Location = new Point(3, 60);
            lblEnergyCaption.Name = "lblEnergyCaption";
            lblEnergyCaption.Padding = new Padding(0, 5, 9, 5);
            lblEnergyCaption.Size = new Size(126, 30);
            lblEnergyCaption.TabIndex = 8;
            lblEnergyCaption.Text = "Энергозатраты:";
            // 
            // lblEnergy
            // 
            lblEnergy.AutoSize = true;
            lblEnergy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEnergy.Location = new Point(203, 60);
            lblEnergy.Name = "lblEnergy";
            lblEnergy.Padding = new Padding(0, 5, 9, 5);
            lblEnergy.Size = new Size(33, 30);
            lblEnergy.TabIndex = 9;
            lblEnergy.Text = "—";
            // 
            // lblStepsCaption
            // 
            lblStepsCaption.AutoSize = true;
            lblStepsCaption.Location = new Point(609, 60);
            lblStepsCaption.Name = "lblStepsCaption";
            lblStepsCaption.Padding = new Padding(0, 5, 9, 5);
            lblStepsCaption.Size = new Size(149, 30);
            lblStepsCaption.TabIndex = 10;
            lblStepsCaption.Text = "Количество шагов:";
            // 
            // lblSteps
            // 
            lblSteps.AutoSize = true;
            lblSteps.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSteps.Location = new Point(800, 60);
            lblSteps.Name = "lblSteps";
            lblSteps.Padding = new Padding(0, 5, 9, 5);
            lblSteps.Size = new Size(33, 30);
            lblSteps.TabIndex = 11;
            lblSteps.Text = "—";
            // 
            // lblAscentCaption
            // 
            lblAscentCaption.AutoSize = true;
            lblAscentCaption.Location = new Point(3, 90);
            lblAscentCaption.Name = "lblAscentCaption";
            lblAscentCaption.Padding = new Padding(0, 5, 9, 5);
            lblAscentCaption.Size = new Size(178, 30);
            lblAscentCaption.TabIndex = 12;
            lblAscentCaption.Text = "Набор / сброс высоты:";
            // 
            // lblAscent
            // 
            lblAscent.AutoSize = true;
            lblAscent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAscent.Location = new Point(203, 90);
            lblAscent.Name = "lblAscent";
            lblAscent.Padding = new Padding(0, 5, 9, 5);
            lblAscent.Size = new Size(33, 30);
            lblAscent.TabIndex = 13;
            lblAscent.Text = "—";
            // 
            // lblHrCaption
            // 
            lblHrCaption.AutoSize = true;
            lblHrCaption.Location = new Point(609, 90);
            lblHrCaption.Name = "lblHrCaption";
            lblHrCaption.Padding = new Padding(0, 5, 9, 5);
            lblHrCaption.Size = new Size(185, 30);
            lblHrCaption.TabIndex = 14;
            lblHrCaption.Text = "Пульс (средний / макс.):";
            // 
            // lblHr
            // 
            lblHr.AutoSize = true;
            lblHr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHr.Location = new Point(800, 90);
            lblHr.Name = "lblHr";
            lblHr.Padding = new Padding(0, 5, 9, 5);
            lblHr.Size = new Size(33, 30);
            lblHr.TabIndex = 15;
            lblHr.Text = "—";
            // 
            // lblSpeedCaption
            // 
            lblSpeedCaption.AutoSize = true;
            lblSpeedCaption.Location = new Point(3, 120);
            lblSpeedCaption.Name = "lblSpeedCaption";
            lblSpeedCaption.Padding = new Padding(0, 5, 9, 5);
            lblSpeedCaption.Size = new Size(194, 30);
            lblSpeedCaption.TabIndex = 16;
            lblSpeedCaption.Text = "Средняя скорость / темп:";
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSpeed.Location = new Point(203, 120);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Padding = new Padding(0, 5, 9, 5);
            lblSpeed.Size = new Size(33, 30);
            lblSpeed.TabIndex = 17;
            lblSpeed.Text = "—";
            // 
            // lblDeviceCaption
            // 
            lblDeviceCaption.AutoSize = true;
            lblDeviceCaption.Location = new Point(609, 120);
            lblDeviceCaption.Name = "lblDeviceCaption";
            lblDeviceCaption.Padding = new Padding(0, 5, 9, 5);
            lblDeviceCaption.Size = new Size(100, 30);
            lblDeviceCaption.TabIndex = 18;
            lblDeviceCaption.Text = "Устройство:";
            // 
            // lblDevice
            // 
            lblDevice.AutoSize = true;
            lblDevice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDevice.Location = new Point(800, 120);
            lblDevice.Name = "lblDevice";
            lblDevice.Padding = new Padding(0, 5, 9, 5);
            lblDevice.Size = new Size(33, 30);
            lblDevice.TabIndex = 19;
            lblDevice.Text = "—";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabLaps);
            tabMain.Controls.Add(tabService);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(9, 311);
            tabMain.Margin = new Padding(0, 0, 0, 8);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1221, 583);
            tabMain.TabIndex = 2;
            // 
            // tabLaps
            // 
            tabLaps.Controls.Add(grpLaps);
            tabLaps.Location = new Point(4, 29);
            tabLaps.Margin = new Padding(3, 4, 3, 4);
            tabLaps.Name = "tabLaps";
            tabLaps.Padding = new Padding(3, 4, 3, 4);
            tabLaps.Size = new Size(1213, 550);
            tabLaps.TabIndex = 0;
            tabLaps.Text = "Анализ дистанции по кругам (вариант 9)";
            tabLaps.UseVisualStyleBackColor = true;
            // 
            // grpLaps
            // 
            grpLaps.Controls.Add(tableLaps);
            grpLaps.Dock = DockStyle.Fill;
            grpLaps.Location = new Point(3, 4);
            grpLaps.Margin = new Padding(0);
            grpLaps.Name = "grpLaps";
            grpLaps.Padding = new Padding(9, 5, 9, 11);
            grpLaps.Size = new Size(1207, 542);
            grpLaps.TabIndex = 0;
            grpLaps.TabStop = false;
            grpLaps.Text = "Вариант 9. Анализ дистанции по кругам (Windows → Distance)";
            // 
            // tableLaps
            // 
            tableLaps.ColumnCount = 1;
            tableLaps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLaps.Controls.Add(panelLapFilter, 0, 0);
            tableLaps.Controls.Add(lblSummary, 0, 1);
            tableLaps.Controls.Add(dgvLaps, 0, 2);
            tableLaps.Dock = DockStyle.Fill;
            tableLaps.Location = new Point(9, 25);
            tableLaps.Margin = new Padding(3, 4, 3, 4);
            tableLaps.Name = "tableLaps";
            tableLaps.RowCount = 3;
            tableLaps.RowStyles.Add(new RowStyle());
            tableLaps.RowStyles.Add(new RowStyle());
            tableLaps.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLaps.Size = new Size(1189, 506);
            tableLaps.TabIndex = 0;
            // 
            // panelLapFilter
            // 
            panelLapFilter.AutoSize = true;
            panelLapFilter.Controls.Add(lblLapFilterCaption);
            panelLapFilter.Controls.Add(cmbLapFilter);
            panelLapFilter.Dock = DockStyle.Fill;
            panelLapFilter.Location = new Point(0, 0);
            panelLapFilter.Margin = new Padding(0);
            panelLapFilter.Name = "panelLapFilter";
            panelLapFilter.Size = new Size(1189, 36);
            panelLapFilter.TabIndex = 0;
            panelLapFilter.WrapContents = false;
            // 
            // lblLapFilterCaption
            // 
            lblLapFilterCaption.Anchor = AnchorStyles.Left;
            lblLapFilterCaption.AutoSize = true;
            lblLapFilterCaption.Location = new Point(3, 8);
            lblLapFilterCaption.Name = "lblLapFilterCaption";
            lblLapFilterCaption.Size = new Size(168, 20);
            lblLapFilterCaption.TabIndex = 0;
            lblLapFilterCaption.Text = "Анализируемые круги:";
            // 
            // cmbLapFilter
            // 
            cmbLapFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLapFilter.Enabled = false;
            cmbLapFilter.FormattingEnabled = true;
            cmbLapFilter.Location = new Point(177, 4);
            cmbLapFilter.Margin = new Padding(3, 4, 3, 4);
            cmbLapFilter.Name = "cmbLapFilter";
            cmbLapFilter.Size = new Size(297, 28);
            cmbLapFilter.TabIndex = 1;
            cmbLapFilter.SelectedIndexChanged += cmbLapFilter_SelectedIndexChanged;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Location = new Point(3, 36);
            lblSummary.Name = "lblSummary";
            lblSummary.Padding = new Padding(0, 5, 0, 8);
            lblSummary.Size = new Size(1183, 33);
            lblSummary.TabIndex = 1;
            lblSummary.Text = "Сводка по кругам появится после загрузки файла.";
            // 
            // dgvLaps
            // 
            dgvLaps.AllowUserToAddRows = false;
            dgvLaps.AllowUserToDeleteRows = false;
            dgvLaps.AllowUserToResizeRows = false;
            dgvLaps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLaps.BackgroundColor = SystemColors.Window;
            dgvLaps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLaps.Dock = DockStyle.Fill;
            dgvLaps.Location = new Point(3, 73);
            dgvLaps.Margin = new Padding(3, 4, 3, 4);
            dgvLaps.MultiSelect = false;
            dgvLaps.Name = "dgvLaps";
            dgvLaps.ReadOnly = true;
            dgvLaps.RowHeadersVisible = false;
            dgvLaps.RowHeadersWidth = 51;
            dgvLaps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLaps.Size = new Size(1183, 429);
            dgvLaps.TabIndex = 2;
            dgvLaps.CellContentClick += dgvLaps_CellContentClick;
            // 
            // tabService
            // 
            tabService.Controls.Add(tableService);
            tabService.Location = new Point(4, 29);
            tabService.Margin = new Padding(3, 4, 3, 4);
            tabService.Name = "tabService";
            tabService.Padding = new Padding(3, 4, 3, 4);
            tabService.Size = new Size(1213, 550);
            tabService.TabIndex = 1;
            tabService.Text = "Service<T>, фильтрация (ПР3) и атрибуты + Reflection (ПР4)";
            tabService.UseVisualStyleBackColor = true;
            // 
            // tableService
            // 
            tableService.ColumnCount = 1;
            tableService.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableService.Controls.Add(panelFilter, 0, 0);
            tableService.Controls.Add(panelFind, 0, 1);
            tableService.Controls.Add(splitService, 0, 2);
            tableService.Dock = DockStyle.Fill;
            tableService.Location = new Point(3, 4);
            tableService.Margin = new Padding(3, 4, 3, 4);
            tableService.Name = "tableService";
            tableService.Padding = new Padding(5);
            tableService.RowCount = 3;
            tableService.RowStyles.Add(new RowStyle());
            tableService.RowStyles.Add(new RowStyle());
            tableService.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableService.Size = new Size(1207, 542);
            tableService.TabIndex = 0;
            // 
            // panelFilter
            // 
            panelFilter.AutoSize = true;
            panelFilter.Controls.Add(lblEntityCaption);
            panelFilter.Controls.Add(cmbEntityType);
            panelFilter.Controls.Add(lblFilterCaption);
            panelFilter.Controls.Add(cmbFilter);
            panelFilter.Controls.Add(lblMinDistance);
            panelFilter.Controls.Add(numMinDistance);
            panelFilter.Controls.Add(btnApplyFilter);
            panelFilter.Dock = DockStyle.Fill;
            panelFilter.Location = new Point(5, 5);
            panelFilter.Margin = new Padding(0);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(1197, 48);
            panelFilter.TabIndex = 0;
            panelFilter.WrapContents = false;
            // 
            // lblEntityCaption
            // 
            lblEntityCaption.Anchor = AnchorStyles.Left;
            lblEntityCaption.AutoSize = true;
            lblEntityCaption.Location = new Point(3, 14);
            lblEntityCaption.Name = "lblEntityCaption";
            lblEntityCaption.Size = new Size(79, 20);
            lblEntityCaption.TabIndex = 0;
            lblEntityCaption.Text = "Сущность:";
            // 
            // cmbEntityType
            // 
            cmbEntityType.Anchor = AnchorStyles.Left;
            cmbEntityType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEntityType.FormattingEnabled = true;
            cmbEntityType.Location = new Point(88, 10);
            cmbEntityType.Margin = new Padding(3, 4, 3, 4);
            cmbEntityType.Name = "cmbEntityType";
            cmbEntityType.Size = new Size(185, 28);
            cmbEntityType.TabIndex = 1;
            cmbEntityType.SelectedIndexChanged += cmbEntityType_SelectedIndexChanged;
            // 
            // lblFilterCaption
            // 
            lblFilterCaption.Anchor = AnchorStyles.Left;
            lblFilterCaption.AutoSize = true;
            lblFilterCaption.Location = new Point(293, 14);
            lblFilterCaption.Margin = new Padding(17, 0, 3, 0);
            lblFilterCaption.Name = "lblFilterCaption";
            lblFilterCaption.Size = new Size(167, 20);
            lblFilterCaption.TabIndex = 2;
            lblFilterCaption.Text = "Фильтр (Predicate<T>):";
            // 
            // cmbFilter
            // 
            cmbFilter.Anchor = AnchorStyles.Left;
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Location = new Point(466, 10);
            cmbFilter.Margin = new Padding(3, 4, 3, 4);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(308, 28);
            cmbFilter.TabIndex = 3;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // lblMinDistance
            // 
            lblMinDistance.Anchor = AnchorStyles.Left;
            lblMinDistance.AutoSize = true;
            lblMinDistance.Location = new Point(794, 14);
            lblMinDistance.Margin = new Padding(17, 0, 3, 0);
            lblMinDistance.Name = "lblMinDistance";
            lblMinDistance.Size = new Size(185, 20);
            lblMinDistance.TabIndex = 4;
            lblMinDistance.Text = "и дистанция не менее, м:";
            // 
            // numMinDistance
            // 
            numMinDistance.Anchor = AnchorStyles.Left;
            numMinDistance.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numMinDistance.Location = new Point(985, 10);
            numMinDistance.Margin = new Padding(3, 4, 3, 4);
            numMinDistance.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMinDistance.Name = "numMinDistance";
            numMinDistance.Size = new Size(91, 27);
            numMinDistance.TabIndex = 5;
            numMinDistance.TextAlign = HorizontalAlignment.Right;
            numMinDistance.ThousandsSeparator = true;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.AutoSize = true;
            btnApplyFilter.Location = new Point(1082, 4);
            btnApplyFilter.Margin = new Padding(3, 4, 3, 4);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Padding = new Padding(7, 0, 7, 0);
            btnApplyFilter.Size = new Size(113, 40);
            btnApplyFilter.TabIndex = 6;
            btnApplyFilter.Text = "Применить";
            btnApplyFilter.UseVisualStyleBackColor = true;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // panelFind
            // 
            panelFind.AutoSize = true;
            panelFind.Controls.Add(lblFindCaption);
            panelFind.Controls.Add(numFindId);
            panelFind.Controls.Add(btnFindById);
            panelFind.Controls.Add(lblFilterResult);
            panelFind.Dock = DockStyle.Fill;
            panelFind.Location = new Point(5, 53);
            panelFind.Margin = new Padding(0);
            panelFind.Name = "panelFind";
            panelFind.Size = new Size(1197, 48);
            panelFind.TabIndex = 1;
            panelFind.WrapContents = false;
            // 
            // lblFindCaption
            // 
            lblFindCaption.Anchor = AnchorStyles.Left;
            lblFindCaption.AutoSize = true;
            lblFindCaption.Location = new Point(3, 14);
            lblFindCaption.Name = "lblFindCaption";
            lblFindCaption.Size = new Size(94, 20);
            lblFindCaption.TabIndex = 0;
            lblFindCaption.Text = "Найти по Id:";
            // 
            // numFindId
            // 
            numFindId.Anchor = AnchorStyles.Left;
            numFindId.Location = new Point(103, 10);
            numFindId.Margin = new Padding(3, 4, 3, 4);
            numFindId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numFindId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numFindId.Name = "numFindId";
            numFindId.Size = new Size(80, 27);
            numFindId.TabIndex = 1;
            numFindId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnFindById
            // 
            btnFindById.AutoSize = true;
            btnFindById.Location = new Point(189, 4);
            btnFindById.Margin = new Padding(3, 4, 3, 4);
            btnFindById.Name = "btnFindById";
            btnFindById.Padding = new Padding(7, 0, 7, 0);
            btnFindById.Size = new Size(103, 40);
            btnFindById.TabIndex = 2;
            btnFindById.Text = "Найти";
            btnFindById.UseVisualStyleBackColor = true;
            btnFindById.Click += btnFindById_Click;
            // 
            // lblFilterResult
            // 
            lblFilterResult.Anchor = AnchorStyles.Left;
            lblFilterResult.AutoSize = true;
            lblFilterResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFilterResult.Location = new Point(312, 14);
            lblFilterResult.Margin = new Padding(17, 0, 3, 0);
            lblFilterResult.Name = "lblFilterResult";
            lblFilterResult.Size = new Size(0, 20);
            lblFilterResult.TabIndex = 3;
            // 
            // splitService
            // 
            splitService.Dock = DockStyle.Fill;
            splitService.Location = new Point(8, 105);
            splitService.Margin = new Padding(3, 4, 3, 4);
            splitService.Name = "splitService";
            splitService.Orientation = Orientation.Horizontal;
            // 
            // splitService.Panel1
            // 
            splitService.Panel1.Controls.Add(dgvEntities);
            // 
            // splitService.Panel2
            // 
            splitService.Panel2.Controls.Add(grpMetadata);
            splitService.Size = new Size(1191, 428);
            splitService.SplitterDistance = 250;
            splitService.SplitterWidth = 5;
            splitService.TabIndex = 2;
            // 
            // dgvEntities
            // 
            dgvEntities.AllowUserToAddRows = false;
            dgvEntities.AllowUserToDeleteRows = false;
            dgvEntities.AllowUserToResizeRows = false;
            dgvEntities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEntities.BackgroundColor = SystemColors.Window;
            dgvEntities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEntities.Dock = DockStyle.Fill;
            dgvEntities.Location = new Point(0, 0);
            dgvEntities.Margin = new Padding(3, 4, 3, 4);
            dgvEntities.MultiSelect = false;
            dgvEntities.Name = "dgvEntities";
            dgvEntities.ReadOnly = true;
            dgvEntities.RowHeadersVisible = false;
            dgvEntities.RowHeadersWidth = 51;
            dgvEntities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEntities.Size = new Size(1191, 250);
            dgvEntities.TabIndex = 0;
            dgvEntities.CellDoubleClick += dgvEntities_CellDoubleClick;
            // 
            // grpMetadata
            // 
            grpMetadata.Controls.Add(txtMetadata);
            grpMetadata.Dock = DockStyle.Fill;
            grpMetadata.Location = new Point(0, 0);
            grpMetadata.Margin = new Padding(3, 4, 3, 4);
            grpMetadata.Name = "grpMetadata";
            grpMetadata.Padding = new Padding(7, 3, 7, 8);
            grpMetadata.Size = new Size(1191, 173);
            grpMetadata.TabIndex = 0;
            grpMetadata.TabStop = false;
            grpMetadata.Text = "ПР4. Метаданные столбцов, прочитанные Reflection из атрибутов модели";
            // 
            // txtMetadata
            // 
            txtMetadata.BackColor = SystemColors.Window;
            txtMetadata.Dock = DockStyle.Fill;
            txtMetadata.Font = new Font("Consolas", 9F);
            txtMetadata.Location = new Point(7, 23);
            txtMetadata.Margin = new Padding(3, 4, 3, 4);
            txtMetadata.Multiline = true;
            txtMetadata.Name = "txtMetadata";
            txtMetadata.ReadOnly = true;
            txtMetadata.ScrollBars = ScrollBars.Both;
            txtMetadata.Size = new Size(1177, 142);
            txtMetadata.TabIndex = 0;
            txtMetadata.WordWrap = false;
            // 
            // grpMessages
            // 
            grpMessages.Controls.Add(txtMessages);
            grpMessages.Dock = DockStyle.Fill;
            grpMessages.Location = new Point(9, 902);
            grpMessages.Margin = new Padding(0);
            grpMessages.Name = "grpMessages";
            grpMessages.Padding = new Padding(9, 5, 9, 11);
            grpMessages.Size = new Size(1221, 128);
            grpMessages.TabIndex = 3;
            grpMessages.TabStop = false;
            grpMessages.Text = "Сообщения";
            // 
            // txtMessages
            // 
            txtMessages.BackColor = SystemColors.Window;
            txtMessages.Dock = DockStyle.Fill;
            txtMessages.Location = new Point(9, 25);
            txtMessages.Margin = new Padding(3, 4, 3, 4);
            txtMessages.Multiline = true;
            txtMessages.Name = "txtMessages";
            txtMessages.ReadOnly = true;
            txtMessages.ScrollBars = ScrollBars.Vertical;
            txtMessages.Size = new Size(1203, 92);
            txtMessages.TabIndex = 0;
            txtMessages.TabStop = false;
            txtMessages.Text = "Выберите файл тренировки (Suunto JSON или Garmin FIT) с помощью кнопки «Открыть файл тренировки...».";
            // 
            // openFileDialog
            // 
            openFileDialog.DefaultExt = "json";
            openFileDialog.Filter = "Файлы тренировок (*.json;*.fit)|*.json;*.fit";
            openFileDialog.Title = "Выберите файл тренировки Suunto";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1239, 1041);
            Controls.Add(tableMain);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 838);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Suunto – анализ дистанции по кругам (вариант 9; ПР2: БД; ПР3: Service<T>; ПР4: атрибуты + Reflection)";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)lapRowBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)lapBindingSource).EndInit();
            tableMain.ResumeLayout(false);
            tableMain.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelDb.ResumeLayout(false);
            panelDb.PerformLayout();
            grpInfo.ResumeLayout(false);
            grpInfo.PerformLayout();
            tableInfo.ResumeLayout(false);
            tableInfo.PerformLayout();
            tabMain.ResumeLayout(false);
            tabLaps.ResumeLayout(false);
            grpLaps.ResumeLayout(false);
            tableLaps.ResumeLayout(false);
            tableLaps.PerformLayout();
            panelLapFilter.ResumeLayout(false);
            panelLapFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLaps).EndInit();
            tabService.ResumeLayout(false);
            tableService.ResumeLayout(false);
            tableService.PerformLayout();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMinDistance).EndInit();
            panelFind.ResumeLayout(false);
            panelFind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFindId).EndInit();
            splitService.Panel1.ResumeLayout(false);
            splitService.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitService).EndInit();
            splitService.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEntities).EndInit();
            grpMetadata.ResumeLayout(false);
            grpMetadata.PerformLayout();
            grpMessages.ResumeLayout(false);
            grpMessages.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableMain;
        private FlowLayoutPanel panelTop;
        private Button btnOpenFile;
        private Label lblFileCaption;
        private Label lblFileName;
        private Button btnSaveToDb;
        private Label lblDataSource;
        private FlowLayoutPanel panelDb;
        private Label lblSavedCaption;
        private ComboBox cmbSavedWorkouts;
        private Button btnLoadFromDb;
        private GroupBox grpInfo;
        private TableLayoutPanel tableInfo;
        private Label lblActivityCaption;
        private Label lblActivity;
        private Label lblDateCaption;
        private Label lblDate;
        private Label lblDurationCaption;
        private Label lblDuration;
        private Label lblDistanceCaption;
        private Label lblDistance;
        private Label lblEnergyCaption;
        private Label lblEnergy;
        private Label lblStepsCaption;
        private Label lblSteps;
        private Label lblAscentCaption;
        private Label lblAscent;
        private Label lblHrCaption;
        private Label lblHr;
        private Label lblSpeedCaption;
        private Label lblSpeed;
        private Label lblDeviceCaption;
        private Label lblDevice;
        private TabControl tabMain;
        private TabPage tabLaps;
        private TabPage tabService;
        private TableLayoutPanel tableService;
        private FlowLayoutPanel panelFilter;
        private Label lblEntityCaption;
        private ComboBox cmbEntityType;
        private Label lblFilterCaption;
        private ComboBox cmbFilter;
        private Label lblMinDistance;
        private NumericUpDown numMinDistance;
        private Button btnApplyFilter;
        private FlowLayoutPanel panelFind;
        private Label lblFindCaption;
        private NumericUpDown numFindId;
        private Button btnFindById;
        private Label lblFilterResult;
        private SplitContainer splitService;
        private DataGridView dgvEntities;
        private GroupBox grpMetadata;
        private TextBox txtMetadata;
        private BindingSource lapRowBindingSource;
        private BindingSource workoutBindingSource;
        private BindingSource lapBindingSource;
        private GroupBox grpLaps;
        private TableLayoutPanel tableLaps;
        private FlowLayoutPanel panelLapFilter;
        private Label lblLapFilterCaption;
        private ComboBox cmbLapFilter;
        private Label lblSummary;
        private DataGridView dgvLaps;
        private GroupBox grpMessages;
        private TextBox txtMessages;
        private OpenFileDialog openFileDialog;
    }
}
