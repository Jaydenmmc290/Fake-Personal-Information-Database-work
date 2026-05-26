using System;
using System.Drawing;
using System.Windows.Forms;

namespace Databasework
{
    public partial class SettingsForm : Form
    {
        private AppSettings _settings;
        private AppSettings _originalSettings;

        public SettingsForm(AppSettings currentSettings)
        {
            _originalSettings = currentSettings;
            _settings = currentSettings.Clone();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Application Settings";
            this.Size = new Size(600, 650);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Create tab control for organized settings
            TabControl tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(10, 5)
            };

            // UI Settings Tab
            TabPage uiTab = CreateUITab();
            tabControl.TabPages.Add(uiTab);

            // Database Settings Tab
            TabPage dbTab = CreateDatabaseTab();
            tabControl.TabPages.Add(dbTab);

            // Advanced Settings Tab
            TabPage advTab = CreateAdvancedTab();
            tabControl.TabPages.Add(advTab);

            // Buttons Panel
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10)
            };

            Button btnSave = new Button
            {
                Text = "Save",
                DialogResult = DialogResult.OK,
                Location = new Point(320, 10),
                Size = new Size(100, 30)
            };
            btnSave.Click += BtnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(430, 10),
                Size = new Size(100, 30)
            };

            Button btnReset = new Button
            {
                Text = "Reset to Defaults",
                Location = new Point(10, 10),
                Size = new Size(150, 30)
            };
            btnReset.Click += BtnReset_Click;

            buttonPanel.Controls.AddRange(new Control[] { btnReset, btnSave, btnCancel });

            this.Controls.Add(tabControl);
            this.Controls.Add(buttonPanel);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private TabPage CreateUITab()
        {
            TabPage tab = new TabPage("UI Settings");
            int yPos = 20;

            // Dark Mode
            CheckBox chkDarkMode = new CheckBox
            {
                Text = "Enable Dark Mode",
                Location = new Point(20, yPos),
                Checked = _settings.DarkMode,
                AutoSize = true
            };
            chkDarkMode.CheckedChanged += (s, e) => _settings.DarkMode = chkDarkMode.Checked;
            tab.Controls.Add(chkDarkMode);
            yPos += 40;

            // Remember Window Size
            CheckBox chkRememberSize = new CheckBox
            {
                Text = "Remember Window Size",
                Location = new Point(20, yPos),
                Checked = _settings.RememberWindowSize,
                AutoSize = true
            };
            chkRememberSize.CheckedChanged += (s, e) => _settings.RememberWindowSize = chkRememberSize.Checked;
            tab.Controls.Add(chkRememberSize);
            yPos += 40;

            // Show Toolbar
            CheckBox chkShowToolbar = new CheckBox
            {
                Text = "Show Toolbar",
                Location = new Point(20, yPos),
                Checked = _settings.ShowToolbar,
                AutoSize = true
            };
            chkShowToolbar.CheckedChanged += (s, e) => _settings.ShowToolbar = chkShowToolbar.Checked;
            tab.Controls.Add(chkShowToolbar);
            yPos += 40;

            // Show Status Bar
            CheckBox chkShowStatusBar = new CheckBox
            {
                Text = "Show Status Bar",
                Location = new Point(20, yPos),
                Checked = _settings.ShowStatusBar,
                AutoSize = true
            };
            chkShowStatusBar.CheckedChanged += (s, e) => _settings.ShowStatusBar = chkShowStatusBar.Checked;
            tab.Controls.Add(chkShowStatusBar);
            yPos += 40;

            // Show Recent Activity
            CheckBox chkShowActivity = new CheckBox
            {
                Text = "Show Recent Activity Log",
                Location = new Point(20, yPos),
                Checked = _settings.ShowRecentActivity,
                AutoSize = true
            };
            chkShowActivity.CheckedChanged += (s, e) => _settings.ShowRecentActivity = chkShowActivity.Checked;
            tab.Controls.Add(chkShowActivity);
            yPos += 50;

            // Date Format
            Label lblDateFormat = new Label
            {
                Text = "Date Format:",
                Location = new Point(20, yPos),
                AutoSize = true
            };
            tab.Controls.Add(lblDateFormat);

            ComboBox cboDateFormat = new ComboBox
            {
                Location = new Point(150, yPos - 3),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboDateFormat.Items.AddRange(new string[] 
            { 
                "yyyy-MM-dd", 
                "MM/dd/yyyy", 
                "dd/MM/yyyy",
                "dd-MMM-yyyy"
            });
            cboDateFormat.SelectedItem = _settings.DateFormat;
            cboDateFormat.SelectedIndexChanged += (s, e) => _settings.DateFormat = cboDateFormat.SelectedItem.ToString();
            tab.Controls.Add(cboDateFormat);

            return tab;
        }

        private TabPage CreateDatabaseTab()
        {
            TabPage tab = new TabPage("Database Settings");
            int yPos = 20;

            // Test Connection on Startup
            CheckBox chkTestConnection = new CheckBox
            {
                Text = "Test database connection on startup",
                Location = new Point(20, yPos),
                Checked = _settings.TestConnectionOnStartup,
                AutoSize = true
            };
            chkTestConnection.CheckedChanged += (s, e) => _settings.TestConnectionOnStartup = chkTestConnection.Checked;
            tab.Controls.Add(chkTestConnection);
            yPos += 40;

            // Confirm Delete
            CheckBox chkConfirmDelete = new CheckBox
            {
                Text = "Confirm before deleting records",
                Location = new Point(20, yPos),
                Checked = _settings.ConfirmDelete,
                AutoSize = true
            };
            chkConfirmDelete.CheckedChanged += (s, e) => _settings.ConfirmDelete = chkConfirmDelete.Checked;
            tab.Controls.Add(chkConfirmDelete);
            yPos += 40;

            // Confirm Update
            CheckBox chkConfirmUpdate = new CheckBox
            {
                Text = "Confirm before updating records",
                Location = new Point(20, yPos),
                Checked = _settings.ConfirmUpdate,
                AutoSize = true
            };
            chkConfirmUpdate.CheckedChanged += (s, e) => _settings.ConfirmUpdate = chkConfirmUpdate.Checked;
            tab.Controls.Add(chkConfirmUpdate);
            yPos += 50;

            // Auto Refresh Group
            GroupBox grpAutoRefresh = new GroupBox
            {
                Text = "Auto Refresh",
                Location = new Point(20, yPos),
                Size = new Size(520, 80)
            };

            CheckBox chkAutoRefresh = new CheckBox
            {
                Text = "Enable auto-refresh",
                Location = new Point(10, 25),
                Checked = _settings.AutoRefresh,
                AutoSize = true
            };
            chkAutoRefresh.CheckedChanged += (s, e) => _settings.AutoRefresh = chkAutoRefresh.Checked;
            grpAutoRefresh.Controls.Add(chkAutoRefresh);

            Label lblInterval = new Label
            {
                Text = "Interval (seconds):",
                Location = new Point(10, 50),
                AutoSize = true
            };
            grpAutoRefresh.Controls.Add(lblInterval);

            NumericUpDown numInterval = new NumericUpDown
            {
                Location = new Point(150, 47),
                Width = 80,
                Minimum = 5,
                Maximum = 300,
                Value = _settings.AutoRefreshInterval
            };
            numInterval.ValueChanged += (s, e) => _settings.AutoRefreshInterval = (int)numInterval.Value;
            grpAutoRefresh.Controls.Add(numInterval);

            tab.Controls.Add(grpAutoRefresh);
            yPos += 90;

            // Pagination Group
            GroupBox grpPagination = new GroupBox
            {
                Text = "Pagination",
                Location = new Point(20, yPos),
                Size = new Size(520, 80)
            };

            CheckBox chkEnablePagination = new CheckBox
            {
                Text = "Enable pagination",
                Location = new Point(10, 25),
                Checked = _settings.EnablePagination,
                AutoSize = true
            };
            chkEnablePagination.CheckedChanged += (s, e) => _settings.EnablePagination = chkEnablePagination.Checked;
            grpPagination.Controls.Add(chkEnablePagination);

            Label lblPageSize = new Label
            {
                Text = "Page Size:",
                Location = new Point(10, 50),
                AutoSize = true
            };
            grpPagination.Controls.Add(lblPageSize);

            NumericUpDown numPageSize = new NumericUpDown
            {
                Location = new Point(150, 47),
                Width = 80,
                Minimum = 10,
                Maximum = 1000,
                Increment = 10,
                Value = _settings.PageSize
            };
            numPageSize.ValueChanged += (s, e) => _settings.PageSize = (int)numPageSize.Value;
            grpPagination.Controls.Add(numPageSize);

            tab.Controls.Add(grpPagination);
            yPos += 90;

            // Export Settings
            CheckBox chkExportFiltered = new CheckBox
            {
                Text = "Export filtered data only by default",
                Location = new Point(20, yPos),
                Checked = _settings.ExportFilteredDataOnly,
                AutoSize = true
            };
            chkExportFiltered.CheckedChanged += (s, e) => _settings.ExportFilteredDataOnly = chkExportFiltered.Checked;
            tab.Controls.Add(chkExportFiltered);

            return tab;
        }

        private TabPage CreateAdvancedTab()
        {
            TabPage tab = new TabPage("Advanced Settings");
            int yPos = 20;

            // Search Settings Group
            GroupBox grpSearch = new GroupBox
            {
                Text = "Search Settings",
                Location = new Point(20, yPos),
                Size = new Size(520, 80)
            };

            CheckBox chkDebounce = new CheckBox
            {
                Text = "Enable debounced search",
                Location = new Point(10, 25),
                Checked = _settings.EnableDebounceSearch,
                AutoSize = true
            };
            chkDebounce.CheckedChanged += (s, e) => _settings.EnableDebounceSearch = chkDebounce.Checked;
            grpSearch.Controls.Add(chkDebounce);

            Label lblDebounce = new Label
            {
                Text = "Debounce delay (ms):",
                Location = new Point(10, 50),
                AutoSize = true
            };
            grpSearch.Controls.Add(lblDebounce);

            NumericUpDown numDebounce = new NumericUpDown
            {
                Location = new Point(150, 47),
                Width = 80,
                Minimum = 100,
                Maximum = 2000,
                Increment = 100,
                Value = _settings.SearchDebounceMs
            };
            numDebounce.ValueChanged += (s, e) => _settings.SearchDebounceMs = (int)numDebounce.Value;
            grpSearch.Controls.Add(numDebounce);

            tab.Controls.Add(grpSearch);
            yPos += 90;

            // Logging Settings Group
            GroupBox grpLogging = new GroupBox
            {
                Text = "Logging Settings",
                Location = new Point(20, yPos),
                Size = new Size(520, 110)
            };

            CheckBox chkFileLogging = new CheckBox
            {
                Text = "Enable file logging",
                Location = new Point(10, 25),
                Checked = _settings.EnableFileLogging,
                AutoSize = true
            };
            chkFileLogging.CheckedChanged += (s, e) => _settings.EnableFileLogging = chkFileLogging.Checked;
            grpLogging.Controls.Add(chkFileLogging);

            CheckBox chkDebugOutput = new CheckBox
            {
                Text = "Enable debug output",
                Location = new Point(10, 55),
                Checked = _settings.EnableDebugOutput,
                AutoSize = true
            };
            chkDebugOutput.CheckedChanged += (s, e) => _settings.EnableDebugOutput = chkDebugOutput.Checked;
            grpLogging.Controls.Add(chkDebugOutput);

            Label lblMaxItems = new Label
            {
                Text = "Max activity items:",
                Location = new Point(10, 80),
                AutoSize = true
            };
            grpLogging.Controls.Add(lblMaxItems);

            NumericUpDown numMaxItems = new NumericUpDown
            {
                Location = new Point(150, 77),
                Width = 80,
                Minimum = 10,
                Maximum = 500,
                Increment = 10,
                Value = _settings.MaxRecentActivityItems
            };
            numMaxItems.ValueChanged += (s, e) => _settings.MaxRecentActivityItems = (int)numMaxItems.Value;
            grpLogging.Controls.Add(numMaxItems);

            tab.Controls.Add(grpLogging);
            yPos += 120;

            // Auto Backup Group
            GroupBox grpBackup = new GroupBox
            {
                Text = "Auto Backup",
                Location = new Point(20, yPos),
                Size = new Size(520, 140)
            };

            CheckBox chkAutoBackup = new CheckBox
            {
                Text = "Enable automatic backups",
                Location = new Point(10, 25),
                Checked = _settings.AutoBackup,
                AutoSize = true
            };
            chkAutoBackup.CheckedChanged += (s, e) => _settings.AutoBackup = chkAutoBackup.Checked;
            grpBackup.Controls.Add(chkAutoBackup);

            Label lblBackupDays = new Label
            {
                Text = "Backup every (days):",
                Location = new Point(10, 55),
                AutoSize = true
            };
            grpBackup.Controls.Add(lblBackupDays);

            NumericUpDown numBackupDays = new NumericUpDown
            {
                Location = new Point(150, 52),
                Width = 80,
                Minimum = 1,
                Maximum = 30,
                Value = _settings.AutoBackupDays
            };
            numBackupDays.ValueChanged += (s, e) => _settings.AutoBackupDays = (int)numBackupDays.Value;
            grpBackup.Controls.Add(numBackupDays);

            Label lblBackupPath = new Label
            {
                Text = "Backup Path:",
                Location = new Point(10, 85),
                AutoSize = true
            };
            grpBackup.Controls.Add(lblBackupPath);

            TextBox txtBackupPath = new TextBox
            {
                Location = new Point(10, 105),
                Width = 410,
                Text = _settings.AutoBackupPath
            };
            txtBackupPath.TextChanged += (s, e) => _settings.AutoBackupPath = txtBackupPath.Text;
            grpBackup.Controls.Add(txtBackupPath);

            Button btnBrowse = new Button
            {
                Text = "Browse...",
                Location = new Point(425, 103),
                Size = new Size(80, 25)
            };
            btnBrowse.Click += (s, e) =>
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        txtBackupPath.Text = fbd.SelectedPath;
                    }
                }
            };
            grpBackup.Controls.Add(btnBrowse);

            tab.Controls.Add(grpBackup);

            return tab;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (_settings.AutoBackup && string.IsNullOrWhiteSpace(_settings.AutoBackupPath))
            {
                MessageBox.Show("Please specify a backup path if auto-backup is enabled.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to reset all settings to default values?",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                _settings = new AppSettings();
                SettingsManager.ResetToDefaults();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        public AppSettings GetSettings()
        {
            return _settings;
        }
    }
}