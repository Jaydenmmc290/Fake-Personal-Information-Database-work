using System;

namespace Databasework
{
    /// <summary>
    /// Application settings that persist across sessions
    /// </summary>
    public class AppSettings
    {
        // UI Settings
        public bool DarkMode { get; set; } = false;
        public int WindowWidth { get; set; } = 1200;
        public int WindowHeight { get; set; } = 800;
        public bool RememberWindowSize { get; set; } = true;

        // Database Settings
        public bool AutoRefresh { get; set; } = false;
        public int AutoRefreshInterval { get; set; } = 30; // seconds
        public bool ConfirmDelete { get; set; } = true;
        public bool ConfirmUpdate { get; set; } = true;

        // Pagination Settings
        public bool EnablePagination { get; set; } = false;
        public int PageSize { get; set; } = 100;

        // Export Settings
        public bool ExportFilteredDataOnly { get; set; } = false;
        public string DefaultExportPath { get; set; } = "";

        // Advanced Features
        public bool EnableDebounceSearch { get; set; } = true;
        public int SearchDebounceMs { get; set; } = 500;
        public bool ShowRecentActivity { get; set; } = true;
        public int MaxRecentActivityItems { get; set; } = 50;

        // Backup Settings
        public bool AutoBackup { get; set; } = false;
        public string AutoBackupPath { get; set; } = "";
        public int AutoBackupDays { get; set; } = 7;

        // Display Settings
        public string DateFormat { get; set; } = "yyyy-MM-dd";
        public bool ShowStatusBar { get; set; } = true;
        public bool ShowToolbar { get; set; } = true;

        // Logging Settings
        public bool EnableFileLogging { get; set; } = true;
        public bool EnableDebugOutput { get; set; } = true;
        
        // Connection Settings
        public bool TestConnectionOnStartup { get; set; } = true;

        // Default constructor with sensible defaults
        public AppSettings()
        {
        }

        /// <summary>
        /// Creates a deep copy of the settings
        /// </summary>
        public AppSettings Clone()
        {
            return new AppSettings
            {
                DarkMode = this.DarkMode,
                WindowWidth = this.WindowWidth,
                WindowHeight = this.WindowHeight,
                RememberWindowSize = this.RememberWindowSize,
                AutoRefresh = this.AutoRefresh,
                AutoRefreshInterval = this.AutoRefreshInterval,
                ConfirmDelete = this.ConfirmDelete,
                ConfirmUpdate = this.ConfirmUpdate,
                EnablePagination = this.EnablePagination,
                PageSize = this.PageSize,
                ExportFilteredDataOnly = this.ExportFilteredDataOnly,
                DefaultExportPath = this.DefaultExportPath,
                EnableDebounceSearch = this.EnableDebounceSearch,
                SearchDebounceMs = this.SearchDebounceMs,
                ShowRecentActivity = this.ShowRecentActivity,
                MaxRecentActivityItems = this.MaxRecentActivityItems,
                AutoBackup = this.AutoBackup,
                AutoBackupPath = this.AutoBackupPath,
                AutoBackupDays = this.AutoBackupDays,
                DateFormat = this.DateFormat,
                ShowStatusBar = this.ShowStatusBar,
                ShowToolbar = this.ShowToolbar,
                EnableFileLogging = this.EnableFileLogging,
                EnableDebugOutput = this.EnableDebugOutput,
                TestConnectionOnStartup = this.TestConnectionOnStartup
            };
        }
    }
}