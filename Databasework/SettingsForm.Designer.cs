namespace Databasework
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabControl2 = new System.Windows.Forms.TabPage();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.chkDarkMode = new System.Windows.Forms.CheckBox();
            this.chkRememberWindowSize = new System.Windows.Forms.CheckBox();
            this.chkShowToolbar = new System.Windows.Forms.CheckBox();
            this.chkShowStatusBar = new System.Windows.Forms.CheckBox();
            this.chkTestConnectionStartup = new System.Windows.Forms.CheckBox();
            this.chkConfirmDelete = new System.Windows.Forms.CheckBox();
            this.chkConfirmUpdate = new System.Windows.Forms.CheckBox();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.grpAutoRefresh = new System.Windows.Forms.GroupBox();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numAutoRefreshInterval = new System.Windows.Forms.NumericUpDown();
            this.chkEnablePaging = new System.Windows.Forms.CheckBox();
            this.grpPagination = new System.Windows.Forms.GroupBox();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.numPageSize = new System.Windows.Forms.NumericUpDown();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.chkEnableDebounceSearch = new System.Windows.Forms.CheckBox();
            this.lblDebounce = new System.Windows.Forms.Label();
            this.numSearchDebounce = new System.Windows.Forms.NumericUpDown();
            this.grpLogging = new System.Windows.Forms.GroupBox();
            this.chkEnableFileLogging = new System.Windows.Forms.CheckBox();
            this.chkEnableDebugOutput = new System.Windows.Forms.CheckBox();
            this.chkExportFilteredOnly = new System.Windows.Forms.CheckBox();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.grpAutoRefresh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAutoRefreshInterval)).BeginInit();
            this.grpPagination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).BeginInit();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSearchDebounce)).BeginInit();
            this.grpLogging.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabControl2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(30, 13);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(646, 591);
            this.tabControl1.TabIndex = 0;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.numPageSize);
            this.tabControl2.Controls.Add(this.lblPageSize);
            this.tabControl2.Controls.Add(this.grpPagination);
            this.tabControl2.Controls.Add(this.numAutoRefreshInterval);
            this.tabControl2.Controls.Add(this.lblInterval);
            this.tabControl2.Controls.Add(this.grpAutoRefresh);
            this.tabControl2.Controls.Add(this.chkConfirmUpdate);
            this.tabControl2.Controls.Add(this.chkConfirmDelete);
            this.tabControl2.Controls.Add(this.chkTestConnectionStartup);
            this.tabControl2.Location = new System.Drawing.Point(4, 25);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.Padding = new System.Windows.Forms.Padding(3);
            this.tabControl2.Size = new System.Drawing.Size(638, 562);
            this.tabControl2.TabIndex = 1;
            this.tabControl2.Text = "Database";
            this.tabControl2.UseVisualStyleBackColor = true;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.grpLogging);
            this.tabPage1.Controls.Add(this.numSearchDebounce);
            this.tabPage1.Controls.Add(this.lblDebounce);
            this.tabPage1.Controls.Add(this.grpSearch);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(638, 562);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "Advanced";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.chkShowStatusBar);
            this.tabPage3.Controls.Add(this.chkShowToolbar);
            this.tabPage3.Controls.Add(this.chkRememberWindowSize);
            this.tabPage3.Controls.Add(this.chkDarkMode);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(638, 562);
            this.tabPage3.TabIndex = 3;
            this.tabPage3.Text = "UI Settings";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // chkDarkMode
            // 
            this.chkDarkMode.AutoSize = true;
            this.chkDarkMode.Location = new System.Drawing.Point(64, 52);
            this.chkDarkMode.Name = "chkDarkMode";
            this.chkDarkMode.Size = new System.Drawing.Size(115, 17);
            this.chkDarkMode.TabIndex = 0;
            this.chkDarkMode.Text = "Enable Dark Mode";
            this.chkDarkMode.UseVisualStyleBackColor = true;
            // 
            // chkRememberWindowSize
            // 
            this.chkRememberWindowSize.AutoSize = true;
            this.chkRememberWindowSize.Location = new System.Drawing.Point(64, 111);
            this.chkRememberWindowSize.Name = "chkRememberWindowSize";
            this.chkRememberWindowSize.Size = new System.Drawing.Size(142, 17);
            this.chkRememberWindowSize.TabIndex = 1;
            this.chkRememberWindowSize.Text = "Remember Window Size";
            this.chkRememberWindowSize.UseVisualStyleBackColor = true;
            // 
            // chkShowToolbar
            // 
            this.chkShowToolbar.AutoSize = true;
            this.chkShowToolbar.Location = new System.Drawing.Point(64, 177);
            this.chkShowToolbar.Name = "chkShowToolbar";
            this.chkShowToolbar.Size = new System.Drawing.Size(92, 17);
            this.chkShowToolbar.TabIndex = 2;
            this.chkShowToolbar.Text = "Show Toolbar";
            this.chkShowToolbar.UseVisualStyleBackColor = true;
            // 
            // chkShowStatusBar
            // 
            this.chkShowStatusBar.AutoSize = true;
            this.chkShowStatusBar.Location = new System.Drawing.Point(64, 230);
            this.chkShowStatusBar.Name = "chkShowStatusBar";
            this.chkShowStatusBar.Size = new System.Drawing.Size(105, 17);
            this.chkShowStatusBar.TabIndex = 3;
            this.chkShowStatusBar.Text = "Show Status Bar";
            this.chkShowStatusBar.UseVisualStyleBackColor = true;
            // 
            // chkTestConnectionStartup
            // 
            this.chkTestConnectionStartup.AutoSize = true;
            this.chkTestConnectionStartup.Location = new System.Drawing.Point(46, 34);
            this.chkTestConnectionStartup.Name = "chkTestConnectionStartup";
            this.chkTestConnectionStartup.Size = new System.Drawing.Size(153, 17);
            this.chkTestConnectionStartup.TabIndex = 0;
            this.chkTestConnectionStartup.Text = "Test connection on startup";
            this.chkTestConnectionStartup.UseVisualStyleBackColor = true;
            // 
            // chkConfirmDelete
            // 
            this.chkConfirmDelete.AutoSize = true;
            this.chkConfirmDelete.Location = new System.Drawing.Point(46, 80);
            this.chkConfirmDelete.Name = "chkConfirmDelete";
            this.chkConfirmDelete.Size = new System.Drawing.Size(126, 17);
            this.chkConfirmDelete.TabIndex = 1;
            this.chkConfirmDelete.Text = "Confirm before delete";
            this.chkConfirmDelete.UseVisualStyleBackColor = true;
            // 
            // chkConfirmUpdate
            // 
            this.chkConfirmUpdate.AutoSize = true;
            this.chkConfirmUpdate.Location = new System.Drawing.Point(46, 126);
            this.chkConfirmUpdate.Name = "chkConfirmUpdate";
            this.chkConfirmUpdate.Size = new System.Drawing.Size(130, 17);
            this.chkConfirmUpdate.TabIndex = 2;
            this.chkConfirmUpdate.Text = "Confirm before update";
            this.chkConfirmUpdate.UseVisualStyleBackColor = true;
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Location = new System.Drawing.Point(15, 30);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(118, 17);
            this.chkAutoRefresh.TabIndex = 3;
            this.chkAutoRefresh.Text = "Enable auto-refresh";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            // 
            // grpAutoRefresh
            // 
            this.grpAutoRefresh.Controls.Add(this.chkAutoRefresh);
            this.grpAutoRefresh.Location = new System.Drawing.Point(46, 163);
            this.grpAutoRefresh.Name = "grpAutoRefresh";
            this.grpAutoRefresh.Size = new System.Drawing.Size(200, 100);
            this.grpAutoRefresh.TabIndex = 4;
            this.grpAutoRefresh.TabStop = false;
            this.grpAutoRefresh.Text = "Auto Refresh";
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(46, 290);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(94, 13);
            this.lblInterval.TabIndex = 5;
            this.lblInterval.Text = "Interval (seconds):";
            // 
            // numAutoRefreshInterval
            // 
            this.numAutoRefreshInterval.Location = new System.Drawing.Point(49, 318);
            this.numAutoRefreshInterval.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numAutoRefreshInterval.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numAutoRefreshInterval.Name = "numAutoRefreshInterval";
            this.numAutoRefreshInterval.Size = new System.Drawing.Size(120, 20);
            this.numAutoRefreshInterval.TabIndex = 6;
            this.numAutoRefreshInterval.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // chkEnablePaging
            // 
            this.chkEnablePaging.AutoSize = true;
            this.chkEnablePaging.Location = new System.Drawing.Point(12, 31);
            this.chkEnablePaging.Name = "chkEnablePaging";
            this.chkEnablePaging.Size = new System.Drawing.Size(111, 17);
            this.chkEnablePaging.TabIndex = 7;
            this.chkEnablePaging.Text = "Enable pagination";
            this.chkEnablePaging.UseVisualStyleBackColor = true;
            this.chkEnablePaging.CheckedChanged += new System.EventHandler(this.chkEnablePaging_CheckedChanged);
            // 
            // grpPagination
            // 
            this.grpPagination.Controls.Add(this.chkEnablePaging);
            this.grpPagination.Location = new System.Drawing.Point(46, 364);
            this.grpPagination.Name = "grpPagination";
            this.grpPagination.Size = new System.Drawing.Size(200, 100);
            this.grpPagination.TabIndex = 8;
            this.grpPagination.TabStop = false;
            this.grpPagination.Text = "Pagination";
            // 
            // lblPageSize
            // 
            this.lblPageSize.AutoSize = true;
            this.lblPageSize.Location = new System.Drawing.Point(333, 52);
            this.lblPageSize.Name = "lblPageSize";
            this.lblPageSize.Size = new System.Drawing.Size(58, 13);
            this.lblPageSize.TabIndex = 9;
            this.lblPageSize.Text = "Page Size:";
            // 
            // numPageSize
            // 
            this.numPageSize.Location = new System.Drawing.Point(336, 80);
            this.numPageSize.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numPageSize.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numPageSize.Name = "numPageSize";
            this.numPageSize.Size = new System.Drawing.Size(120, 20);
            this.numPageSize.TabIndex = 10;
            this.numPageSize.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.chkEnableDebounceSearch);
            this.grpSearch.Location = new System.Drawing.Point(26, 30);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(200, 100);
            this.grpSearch.TabIndex = 0;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Search Settings";
            // 
            // chkEnableDebounceSearch
            // 
            this.chkEnableDebounceSearch.AutoSize = true;
            this.chkEnableDebounceSearch.Location = new System.Drawing.Point(7, 20);
            this.chkEnableDebounceSearch.Name = "chkEnableDebounceSearch";
            this.chkEnableDebounceSearch.Size = new System.Drawing.Size(151, 17);
            this.chkEnableDebounceSearch.TabIndex = 0;
            this.chkEnableDebounceSearch.Text = "Enable debounced search";
            this.chkEnableDebounceSearch.UseVisualStyleBackColor = true;
            this.chkEnableDebounceSearch.CheckedChanged += new System.EventHandler(this.chkEnableDebounceSearch_CheckedChanged);
            // 
            // lblDebounce
            // 
            this.lblDebounce.AutoSize = true;
            this.lblDebounce.Location = new System.Drawing.Point(26, 161);
            this.lblDebounce.Name = "lblDebounce";
            this.lblDebounce.Size = new System.Drawing.Size(110, 13);
            this.lblDebounce.TabIndex = 1;
            this.lblDebounce.Text = "Debounce delay (ms):";
            // 
            // numSearchDebounce
            // 
            this.numSearchDebounce.Location = new System.Drawing.Point(26, 189);
            this.numSearchDebounce.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numSearchDebounce.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numSearchDebounce.Name = "numSearchDebounce";
            this.numSearchDebounce.Size = new System.Drawing.Size(120, 20);
            this.numSearchDebounce.TabIndex = 2;
            this.numSearchDebounce.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // grpLogging
            // 
            this.grpLogging.Controls.Add(this.chkExportFilteredOnly);
            this.grpLogging.Controls.Add(this.chkEnableDebugOutput);
            this.grpLogging.Controls.Add(this.chkEnableFileLogging);
            this.grpLogging.Location = new System.Drawing.Point(26, 239);
            this.grpLogging.Name = "grpLogging";
            this.grpLogging.Size = new System.Drawing.Size(200, 113);
            this.grpLogging.TabIndex = 3;
            this.grpLogging.TabStop = false;
            this.grpLogging.Text = "Logging Settings";
            // 
            // chkEnableFileLogging
            // 
            this.chkEnableFileLogging.AutoSize = true;
            this.chkEnableFileLogging.Location = new System.Drawing.Point(7, 30);
            this.chkEnableFileLogging.Name = "chkEnableFileLogging";
            this.chkEnableFileLogging.Size = new System.Drawing.Size(119, 17);
            this.chkEnableFileLogging.TabIndex = 0;
            this.chkEnableFileLogging.Text = "Enable File Logging";
            this.chkEnableFileLogging.UseVisualStyleBackColor = true;
            // 
            // chkEnableDebugOutput
            // 
            this.chkEnableDebugOutput.AutoSize = true;
            this.chkEnableDebugOutput.Location = new System.Drawing.Point(7, 53);
            this.chkEnableDebugOutput.Name = "chkEnableDebugOutput";
            this.chkEnableDebugOutput.Size = new System.Drawing.Size(129, 17);
            this.chkEnableDebugOutput.TabIndex = 1;
            this.chkEnableDebugOutput.Text = "Enable Debug Output";
            this.chkEnableDebugOutput.UseVisualStyleBackColor = true;
            // 
            // chkExportFilteredOnly
            // 
            this.chkExportFilteredOnly.AutoSize = true;
            this.chkExportFilteredOnly.Location = new System.Drawing.Point(7, 76);
            this.chkExportFilteredOnly.Name = "chkExportFilteredOnly";
            this.chkExportFilteredOnly.Size = new System.Drawing.Size(185, 17);
            this.chkExportFilteredOnly.TabIndex = 2;
            this.chkExportFilteredOnly.Text = "Export filtered data only by default";
            this.chkExportFilteredOnly.UseVisualStyleBackColor = true;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnReset);
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnSave);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 657);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(817, 60);
            this.panelButtons.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Location = new System.Drawing.Point(152, 18);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(323, 18);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(492, 18);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(150, 30);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Reset to Defaults";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(817, 717);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Application Settings";
            this.tabControl1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabControl2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.grpAutoRefresh.ResumeLayout(false);
            this.grpAutoRefresh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAutoRefreshInterval)).EndInit();
            this.grpPagination.ResumeLayout(false);
            this.grpPagination.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).EndInit();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSearchDebounce)).EndInit();
            this.grpLogging.ResumeLayout(false);
            this.grpLogging.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabControl2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.CheckBox chkShowStatusBar;
        private System.Windows.Forms.CheckBox chkShowToolbar;
        private System.Windows.Forms.CheckBox chkRememberWindowSize;
        private System.Windows.Forms.CheckBox chkDarkMode;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.CheckBox chkConfirmUpdate;
        private System.Windows.Forms.CheckBox chkConfirmDelete;
        private System.Windows.Forms.CheckBox chkTestConnectionStartup;
        private System.Windows.Forms.GroupBox grpAutoRefresh;
        private System.Windows.Forms.NumericUpDown numAutoRefreshInterval;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.GroupBox grpPagination;
        private System.Windows.Forms.CheckBox chkEnablePaging;
        private System.Windows.Forms.NumericUpDown numPageSize;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.CheckBox chkEnableDebounceSearch;
        private System.Windows.Forms.NumericUpDown numSearchDebounce;
        private System.Windows.Forms.Label lblDebounce;
        private System.Windows.Forms.GroupBox grpLogging;
        private System.Windows.Forms.CheckBox chkExportFilteredOnly;
        private System.Windows.Forms.CheckBox chkEnableDebugOutput;
        private System.Windows.Forms.CheckBox chkEnableFileLogging;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}