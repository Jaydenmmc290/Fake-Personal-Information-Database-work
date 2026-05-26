using System;

namespace Databasework
{
    [Serializable]
    public class AppSettings
    {
        // Theme settings
        public bool DarkMode { get; set; } = false;

        // Auto-refresh settings
        public bool AutoRefreshEnabled { get; set; } = false;
        public int AutoRefreshInterval { get; set; } = 30; // seconds

        // Confirmation settings
        public bool ConfirmDelete { get; set; } = true;
        public bool ConfirmUpdate { get; set; } = false;

        // Paging settings
        public bool PagingEnabled { get; set; } = false;
        public int PageSize { get; set; } = 100;

        // Window state
        public int WindowWidth { get; set; } = 1400;
        public int WindowHeight { get; set; } = 804;
        public bool WindowMaximized { get; set; } = false;
        public bool RememberWindowSize { get; set; } = true;

        // UI visibility settings
        public bool ShowToolbar { get; set; } = true;
        public bool ShowStatusBar { get; set; } = true;

        // Connection settings
        public bool TestConnectionOnStartup { get; set; } = false;

        // Search settings
        public int SearchDebounceMs { get; set; } = 300;
        public bool EnableDebounceSearch { get; set; } = true;

        // Logging settings
        public bool EnableFileLogging { get; set; } = true;
        public bool EnableDebugOutput { get; set; } = false;

        // Export settings
        public bool ExportFilteredDataOnly { get; set; } = false;

        // Property aliases for compatibility
        public bool AutoRefresh
        {
            get => AutoRefreshEnabled;
            set => AutoRefreshEnabled = value;
        }

        public bool EnablePagination
        {
            get => PagingEnabled;
            set => PagingEnabled = value;
        }

        /// <summary>
        /// Creates a deep copy of the current AppSettings instance
        /// </summary>
        public AppSettings Clone()
        {
            return new AppSettings
            {
                DarkMode = this.DarkMode,
                AutoRefreshEnabled = this.AutoRefreshEnabled,
                AutoRefreshInterval = this.AutoRefreshInterval,
                ConfirmDelete = this.ConfirmDelete,
                ConfirmUpdate = this.ConfirmUpdate,
                PagingEnabled = this.PagingEnabled,
                PageSize = this.PageSize,
                WindowWidth = this.WindowWidth,
                WindowHeight = this.WindowHeight,
                WindowMaximized = this.WindowMaximized,
                RememberWindowSize = this.RememberWindowSize,
                ShowToolbar = this.ShowToolbar,
                ShowStatusBar = this.ShowStatusBar,
                TestConnectionOnStartup = this.TestConnectionOnStartup,
                SearchDebounceMs = this.SearchDebounceMs,
                EnableDebounceSearch = this.EnableDebounceSearch,
                EnableFileLogging = this.EnableFileLogging,
                EnableDebugOutput = this.EnableDebugOutput,
                ExportFilteredDataOnly = this.ExportFilteredDataOnly
            };
        }
    }
}