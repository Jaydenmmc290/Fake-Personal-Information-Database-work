using System;
using System.Windows.Forms;

namespace Databasework
{
    partial class Form1
    {
        
        // Required designer variable.
        
        private System.ComponentModel.IContainer components = null;

        
        // Clean up any resources being used.
       
        // <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

       
        
      
      
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripStatusLabelRecords = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelConnection = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.timerAutoRefresh = new System.Windows.Forms.Timer(this.components);
            this.toolStripBtnNew = new System.Windows.Forms.ToolStripButton();
            this.toolStripBtnDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripBtnRefresh = new System.Windows.Forms.ToolStripButton();
            this.toolStripBtnExport = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripBtnStats = new System.Windows.Forms.ToolStripButton();
            this.toolStripBtnSettings = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLblTheme = new System.Windows.Forms.ToolStripLabel();
            this.toolStripBtnDarkMode = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripBtnSave = new System.Windows.Forms.ToolStripButton();
            this.tabPageAdvanced = new System.Windows.Forms.TabPage();
            this.groupBoxDatabase = new System.Windows.Forms.GroupBox();
            this.btnInitDB = new System.Windows.Forms.Button();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnViewLogs = new System.Windows.Forms.Button();
            this.groupBoxSettings = new System.Windows.Forms.GroupBox();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.numericAutoRefresh = new System.Windows.Forms.NumericUpDown();
            this.lblAutoRefreshSeconds = new System.Windows.Forms.Label();
            this.chkConfirmDelete = new System.Windows.Forms.CheckBox();
            this.chkConfirmUpdate = new System.Windows.Forms.CheckBox();
            this.groupBoxPerformance = new System.Windows.Forms.GroupBox();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.numericPageSize = new System.Windows.Forms.NumericUpDown();
            this.chkEnablePaging = new System.Windows.Forms.CheckBox();
            this.btnFirstPage = new System.Windows.Forms.Button();
            this.btnPrevPage = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.btnNextPage = new System.Windows.Forms.Button();
            this.btnLastPage = new System.Windows.Forms.Button();
            this.tabPageBulkOps = new System.Windows.Forms.TabPage();
            this.groupBoxImport = new System.Windows.Forms.GroupBox();
            this.btnImportCSV = new System.Windows.Forms.Button();
            this.btnImportExcel = new System.Windows.Forms.Button();
            this.txtImportFile = new System.Windows.Forms.TextBox();
            this.btnBrowseImport = new System.Windows.Forms.Button();
            this.groupBoxExport = new System.Windows.Forms.GroupBox();
            this.btnExportXml = new System.Windows.Forms.Button();
            this.btnExportJson = new System.Windows.Forms.Button();
            this.btnExportCSV = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportPDF = new System.Windows.Forms.Button();
            this.chkExportFiltered = new System.Windows.Forms.CheckBox();
            this.groupBoxBulkDelete = new System.Windows.Forms.GroupBox();
            this.btnBulkDeleteOlderThan = new System.Windows.Forms.Button();
            this.numericUpDownAge = new System.Windows.Forms.NumericUpDown();
            this.lblBulkDeleteAge = new System.Windows.Forms.Label();
            this.groupBoxBackup = new System.Windows.Forms.GroupBox();
            this.btnBackupData = new System.Windows.Forms.Button();
            this.btnRestoreData = new System.Windows.Forms.Button();
            this.txtBackupPath = new System.Windows.Forms.TextBox();
            this.btnBrowseBackup = new System.Windows.Forms.Button();
            this.tabPageStatistics = new System.Windows.Forms.TabPage();
            this.chartAgeDistribution = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxStats = new System.Windows.Forms.GroupBox();
            this.lblTotalRecords = new System.Windows.Forms.Label();
            this.lblAvgAge = new System.Windows.Forms.Label();
            this.lblOldestPerson = new System.Windows.Forms.Label();
            this.lblYoungestPerson = new System.Windows.Forms.Label();
            this.lblRecordsThisMonth = new System.Windows.Forms.Label();
            this.lblRecordsThisYear = new System.Windows.Forms.Label();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.lblRecentActivity = new System.Windows.Forms.Label();
            this.listBoxRecentActivity = new System.Windows.Forms.ListBox();
            this.tabPageManage = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblAge = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnGenerateFake = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.chkAdvancedFilter = new System.Windows.Forms.CheckBox();
            this.panelAdvancedFilter = new System.Windows.Forms.Panel();
            this.cboFilterField = new System.Windows.Forms.ComboBox();
            this.cboFilterOperator = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.dvgRecords = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.btnImportJson = new System.Windows.Forms.Button();
            this.btnImportPdf = new System.Windows.Forms.Button();
            this.btnImportXml = new System.Windows.Forms.Button();
            this.btnSmartImport = new System.Windows.Forms.Button();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.tabPageAdvanced.SuspendLayout();
            this.groupBoxDatabase.SuspendLayout();
            this.groupBoxSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericAutoRefresh)).BeginInit();
            this.groupBoxPerformance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericPageSize)).BeginInit();
            this.tabPageBulkOps.SuspendLayout();
            this.groupBoxImport.SuspendLayout();
            this.groupBoxExport.SuspendLayout();
            this.groupBoxBulkDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAge)).BeginInit();
            this.groupBoxBackup.SuspendLayout();
            this.tabPageStatistics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAgeDistribution)).BeginInit();
            this.groupBoxStats.SuspendLayout();
            this.tabPageManage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panelAdvancedFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgRecords)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel,
            this.toolStripProgressBar,
            this.toolStripStatusLabelRecords,
            this.toolStripStatusLabelConnection,
            this.toolStripStatusLabelTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 780);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1400, 24);
            this.statusStrip1.TabIndex = 1;
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(39, 19);
            this.toolStripStatusLabel.Text = "Ready";
            // 
            // toolStripProgressBar
            // 
            this.toolStripProgressBar.Name = "toolStripProgressBar";
            this.toolStripProgressBar.Size = new System.Drawing.Size(200, 18);
            this.toolStripProgressBar.Visible = false;
            // 
            // toolStripStatusLabelRecords
            // 
            this.toolStripStatusLabelRecords.Name = "toolStripStatusLabelRecords";
            this.toolStripStatusLabelRecords.Size = new System.Drawing.Size(1210, 19);
            this.toolStripStatusLabelRecords.Spring = true;
            this.toolStripStatusLabelRecords.Text = "Records: 0";
            this.toolStripStatusLabelRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabelConnection
            // 
            this.toolStripStatusLabelConnection.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.toolStripStatusLabelConnection.Name = "toolStripStatusLabelConnection";
            this.toolStripStatusLabelConnection.Size = new System.Drawing.Size(83, 19);
            this.toolStripStatusLabelConnection.Text = "Disconnected";
            // 
            // toolStripStatusLabelTime
            // 
            this.toolStripStatusLabelTime.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.toolStripStatusLabelTime.Name = "toolStripStatusLabelTime";
            this.toolStripStatusLabelTime.Size = new System.Drawing.Size(53, 19);
            this.toolStripStatusLabelTime.Text = "00:00:00";
            // 
            // timerClock
            // 
            this.timerClock.Enabled = true;
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // timerAutoRefresh
            // 
            this.timerAutoRefresh.Interval = 30000;
            this.timerAutoRefresh.Tick += new System.EventHandler(this.timerAutoRefresh_Tick);
            // 
            // toolStripBtnNew
            // 
            this.toolStripBtnNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripBtnNew.Name = "toolStripBtnNew";
            this.toolStripBtnNew.Size = new System.Drawing.Size(35, 22);
            this.toolStripBtnNew.Text = "New";
            this.toolStripBtnNew.Click += new System.EventHandler(this.toolStripBtnNew_Click);
            // 
            // toolStripBtnDelete
            // 
            this.toolStripBtnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripBtnDelete.Name = "toolStripBtnDelete";
            this.toolStripBtnDelete.Size = new System.Drawing.Size(44, 22);
            this.toolStripBtnDelete.Text = "Delete";
            this.toolStripBtnDelete.Click += new System.EventHandler(this.toolStripBtnDelete_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripBtnRefresh
            // 
            this.toolStripBtnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripBtnRefresh.Name = "toolStripBtnRefresh";
            this.toolStripBtnRefresh.Size = new System.Drawing.Size(50, 22);
            this.toolStripBtnRefresh.Text = "Refresh";
            this.toolStripBtnRefresh.Click += new System.EventHandler(this.toolStripBtnRefresh_Click);
            // 
            // toolStripBtnExport
            // 
            this.toolStripBtnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripBtnExport.Name = "toolStripBtnExport";
            this.toolStripBtnExport.Size = new System.Drawing.Size(44, 22);
            this.toolStripBtnExport.Text = "Export";
            this.toolStripBtnExport.Click += new System.EventHandler(this.toolStripBtnExport_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripBtnStats
            // 
            this.toolStripBtnStats.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripBtnStats.Name = "toolStripBtnStats";
            this.toolStripBtnStats.Size = new System.Drawing.Size(57, 22);
            this.toolStripBtnStats.Text = "Statistics";
            this.toolStripBtnStats.Click += new System.EventHandler(this.toolStripBtnStats_Click);
            // 
            // toolStripBtnSettings
            // 
            this.toolStripBtnSettings.Name = "toolStripBtnSettings";
            this.toolStripBtnSettings.Size = new System.Drawing.Size(53, 22);
            this.toolStripBtnSettings.Text = "Settings";
            this.toolStripBtnSettings.Click += new System.EventHandler(this.toolStripBtnSettings_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripLblTheme
            // 
            this.toolStripLblTheme.Name = "toolStripLblTheme";
            this.toolStripLblTheme.Size = new System.Drawing.Size(47, 22);
            this.toolStripLblTheme.Text = "Theme:";
            // 
            // toolStripBtnDarkMode
            // 
            this.toolStripBtnDarkMode.CheckOnClick = true;
            this.toolStripBtnDarkMode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripBtnDarkMode.Name = "toolStripBtnDarkMode";
            this.toolStripBtnDarkMode.Size = new System.Drawing.Size(69, 22);
            this.toolStripBtnDarkMode.Text = "Dark Mode";
            this.toolStripBtnDarkMode.Click += new System.EventHandler(this.toolStripBtnDarkMode_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripBtnNew,
            this.toolStripBtnSave,
            this.toolStripBtnDelete,
            this.toolStripSeparator1,
            this.toolStripBtnRefresh,
            this.toolStripBtnExport,
            this.toolStripSeparator2,
            this.toolStripBtnStats,
            this.toolStripBtnSettings,
            this.toolStripSeparator3,
            this.toolStripLblTheme,
            this.toolStripBtnDarkMode});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1400, 25);
            this.toolStrip1.TabIndex = 0;
            // 
            // toolStripBtnSave
            // 
            this.toolStripBtnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripBtnSave.Name = "toolStripBtnSave";
            this.toolStripBtnSave.Size = new System.Drawing.Size(35, 22);
            this.toolStripBtnSave.Text = "Save";
            this.toolStripBtnSave.Click += new System.EventHandler(this.toolStripBtnSave_Click);
            // 
            // tabPageAdvanced
            // 
            this.tabPageAdvanced.Controls.Add(this.groupBoxDatabase);
            this.tabPageAdvanced.Controls.Add(this.groupBoxSettings);
            this.tabPageAdvanced.Controls.Add(this.groupBoxPerformance);
            this.tabPageAdvanced.Location = new System.Drawing.Point(4, 22);
            this.tabPageAdvanced.Name = "tabPageAdvanced";
            this.tabPageAdvanced.Size = new System.Drawing.Size(1392, 729);
            this.tabPageAdvanced.TabIndex = 3;
            this.tabPageAdvanced.Text = "Advanced Settings";
            this.tabPageAdvanced.UseVisualStyleBackColor = true;
            // 
            // groupBoxDatabase
            // 
            this.groupBoxDatabase.Controls.Add(this.btnInitDB);
            this.groupBoxDatabase.Controls.Add(this.btnTestConnection);
            this.groupBoxDatabase.Controls.Add(this.btnViewLogs);
            this.groupBoxDatabase.Location = new System.Drawing.Point(20, 20);
            this.groupBoxDatabase.Name = "groupBoxDatabase";
            this.groupBoxDatabase.Size = new System.Drawing.Size(650, 150);
            this.groupBoxDatabase.TabIndex = 0;
            this.groupBoxDatabase.TabStop = false;
            this.groupBoxDatabase.Text = "🗄️ Database Management";
            this.groupBoxDatabase.Enter += new System.EventHandler(this.groupBoxDatabase_Enter);
            // 
            // btnInitDB
            // 
            this.btnInitDB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnInitDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInitDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnInitDB.ForeColor = System.Drawing.Color.White;
            this.btnInitDB.Location = new System.Drawing.Point(20, 40);
            this.btnInitDB.Name = "btnInitDB";
            this.btnInitDB.Size = new System.Drawing.Size(180, 45);
            this.btnInitDB.TabIndex = 0;
            this.btnInitDB.Text = "Initialize Database";
            this.btnInitDB.UseVisualStyleBackColor = false;
            this.btnInitDB.Click += new System.EventHandler(this.btnInitDB_Click);
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestConnection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnTestConnection.ForeColor = System.Drawing.Color.White;
            this.btnTestConnection.Location = new System.Drawing.Point(220, 40);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(180, 45);
            this.btnTestConnection.TabIndex = 1;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = false;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // btnViewLogs
            // 
            this.btnViewLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnViewLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewLogs.ForeColor = System.Drawing.Color.White;
            this.btnViewLogs.Location = new System.Drawing.Point(420, 40);
            this.btnViewLogs.Name = "btnViewLogs";
            this.btnViewLogs.Size = new System.Drawing.Size(180, 45);
            this.btnViewLogs.TabIndex = 2;
            this.btnViewLogs.Text = "View Logs";
            this.btnViewLogs.UseVisualStyleBackColor = false;
            this.btnViewLogs.Click += new System.EventHandler(this.btnViewLogs_Click);
            // 
            // groupBoxSettings
            // 
            this.groupBoxSettings.Controls.Add(this.chkAutoRefresh);
            this.groupBoxSettings.Controls.Add(this.numericAutoRefresh);
            this.groupBoxSettings.Controls.Add(this.lblAutoRefreshSeconds);
            this.groupBoxSettings.Controls.Add(this.chkConfirmDelete);
            this.groupBoxSettings.Controls.Add(this.chkConfirmUpdate);
            this.groupBoxSettings.Location = new System.Drawing.Point(700, 20);
            this.groupBoxSettings.Name = "groupBoxSettings";
            this.groupBoxSettings.Size = new System.Drawing.Size(650, 150);
            this.groupBoxSettings.TabIndex = 1;
            this.groupBoxSettings.TabStop = false;
            this.groupBoxSettings.Text = "⚙️ Application Settings";
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Location = new System.Drawing.Point(20, 40);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(136, 17);
            this.chkAutoRefresh.TabIndex = 0;
            this.chkAutoRefresh.Text = "Auto-refresh data every";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            // 
            // numericAutoRefresh
            // 
            this.numericAutoRefresh.Enabled = false;
            this.numericAutoRefresh.Location = new System.Drawing.Point(180, 39);
            this.numericAutoRefresh.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numericAutoRefresh.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericAutoRefresh.Name = "numericAutoRefresh";
            this.numericAutoRefresh.Size = new System.Drawing.Size(60, 20);
            this.numericAutoRefresh.TabIndex = 1;
            this.numericAutoRefresh.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblAutoRefreshSeconds
            // 
            this.lblAutoRefreshSeconds.AutoSize = true;
            this.lblAutoRefreshSeconds.Location = new System.Drawing.Point(250, 42);
            this.lblAutoRefreshSeconds.Name = "lblAutoRefreshSeconds";
            this.lblAutoRefreshSeconds.Size = new System.Drawing.Size(47, 13);
            this.lblAutoRefreshSeconds.TabIndex = 2;
            this.lblAutoRefreshSeconds.Text = "seconds";
            // 
            // chkConfirmDelete
            // 
            this.chkConfirmDelete.AutoSize = true;
            this.chkConfirmDelete.Checked = true;
            this.chkConfirmDelete.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConfirmDelete.Location = new System.Drawing.Point(20, 80);
            this.chkConfirmDelete.Name = "chkConfirmDelete";
            this.chkConfirmDelete.Size = new System.Drawing.Size(172, 17);
            this.chkConfirmDelete.TabIndex = 3;
            this.chkConfirmDelete.Text = "Confirm before deleting records";
            this.chkConfirmDelete.UseVisualStyleBackColor = true;
            // 
            // chkConfirmUpdate
            // 
            this.chkConfirmUpdate.AutoSize = true;
            this.chkConfirmUpdate.Location = new System.Drawing.Point(20, 110);
            this.chkConfirmUpdate.Name = "chkConfirmUpdate";
            this.chkConfirmUpdate.Size = new System.Drawing.Size(176, 17);
            this.chkConfirmUpdate.TabIndex = 4;
            this.chkConfirmUpdate.Text = "Confirm before updating records";
            this.chkConfirmUpdate.UseVisualStyleBackColor = true;
            // 
            // groupBoxPerformance
            // 
            this.groupBoxPerformance.Controls.Add(this.lblPageSize);
            this.groupBoxPerformance.Controls.Add(this.numericPageSize);
            this.groupBoxPerformance.Controls.Add(this.chkEnablePaging);
            this.groupBoxPerformance.Controls.Add(this.btnFirstPage);
            this.groupBoxPerformance.Controls.Add(this.btnPrevPage);
            this.groupBoxPerformance.Controls.Add(this.lblPageInfo);
            this.groupBoxPerformance.Controls.Add(this.btnNextPage);
            this.groupBoxPerformance.Controls.Add(this.btnLastPage);
            this.groupBoxPerformance.Location = new System.Drawing.Point(20, 190);
            this.groupBoxPerformance.Name = "groupBoxPerformance";
            this.groupBoxPerformance.Size = new System.Drawing.Size(650, 180);
            this.groupBoxPerformance.TabIndex = 2;
            this.groupBoxPerformance.TabStop = false;
            this.groupBoxPerformance.Text = "⚡ Performance & Pagination";
            // 
            // lblPageSize
            // 
            this.lblPageSize.AutoSize = true;
            this.lblPageSize.Location = new System.Drawing.Point(180, 42);
            this.lblPageSize.Name = "lblPageSize";
            this.lblPageSize.Size = new System.Drawing.Size(95, 13);
            this.lblPageSize.TabIndex = 0;
            this.lblPageSize.Text = "Records per page:";
            // 
            // numericPageSize
            // 
            this.numericPageSize.Enabled = false;
            this.numericPageSize.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericPageSize.Location = new System.Drawing.Point(300, 39);
            this.numericPageSize.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericPageSize.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericPageSize.Name = "numericPageSize";
            this.numericPageSize.Size = new System.Drawing.Size(80, 20);
            this.numericPageSize.TabIndex = 1;
            this.numericPageSize.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // chkEnablePaging
            // 
            this.chkEnablePaging.AutoSize = true;
            this.chkEnablePaging.Location = new System.Drawing.Point(20, 40);
            this.chkEnablePaging.Name = "chkEnablePaging";
            this.chkEnablePaging.Size = new System.Drawing.Size(95, 17);
            this.chkEnablePaging.TabIndex = 2;
            this.chkEnablePaging.Text = "Enable Paging";
            this.chkEnablePaging.UseVisualStyleBackColor = true;
            this.chkEnablePaging.CheckedChanged += new System.EventHandler(this.chkEnablePaging_CheckedChanged);
            // 
            // btnFirstPage
            // 
            this.btnFirstPage.Enabled = false;
            this.btnFirstPage.Location = new System.Drawing.Point(20, 90);
            this.btnFirstPage.Name = "btnFirstPage";
            this.btnFirstPage.Size = new System.Drawing.Size(80, 35);
            this.btnFirstPage.TabIndex = 3;
            this.btnFirstPage.Text = "⏮ First";
            this.btnFirstPage.UseVisualStyleBackColor = true;
            this.btnFirstPage.Click += new System.EventHandler(this.btnFirstPage_Click);
            // 
            // btnPrevPage
            // 
            this.btnPrevPage.Enabled = false;
            this.btnPrevPage.Location = new System.Drawing.Point(110, 90);
            this.btnPrevPage.Name = "btnPrevPage";
            this.btnPrevPage.Size = new System.Drawing.Size(80, 35);
            this.btnPrevPage.TabIndex = 4;
            this.btnPrevPage.Text = "◀ Prev";
            this.btnPrevPage.UseVisualStyleBackColor = true;
            this.btnPrevPage.Click += new System.EventHandler(this.btnPrevPage_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblPageInfo.Location = new System.Drawing.Point(210, 98);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(80, 15);
            this.lblPageInfo.TabIndex = 5;
            this.lblPageInfo.Text = "Page 1 of 1";
            // 
            // btnNextPage
            // 
            this.btnNextPage.Enabled = false;
            this.btnNextPage.Location = new System.Drawing.Point(330, 90);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(80, 35);
            this.btnNextPage.TabIndex = 6;
            this.btnNextPage.Text = "Next ▶";
            this.btnNextPage.UseVisualStyleBackColor = true;
            this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);
            // 
            // btnLastPage
            // 
            this.btnLastPage.Enabled = false;
            this.btnLastPage.Location = new System.Drawing.Point(420, 90);
            this.btnLastPage.Name = "btnLastPage";
            this.btnLastPage.Size = new System.Drawing.Size(80, 35);
            this.btnLastPage.TabIndex = 7;
            this.btnLastPage.Text = "Last ⏭";
            this.btnLastPage.UseVisualStyleBackColor = true;
            this.btnLastPage.Click += new System.EventHandler(this.btnLastPage_Click);
            // 
            // tabPageBulkOps
            // 
            this.tabPageBulkOps.Controls.Add(this.groupBoxImport);
            this.tabPageBulkOps.Controls.Add(this.groupBoxExport);
            this.tabPageBulkOps.Controls.Add(this.groupBoxBulkDelete);
            this.tabPageBulkOps.Controls.Add(this.groupBoxBackup);
            this.tabPageBulkOps.Location = new System.Drawing.Point(4, 22);
            this.tabPageBulkOps.Name = "tabPageBulkOps";
            this.tabPageBulkOps.Size = new System.Drawing.Size(1392, 729);
            this.tabPageBulkOps.TabIndex = 2;
            this.tabPageBulkOps.Text = "Bulk Operations";
            this.tabPageBulkOps.UseVisualStyleBackColor = true;
            // 
            // groupBoxImport
            // 
            this.groupBoxImport.Controls.Add(this.btnSmartImport);
            this.groupBoxImport.Controls.Add(this.btnImportXml);
            this.groupBoxImport.Controls.Add(this.btnImportPdf);
            this.groupBoxImport.Controls.Add(this.btnImportJson);
            this.groupBoxImport.Controls.Add(this.btnImportCSV);
            this.groupBoxImport.Controls.Add(this.btnImportExcel);
            this.groupBoxImport.Controls.Add(this.txtImportFile);
            this.groupBoxImport.Controls.Add(this.btnBrowseImport);
            this.groupBoxImport.Location = new System.Drawing.Point(20, 20);
            this.groupBoxImport.Name = "groupBoxImport";
            this.groupBoxImport.Size = new System.Drawing.Size(650, 207);
            this.groupBoxImport.TabIndex = 0;
            this.groupBoxImport.TabStop = false;
            this.groupBoxImport.Text = "📥 Import Data";
            // 
            // btnImportCSV
            // 
            this.btnImportCSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnImportCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportCSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportCSV.ForeColor = System.Drawing.Color.White;
            this.btnImportCSV.Location = new System.Drawing.Point(20, 90);
            this.btnImportCSV.Name = "btnImportCSV";
            this.btnImportCSV.Size = new System.Drawing.Size(150, 40);
            this.btnImportCSV.TabIndex = 0;
            this.btnImportCSV.Text = "Import from CSV";
            this.btnImportCSV.UseVisualStyleBackColor = false;
            this.btnImportCSV.Click += new System.EventHandler(this.btnImportCSV_Click);
            // 
            // btnImportExcel
            // 
            this.btnImportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnImportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportExcel.ForeColor = System.Drawing.Color.White;
            this.btnImportExcel.Location = new System.Drawing.Point(180, 90);
            this.btnImportExcel.Name = "btnImportExcel";
            this.btnImportExcel.Size = new System.Drawing.Size(150, 40);
            this.btnImportExcel.TabIndex = 1;
            this.btnImportExcel.Text = "Import from Excel";
            this.btnImportExcel.UseVisualStyleBackColor = false;
            this.btnImportExcel.Click += new System.EventHandler(this.btnImportExcel_Click);
            // 
            // txtImportFile
            // 
            this.txtImportFile.Location = new System.Drawing.Point(20, 40);
            this.txtImportFile.Name = "txtImportFile";
            this.txtImportFile.ReadOnly = true;
            this.txtImportFile.Size = new System.Drawing.Size(480, 20);
            this.txtImportFile.TabIndex = 2;
            // 
            // btnBrowseImport
            // 
            this.btnBrowseImport.Location = new System.Drawing.Point(510, 38);
            this.btnBrowseImport.Name = "btnBrowseImport";
            this.btnBrowseImport.Size = new System.Drawing.Size(100, 27);
            this.btnBrowseImport.TabIndex = 3;
            this.btnBrowseImport.Text = "Browse...";
            this.btnBrowseImport.UseVisualStyleBackColor = true;
            this.btnBrowseImport.Click += new System.EventHandler(this.btnBrowseImport_Click);
            // 
            // groupBoxExport
            // 
            this.groupBoxExport.Controls.Add(this.btnExportXml);
            this.groupBoxExport.Controls.Add(this.btnExportJson);
            this.groupBoxExport.Controls.Add(this.btnExportCSV);
            this.groupBoxExport.Controls.Add(this.btnExportExcel);
            this.groupBoxExport.Controls.Add(this.btnExportPDF);
            this.groupBoxExport.Controls.Add(this.chkExportFiltered);
            this.groupBoxExport.Location = new System.Drawing.Point(700, 20);
            this.groupBoxExport.Name = "groupBoxExport";
            this.groupBoxExport.Size = new System.Drawing.Size(650, 182);
            this.groupBoxExport.TabIndex = 1;
            this.groupBoxExport.TabStop = false;
            this.groupBoxExport.Text = "📤 Export Data";
            // 
            // btnExportXml
            // 
            this.btnExportXml.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnExportXml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportXml.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportXml.ForeColor = System.Drawing.Color.White;
            this.btnExportXml.Location = new System.Drawing.Point(180, 90);
            this.btnExportXml.Name = "btnExportXml";
            this.btnExportXml.Size = new System.Drawing.Size(150, 40);
            this.btnExportXml.TabIndex = 5;
            this.btnExportXml.Text = "Export to XML";
            this.btnExportXml.UseVisualStyleBackColor = false;
            this.btnExportXml.Click += new System.EventHandler(this.btnExportXml_Click);
            // 
            // btnExportJson
            // 
            this.btnExportJson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnExportJson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportJson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportJson.ForeColor = System.Drawing.Color.White;
            this.btnExportJson.Location = new System.Drawing.Point(20, 90);
            this.btnExportJson.Name = "btnExportJson";
            this.btnExportJson.Size = new System.Drawing.Size(150, 40);
            this.btnExportJson.TabIndex = 4;
            this.btnExportJson.Text = "Export to JSON";
            this.btnExportJson.UseVisualStyleBackColor = false;
            this.btnExportJson.Click += new System.EventHandler(this.btnExportJson_Click);
            // 
            // btnExportCSV
            // 
            this.btnExportCSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnExportCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportCSV.ForeColor = System.Drawing.Color.White;
            this.btnExportCSV.Location = new System.Drawing.Point(20, 40);
            this.btnExportCSV.Name = "btnExportCSV";
            this.btnExportCSV.Size = new System.Drawing.Size(150, 40);
            this.btnExportCSV.TabIndex = 0;
            this.btnExportCSV.Text = "Export to CSV";
            this.btnExportCSV.UseVisualStyleBackColor = false;
            this.btnExportCSV.Click += new System.EventHandler(this.btnExportCSV_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(180, 40);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(150, 40);
            this.btnExportExcel.TabIndex = 1;
            this.btnExportExcel.Text = "Export to Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnExportPDF
            // 
            this.btnExportPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnExportPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportPDF.ForeColor = System.Drawing.Color.White;
            this.btnExportPDF.Location = new System.Drawing.Point(340, 40);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.Size = new System.Drawing.Size(150, 40);
            this.btnExportPDF.TabIndex = 2;
            this.btnExportPDF.Text = "Export to PDF";
            this.btnExportPDF.UseVisualStyleBackColor = false;
            this.btnExportPDF.Click += new System.EventHandler(this.btnExportPDF_Click);
            // 
            // chkExportFiltered
            // 
            this.chkExportFiltered.Location = new System.Drawing.Point(0, 0);
            this.chkExportFiltered.Name = "chkExportFiltered";
            this.chkExportFiltered.Size = new System.Drawing.Size(104, 24);
            this.chkExportFiltered.TabIndex = 6;
            // 
            // groupBoxBulkDelete
            // 
            this.groupBoxBulkDelete.Controls.Add(this.btnBulkDeleteOlderThan);
            this.groupBoxBulkDelete.Controls.Add(this.numericUpDownAge);
            this.groupBoxBulkDelete.Controls.Add(this.lblBulkDeleteAge);
            this.groupBoxBulkDelete.Location = new System.Drawing.Point(20, 242);
            this.groupBoxBulkDelete.Name = "groupBoxBulkDelete";
            this.groupBoxBulkDelete.Size = new System.Drawing.Size(650, 150);
            this.groupBoxBulkDelete.TabIndex = 2;
            this.groupBoxBulkDelete.TabStop = false;
            this.groupBoxBulkDelete.Text = "🗑️ Bulk Delete";
            // 
            // btnBulkDeleteOlderThan
            // 
            this.btnBulkDeleteOlderThan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnBulkDeleteOlderThan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBulkDeleteOlderThan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnBulkDeleteOlderThan.ForeColor = System.Drawing.Color.White;
            this.btnBulkDeleteOlderThan.Location = new System.Drawing.Point(280, 40);
            this.btnBulkDeleteOlderThan.Name = "btnBulkDeleteOlderThan";
            this.btnBulkDeleteOlderThan.Size = new System.Drawing.Size(180, 40);
            this.btnBulkDeleteOlderThan.TabIndex = 0;
            this.btnBulkDeleteOlderThan.Text = "Delete Records";
            this.btnBulkDeleteOlderThan.UseVisualStyleBackColor = false;
            this.btnBulkDeleteOlderThan.Click += new System.EventHandler(this.btnBulkDeleteOlderThan_Click);
            // 
            // numericUpDownAge
            // 
            this.numericUpDownAge.Location = new System.Drawing.Point(180, 50);
            this.numericUpDownAge.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.numericUpDownAge.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownAge.Name = "numericUpDownAge";
            this.numericUpDownAge.Size = new System.Drawing.Size(80, 20);
            this.numericUpDownAge.TabIndex = 1;
            this.numericUpDownAge.Value = new decimal(new int[] {
            65,
            0,
            0,
            0});
            // 
            // lblBulkDeleteAge
            // 
            this.lblBulkDeleteAge.AutoSize = true;
            this.lblBulkDeleteAge.Location = new System.Drawing.Point(20, 52);
            this.lblBulkDeleteAge.Name = "lblBulkDeleteAge";
            this.lblBulkDeleteAge.Size = new System.Drawing.Size(126, 13);
            this.lblBulkDeleteAge.TabIndex = 2;
            this.lblBulkDeleteAge.Text = "Delete people older than:";
            // 
            // groupBoxBackup
            // 
            this.groupBoxBackup.Controls.Add(this.btnBackupData);
            this.groupBoxBackup.Controls.Add(this.btnRestoreData);
            this.groupBoxBackup.Controls.Add(this.txtBackupPath);
            this.groupBoxBackup.Controls.Add(this.btnBrowseBackup);
            this.groupBoxBackup.Location = new System.Drawing.Point(700, 242);
            this.groupBoxBackup.Name = "groupBoxBackup";
            this.groupBoxBackup.Size = new System.Drawing.Size(650, 150);
            this.groupBoxBackup.TabIndex = 3;
            this.groupBoxBackup.TabStop = false;
            this.groupBoxBackup.Enter += new System.EventHandler(this.groupBoxBackup_Enter);
            // 
            // btnBackupData
            // 
            this.btnBackupData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnBackupData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackupData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnBackupData.Location = new System.Drawing.Point(20, 90);
            this.btnBackupData.Name = "btnBackupData";
            this.btnBackupData.Size = new System.Drawing.Size(150, 40);
            this.btnBackupData.TabIndex = 0;
            this.btnBackupData.Text = "Backup Now";
            this.btnBackupData.UseVisualStyleBackColor = false;
            this.btnBackupData.Click += new System.EventHandler(this.btnBackupData_Click);
            // 
            // btnRestoreData
            // 
            this.btnRestoreData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnRestoreData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestoreData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnRestoreData.Location = new System.Drawing.Point(180, 90);
            this.btnRestoreData.Name = "btnRestoreData";
            this.btnRestoreData.Size = new System.Drawing.Size(150, 40);
            this.btnRestoreData.TabIndex = 1;
            this.btnRestoreData.Text = "Restore Data";
            this.btnRestoreData.UseVisualStyleBackColor = false;
            this.btnRestoreData.Click += new System.EventHandler(this.btnRestoreData_Click);
            // 
            // txtBackupPath
            // 
            this.txtBackupPath.Location = new System.Drawing.Point(20, 40);
            this.txtBackupPath.Name = "txtBackupPath";
            this.txtBackupPath.ReadOnly = true;
            this.txtBackupPath.Size = new System.Drawing.Size(480, 20);
            this.txtBackupPath.TabIndex = 2;
            // 
            // btnBrowseBackup
            // 
            this.btnBrowseBackup.Location = new System.Drawing.Point(510, 38);
            this.btnBrowseBackup.Name = "btnBrowseBackup";
            this.btnBrowseBackup.Size = new System.Drawing.Size(100, 27);
            this.btnBrowseBackup.TabIndex = 3;
            this.btnBrowseBackup.Text = "Browse...";
            this.btnBrowseBackup.UseVisualStyleBackColor = true;
            this.btnBrowseBackup.Click += new System.EventHandler(this.btnBrowseBackup_Click);
            // 
            // tabPageStatistics
            // 
            this.tabPageStatistics.Controls.Add(this.chartAgeDistribution);
            this.tabPageStatistics.Controls.Add(this.groupBoxStats);
            this.tabPageStatistics.Controls.Add(this.lblRecentActivity);
            this.tabPageStatistics.Controls.Add(this.listBoxRecentActivity);
            this.tabPageStatistics.Location = new System.Drawing.Point(4, 22);
            this.tabPageStatistics.Name = "tabPageStatistics";
            this.tabPageStatistics.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageStatistics.Size = new System.Drawing.Size(1392, 729);
            this.tabPageStatistics.TabIndex = 1;
            this.tabPageStatistics.Text = "Statistics & Reports";
            this.tabPageStatistics.UseVisualStyleBackColor = true;
            // 
            // chartAgeDistribution
            // 
            chartArea1.Name = "ChartArea1";
            this.chartAgeDistribution.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartAgeDistribution.Legends.Add(legend1);
            this.chartAgeDistribution.Location = new System.Drawing.Point(20, 20);
            this.chartAgeDistribution.Name = "chartAgeDistribution";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Age Groups";
            this.chartAgeDistribution.Series.Add(series1);
            this.chartAgeDistribution.Size = new System.Drawing.Size(800, 400);
            this.chartAgeDistribution.TabIndex = 0;
            this.chartAgeDistribution.Text = "Age Distribution";
            // 
            // groupBoxStats
            // 
            this.groupBoxStats.Controls.Add(this.lblTotalRecords);
            this.groupBoxStats.Controls.Add(this.lblAvgAge);
            this.groupBoxStats.Controls.Add(this.lblOldestPerson);
            this.groupBoxStats.Controls.Add(this.lblYoungestPerson);
            this.groupBoxStats.Controls.Add(this.lblRecordsThisMonth);
            this.groupBoxStats.Controls.Add(this.lblRecordsThisYear);
            this.groupBoxStats.Controls.Add(this.btnRefreshStats);
            this.groupBoxStats.Location = new System.Drawing.Point(840, 20);
            this.groupBoxStats.Name = "groupBoxStats";
            this.groupBoxStats.Size = new System.Drawing.Size(530, 400);
            this.groupBoxStats.TabIndex = 1;
            this.groupBoxStats.TabStop = false;
            this.groupBoxStats.Text = "📊 Statistics Summary";
            // 
            // lblTotalRecords
            // 
            this.lblTotalRecords.AutoSize = true;
            this.lblTotalRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalRecords.Location = new System.Drawing.Point(20, 40);
            this.lblTotalRecords.Name = "lblTotalRecords";
            this.lblTotalRecords.Size = new System.Drawing.Size(134, 18);
            this.lblTotalRecords.TabIndex = 0;
            this.lblTotalRecords.Text = "Total Records: 0";
            // 
            // lblAvgAge
            // 
            this.lblAvgAge.AutoSize = true;
            this.lblAvgAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblAvgAge.Location = new System.Drawing.Point(20, 80);
            this.lblAvgAge.Name = "lblAvgAge";
            this.lblAvgAge.Size = new System.Drawing.Size(121, 17);
            this.lblAvgAge.TabIndex = 1;
            this.lblAvgAge.Text = "Average Age: N/A";
            // 
            // lblOldestPerson
            // 
            this.lblOldestPerson.AutoSize = true;
            this.lblOldestPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblOldestPerson.Location = new System.Drawing.Point(20, 120);
            this.lblOldestPerson.Name = "lblOldestPerson";
            this.lblOldestPerson.Size = new System.Drawing.Size(129, 17);
            this.lblOldestPerson.TabIndex = 2;
            this.lblOldestPerson.Text = "Oldest Person: N/A";
            // 
            // lblYoungestPerson
            // 
            this.lblYoungestPerson.AutoSize = true;
            this.lblYoungestPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblYoungestPerson.Location = new System.Drawing.Point(20, 160);
            this.lblYoungestPerson.Name = "lblYoungestPerson";
            this.lblYoungestPerson.Size = new System.Drawing.Size(148, 17);
            this.lblYoungestPerson.TabIndex = 3;
            this.lblYoungestPerson.Text = "Youngest Person: N/A";
            // 
            // lblRecordsThisMonth
            // 
            this.lblRecordsThisMonth.AutoSize = true;
            this.lblRecordsThisMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblRecordsThisMonth.Location = new System.Drawing.Point(20, 200);
            this.lblRecordsThisMonth.Name = "lblRecordsThisMonth";
            this.lblRecordsThisMonth.Size = new System.Drawing.Size(154, 17);
            this.lblRecordsThisMonth.TabIndex = 4;
            this.lblRecordsThisMonth.Text = "Added This Month: N/A";
            // 
            // lblRecordsThisYear
            // 
            this.lblRecordsThisYear.AutoSize = true;
            this.lblRecordsThisYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblRecordsThisYear.Location = new System.Drawing.Point(20, 240);
            this.lblRecordsThisYear.Name = "lblRecordsThisYear";
            this.lblRecordsThisYear.Size = new System.Drawing.Size(145, 17);
            this.lblRecordsThisYear.TabIndex = 5;
            this.lblRecordsThisYear.Text = "Added This Year: N/A";
            // 
            // btnRefreshStats
            // 
            this.btnRefreshStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnRefreshStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshStats.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefreshStats.ForeColor = System.Drawing.Color.White;
            this.btnRefreshStats.Location = new System.Drawing.Point(20, 330);
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Size = new System.Drawing.Size(200, 45);
            this.btnRefreshStats.TabIndex = 6;
            this.btnRefreshStats.Text = "🔄 Refresh Statistics";
            this.btnRefreshStats.UseVisualStyleBackColor = false;
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);
            // 
            // lblRecentActivity
            // 
            this.lblRecentActivity.AutoSize = true;
            this.lblRecentActivity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecentActivity.Location = new System.Drawing.Point(20, 440);
            this.lblRecentActivity.Name = "lblRecentActivity";
            this.lblRecentActivity.Size = new System.Drawing.Size(121, 17);
            this.lblRecentActivity.TabIndex = 2;
            this.lblRecentActivity.Text = "Recent Activity:";
            // 
            // listBoxRecentActivity
            // 
            this.listBoxRecentActivity.FormattingEnabled = true;
            this.listBoxRecentActivity.Location = new System.Drawing.Point(20, 470);
            this.listBoxRecentActivity.Name = "listBoxRecentActivity";
            this.listBoxRecentActivity.Size = new System.Drawing.Size(1350, 225);
            this.listBoxRecentActivity.TabIndex = 3;
            // 
            // tabPageManage
            // 
            this.tabPageManage.Controls.Add(this.splitContainer1);
            this.tabPageManage.Location = new System.Drawing.Point(4, 22);
            this.tabPageManage.Name = "tabPageManage";
            this.tabPageManage.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageManage.Size = new System.Drawing.Size(1392, 729);
            this.tabPageManage.TabIndex = 0;
            this.tabPageManage.Text = "Manage People";
            this.tabPageManage.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer1.Size = new System.Drawing.Size(1386, 723);
            this.splitContainer1.SplitterDistance = 282;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.lblAge);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtEmail);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtPhone);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtAddress);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnGenerateFake);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1386, 282);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Person Details";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(110, 32);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 20);
            this.txtName.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Birthday:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(110, 67);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(250, 20);
            this.dateTimePicker1.TabIndex = 3;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblAge.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblAge.Location = new System.Drawing.Point(370, 70);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(59, 15);
            this.lblAge.TabIndex = 4;
            this.lblAge.Text = "(Age: --)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(110, 102);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 20);
            this.txtEmail.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 140);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Phone:";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(110, 137);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(200, 20);
            this.txtPhone.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 175);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Address:";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(110, 172);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(400, 60);
            this.txtAddress.TabIndex = 10;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(550, 30);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "💾 Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.DarkViolet;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(680, 30);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(120, 40);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "✏️ Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(810, 30);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 40);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.Text = "🗑️ Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(940, 30);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 40);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "🔄 Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnGenerateFake
            // 
            this.btnGenerateFake.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnGenerateFake.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateFake.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnGenerateFake.ForeColor = System.Drawing.Color.White;
            this.btnGenerateFake.Location = new System.Drawing.Point(550, 100);
            this.btnGenerateFake.Name = "btnGenerateFake";
            this.btnGenerateFake.Size = new System.Drawing.Size(180, 40);
            this.btnGenerateFake.TabIndex = 15;
            this.btnGenerateFake.Text = "🎲 Generate Test Data";
            this.btnGenerateFake.UseVisualStyleBackColor = false;
            this.btnGenerateFake.Click += new System.EventHandler(this.btnGenerateFake_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtSearch);
            this.groupBox2.Controls.Add(this.btnSearch);
            this.groupBox2.Controls.Add(this.btnClearFilter);
            this.groupBox2.Controls.Add(this.chkAdvancedFilter);
            this.groupBox2.Controls.Add(this.panelAdvancedFilter);
            this.groupBox2.Controls.Add(this.dvgRecords);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1386, 437);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Records";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(80, 27);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(350, 20);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(440, 25);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 27);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "🔍 Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Location = new System.Drawing.Point(540, 25);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(90, 27);
            this.btnClearFilter.TabIndex = 3;
            this.btnClearFilter.Text = "Clear Filter";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // chkAdvancedFilter
            // 
            this.chkAdvancedFilter.AutoSize = true;
            this.chkAdvancedFilter.Location = new System.Drawing.Point(650, 29);
            this.chkAdvancedFilter.Name = "chkAdvancedFilter";
            this.chkAdvancedFilter.Size = new System.Drawing.Size(100, 17);
            this.chkAdvancedFilter.TabIndex = 4;
            this.chkAdvancedFilter.Text = "Advanced Filter";
            this.chkAdvancedFilter.UseVisualStyleBackColor = true;
            this.chkAdvancedFilter.CheckedChanged += new System.EventHandler(this.chkAdvancedFilter_CheckedChanged);
            // 
            // panelAdvancedFilter
            // 
            this.panelAdvancedFilter.Controls.Add(this.cboFilterField);
            this.panelAdvancedFilter.Controls.Add(this.cboFilterOperator);
            this.panelAdvancedFilter.Controls.Add(this.txtFilterValue);
            this.panelAdvancedFilter.Location = new System.Drawing.Point(80, 55);
            this.panelAdvancedFilter.Name = "panelAdvancedFilter";
            this.panelAdvancedFilter.Size = new System.Drawing.Size(700, 35);
            this.panelAdvancedFilter.TabIndex = 5;
            this.panelAdvancedFilter.Visible = false;
            // 
            // cboFilterField
            // 
            this.cboFilterField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterField.FormattingEnabled = true;
            this.cboFilterField.Items.AddRange(new object[] {
            "Name",
            "Email",
            "Phone",
            "Address",
            "Age"});
            this.cboFilterField.Location = new System.Drawing.Point(0, 5);
            this.cboFilterField.Name = "cboFilterField";
            this.cboFilterField.Size = new System.Drawing.Size(150, 21);
            this.cboFilterField.TabIndex = 0;
            // 
            // cboFilterOperator
            // 
            this.cboFilterOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterOperator.FormattingEnabled = true;
            this.cboFilterOperator.Items.AddRange(new object[] {
            "Contains",
            "Equals",
            "Starts With",
            "Ends With",
            "Greater Than",
            "Less Than"});
            this.cboFilterOperator.Location = new System.Drawing.Point(160, 5);
            this.cboFilterOperator.Name = "cboFilterOperator";
            this.cboFilterOperator.Size = new System.Drawing.Size(150, 21);
            this.cboFilterOperator.TabIndex = 1;
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Location = new System.Drawing.Point(320, 6);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(250, 20);
            this.txtFilterValue.TabIndex = 2;
            // 
            // dvgRecords
            // 
            this.dvgRecords.AllowUserToAddRows = false;
            this.dvgRecords.AllowUserToDeleteRows = false;
            this.dvgRecords.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgRecords.BackgroundColor = System.Drawing.Color.White;
            this.dvgRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgRecords.Location = new System.Drawing.Point(20, 100);
            this.dvgRecords.Name = "dvgRecords";
            this.dvgRecords.ReadOnly = true;
            this.dvgRecords.RowHeadersWidth = 51;
            this.dvgRecords.RowTemplate.Height = 24;
            this.dvgRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgRecords.Size = new System.Drawing.Size(1350, 325);
            this.dvgRecords.TabIndex = 6;
            this.dvgRecords.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgRecords_CellClick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageManage);
            this.tabControl1.Controls.Add(this.tabPageStatistics);
            this.tabControl1.Controls.Add(this.tabPageBulkOps);
            this.tabControl1.Controls.Add(this.tabPageAdvanced);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 25);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1400, 755);
            this.tabControl1.TabIndex = 2;
            // 
            // btnImportJson
            // 
            this.btnImportJson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnImportJson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportJson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportJson.ForeColor = System.Drawing.Color.White;
            this.btnImportJson.Location = new System.Drawing.Point(20, 142);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new System.Drawing.Size(150, 40);
            this.btnImportJson.TabIndex = 4;
            this.btnImportJson.Text = "Import from JSON";
            this.btnImportJson.UseVisualStyleBackColor = false;
            this.btnImportJson.Click += new System.EventHandler(this.btnImportJson_Click);
            // 
            // btnImportPdf
            // 
            this.btnImportPdf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnImportPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportPdf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportPdf.ForeColor = System.Drawing.Color.White;
            this.btnImportPdf.Location = new System.Drawing.Point(336, 90);
            this.btnImportPdf.Name = "btnImportPdf";
            this.btnImportPdf.Size = new System.Drawing.Size(150, 40);
            this.btnImportPdf.TabIndex = 5;
            this.btnImportPdf.Text = "Import from PDF";
            this.btnImportPdf.Click += new System.EventHandler(this.btnImportPdf_Click);
            this.btnImportPdf.UseVisualStyleBackColor = false;
            // 
            // btnImportXml
            // 
            this.btnImportXml.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnImportXml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportXml.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportXml.ForeColor = System.Drawing.Color.White;
            this.btnImportXml.Location = new System.Drawing.Point(180, 142);
            this.btnImportXml.Name = "btnImportXml";
            this.btnImportXml.Size = new System.Drawing.Size(150, 40);
            this.btnImportXml.TabIndex = 6;
            this.btnImportXml.Click += new System.EventHandler(this.btnImportXml_Click);
            this.btnImportXml.Text = "Import from XML";
            this.btnImportXml.UseVisualStyleBackColor = false;
            // 
            // btnSmartImport
            // 
            this.btnSmartImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnSmartImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSmartImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSmartImport.ForeColor = System.Drawing.Color.White;
            this.btnSmartImport.Location = new System.Drawing.Point(336, 142);
            this.btnSmartImport.Name = "btnSmartImport";
            this.btnSmartImport.Size = new System.Drawing.Size(150, 40);
            this.btnSmartImport.Click += new System.EventHandler(this.btnSmartImport_Click);
            this.btnSmartImport.TabIndex = 7;
            this.btnSmartImport.Text = "Auto Detect";
            this.btnSmartImport.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 804);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "People Database Management System - Enhanced Edition";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tabPageAdvanced.ResumeLayout(false);
            this.groupBoxDatabase.ResumeLayout(false);
            this.groupBoxSettings.ResumeLayout(false);
            this.groupBoxSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericAutoRefresh)).EndInit();
            this.groupBoxPerformance.ResumeLayout(false);
            this.groupBoxPerformance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericPageSize)).EndInit();
            this.tabPageBulkOps.ResumeLayout(false);
            this.groupBoxImport.ResumeLayout(false);
            this.groupBoxImport.PerformLayout();
            this.groupBoxExport.ResumeLayout(false);
            this.groupBoxBulkDelete.ResumeLayout(false);
            this.groupBoxBulkDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAge)).EndInit();
            this.groupBoxBackup.ResumeLayout(false);
            this.groupBoxBackup.PerformLayout();
            this.tabPageStatistics.ResumeLayout(false);
            this.tabPageStatistics.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAgeDistribution)).EndInit();
            this.groupBoxStats.ResumeLayout(false);
            this.groupBoxStats.PerformLayout();
            this.tabPageManage.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panelAdvancedFilter.ResumeLayout(false);
            this.panelAdvancedFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgRecords)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        /// <summary>
        /// Event handler for the Export to XML button click.
        /// Exports the current data to an XML file format.
        /// Note: I fixed this - it was throwing NotImplementedException before!
        /// Now it properly calls the ExportToXmlAsync method I already wrote.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private async void btnExportXml_Click(object sender, EventArgs e)
        {
            // Call the async XML export method
            // This will serialize the people data to XML format and save to a file
            // I made sure to use async/await pattern to keep the UI responsive during export
            await ExportToXmlAsync();
        }

        private void groupBoxBackup_Enter(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void groupBoxDatabase_Enter(object sender, EventArgs e)
        {
            logger.Debug("Database Management groupbox entered (focus received)");
        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelRecords;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelConnection;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelTime;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Timer timerAutoRefresh;
        private System.Windows.Forms.ToolStripButton toolStripBtnNew;
        private System.Windows.Forms.ToolStripButton toolStripBtnDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripBtnRefresh;
        private System.Windows.Forms.ToolStripButton toolStripBtnExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripBtnSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripLabel toolStripLblTheme;
        private System.Windows.Forms.ToolStripButton toolStripBtnDarkMode;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripBtnSave;
        private System.Windows.Forms.ToolStripButton toolStripBtnStats;
        private System.Windows.Forms.TabPage tabPageAdvanced;
        private System.Windows.Forms.GroupBox groupBoxDatabase;
        private System.Windows.Forms.Button btnInitDB;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnViewLogs;
        private System.Windows.Forms.GroupBox groupBoxSettings;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.NumericUpDown numericAutoRefresh;
        private System.Windows.Forms.Label lblAutoRefreshSeconds;
        private System.Windows.Forms.CheckBox chkConfirmDelete;
        private System.Windows.Forms.CheckBox chkConfirmUpdate;
        private System.Windows.Forms.GroupBox groupBoxPerformance;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.NumericUpDown numericPageSize;
        private System.Windows.Forms.CheckBox chkEnablePaging;
        private System.Windows.Forms.Button btnFirstPage;
        private System.Windows.Forms.Button btnPrevPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Button btnLastPage;
        private System.Windows.Forms.TabPage tabPageBulkOps;
        private System.Windows.Forms.GroupBox groupBoxImport;
        private System.Windows.Forms.Button btnImportCSV;
        private System.Windows.Forms.Button btnImportExcel;
        private System.Windows.Forms.TextBox txtImportFile;
        private System.Windows.Forms.Button btnBrowseImport;
        private System.Windows.Forms.GroupBox groupBoxExport;
        private System.Windows.Forms.Button btnExportCSV;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnExportPDF;
        private System.Windows.Forms.Button btnExportJson;
        private System.Windows.Forms.Button btnExportXml;
        private System.Windows.Forms.CheckBox chkExportFiltered;
        private System.Windows.Forms.GroupBox groupBoxBulkDelete;
        private System.Windows.Forms.Button btnBulkDeleteOlderThan;
        private System.Windows.Forms.NumericUpDown numericUpDownAge;
        private System.Windows.Forms.Label lblBulkDeleteAge;
        private System.Windows.Forms.GroupBox groupBoxBackup;

        private System.Windows.Forms.Button btnBackupData;
        private System.Windows.Forms.Button btnRestoreData;
        private System.Windows.Forms.TextBox txtBackupPath;
        private System.Windows.Forms.Button btnBrowseBackup;
        private System.Windows.Forms.TabPage tabPageStatistics;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAgeDistribution;
        private System.Windows.Forms.GroupBox groupBoxStats;
        private System.Windows.Forms.Label lblTotalRecords;
        private System.Windows.Forms.Label lblAvgAge;
        private System.Windows.Forms.Label lblOldestPerson;
        private System.Windows.Forms.Label lblYoungestPerson;
        private System.Windows.Forms.Label lblRecordsThisMonth;
        private System.Windows.Forms.Label lblRecordsThisYear;
        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.Label lblRecentActivity;
        private System.Windows.Forms.ListBox listBoxRecentActivity;
        private System.Windows.Forms.TabPage tabPageManage;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnGenerateFake;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.DataGridView dvgRecords;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.CheckBox chkAdvancedFilter;
        private System.Windows.Forms.Panel panelAdvancedFilter;
        private System.Windows.Forms.ComboBox cboFilterField;
        private System.Windows.Forms.ComboBox cboFilterOperator;
        private System.Windows.Forms.TextBox txtFilterValue;
        private Button btnSmartImport;
        private Button btnImportXml;
        private Button btnImportPdf;
        private Button btnImportJson;

    }
}

