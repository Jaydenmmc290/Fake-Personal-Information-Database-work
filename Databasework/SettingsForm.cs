using System;
using System.Drawing;
using System.Windows.Forms;

namespace Databasework
{
    public partial class SettingsForm : Form
    {
        private AppSettings _settings;

        public SettingsForm(AppSettings currentSettings)
        {
            _settings = currentSettings.Clone();
            InitializeComponent();
            LoadSettingsToControls();
        }

        /// <summary>
        /// Load current settings into the form controls
        /// </summary>
        private void LoadSettingsToControls()
        {
            // UI Settings
            chkDarkMode.Checked = _settings.DarkMode;
            chkRememberWindowSize.Checked = _settings.RememberWindowSize;
            chkShowToolbar.Checked = _settings.ShowToolbar;
            chkShowStatusBar.Checked = _settings.ShowStatusBar;

            // Database Settings
            chkTestConnectionStartup.Checked = _settings.TestConnectionOnStartup;
            chkConfirmDelete.Checked = _settings.ConfirmDelete;
            chkConfirmUpdate.Checked = _settings.ConfirmUpdate;  // ← FIXED

            // Auto Refresh
            chkAutoRefresh.Checked = _settings.AutoRefreshEnabled;
            numAutoRefreshInterval.Value = _settings.AutoRefreshInterval;
            numAutoRefreshInterval.Enabled = _settings.AutoRefreshEnabled;

            // Pagination
            chkEnablePaging.Checked = _settings.PagingEnabled;
            numPageSize.Value = _settings.PageSize;
            numPageSize.Enabled = _settings.PagingEnabled;

            // Advanced Settings
            chkEnableDebounceSearch.Checked = _settings.EnableDebounceSearch;
            numSearchDebounce.Value = _settings.SearchDebounceMs;
            numSearchDebounce.Enabled = _settings.EnableDebounceSearch;

            chkEnableFileLogging.Checked = _settings.EnableFileLogging;
            chkEnableDebugOutput.Checked = _settings.EnableDebugOutput;
            chkExportFilteredOnly.Checked = _settings.ExportFilteredDataOnly;
        }

        /// <summary>
        /// Save control values back to settings object
        /// </summary>
        private void SaveControlsToSettings()
        {
            // UI Settings
            _settings.DarkMode = chkDarkMode.Checked;
            _settings.RememberWindowSize = chkRememberWindowSize.Checked;
            _settings.ShowToolbar = chkShowToolbar.Checked;
            _settings.ShowStatusBar = chkShowStatusBar.Checked;

            // Database Settings
            _settings.TestConnectionOnStartup = chkTestConnectionStartup.Checked;
            _settings.ConfirmDelete = chkConfirmDelete.Checked;
            _settings.ConfirmUpdate = chkConfirmUpdate.Checked;  // ← FIXED

            // Auto Refresh
            _settings.AutoRefreshEnabled = chkAutoRefresh.Checked;
            _settings.AutoRefreshInterval = (int)numAutoRefreshInterval.Value;

            // Pagination
            _settings.PagingEnabled = chkEnablePaging.Checked;
            _settings.PageSize = (int)numPageSize.Value;

            // Advanced Settings
            _settings.EnableDebounceSearch = chkEnableDebounceSearch.Checked;
            _settings.SearchDebounceMs = (int)numSearchDebounce.Value;
            _settings.EnableFileLogging = chkEnableFileLogging.Checked;
            _settings.EnableDebugOutput = chkEnableDebugOutput.Checked;
            _settings.ExportFilteredDataOnly = chkExportFilteredOnly.Checked;
        }

        /// <summary>
        /// Get the modified settings
        /// </summary>
        public AppSettings GetSettings()
        {
            return _settings;
        }

        // Event handlers
        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            numAutoRefreshInterval.Enabled = chkAutoRefresh.Checked;
        }

        private void chkEnablePaging_CheckedChanged(object sender, EventArgs e)
        {
            numPageSize.Enabled = chkEnablePaging.Checked;
        }

        private void chkEnableDebounceSearch_CheckedChanged(object sender, EventArgs e)
        {
            numSearchDebounce.Enabled = chkEnableDebounceSearch.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveControlsToSettings();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Reset all settings to defaults?", "Confirm Reset", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _settings = new AppSettings();
                LoadSettingsToControls();
            }
        }
    }
}