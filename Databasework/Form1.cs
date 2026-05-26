using Bogus;
using Databasework.Data;
using Databasework.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NLog;
using NLog.Targets;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Serialization;

namespace Databasework
{
    public partial class Form1 : Form
    {
        // Logger for tracking application events and debugging
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        // Using Entity Framework Core instead of Dapper for better ORM support
        private readonly PersonEFRepository _repository;

        // For canceling long-running operations
        private CancellationTokenSource _cts;

        // Debounce timer for search - waits 500ms before searching
        private System.Threading.Timer _searchTimer;

        // Pagination state
        private int _currentPage = 1;
        private int _pageSize = 100;
        private int _totalRecords = 0;
        private int _totalPages = 0;

        // Theme colors - I wanted dark mode support!
        private bool _isDarkMode = false;
        private Color _lightBg = Color.White;
        private Color _lightFg = Color.Black;
        private Color _darkBg = Color.FromArgb(45, 45, 48);
        private Color _darkFg = Color.FromArgb(241, 241, 241);

        private AppSettings _appSettings;

        public Form1()
        {
            InitializeComponent();

            // Load settings first
            _appSettings = SettingsManager.LoadSettings();

            // Initialize the repository for database access BEFORE applying settings
            // This prevents NullReferenceException when ApplySettings triggers events that use _repository
            _repository = new PersonEFRepository();

            // Apply settings to form
            ApplySettings();

            ConfigureNLog();

            // Required for EPPlus Excel library
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Enable keyboard shortcuts
            this.KeyPreview = true; // Enable keyboard shortcuts
            this.KeyDown += Form1_KeyDown;

            logger.Info("Application initialized with Entity Framework Core");
        }

        // Form1 KeyDown event to handle keyboard shortcuts
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // F9 = Toggle Toolbar
            if (e.KeyCode == Keys.F9)
            {
                toolStrip1.Visible = !toolStrip1.Visible;
                _appSettings.ShowToolbar = toolStrip1.Visible;
                SettingsManager.SaveSettings(_appSettings);
                logger.Info($"Toolbar toggled: {toolStrip1.Visible}");
                e.Handled = true;
            }

        }

        //Set up NLog with multiple targets - debug output, file, and listbox

        private void ConfigureNLog()
        {
            var config = new NLog.Config.LoggingConfiguration();

            // Debug output window target
            var debugTarget = new CustomDebugOutputTarget
            {
                Name = "debugoutput",
                Layout = NLog.Layouts.Layout.FromString("[NLOG] ${longdate}|${level:uppercase=true}|${logger:shortName=true}|${message} ${exception:format=tostring}")
            };

            // File logging target
            var fileTarget = new FileTarget("logfile")
            {
                FileName = "${basedir}/logs/app-${shortdate}.log",
                Layout = "${longdate}|${level:uppercase=true}|${logger}|${message} ${exception:format=tostring}"
            };

            // ListBox target for showing recent activity in the UI
            var listBoxTarget = new ListBoxTarget(listBoxRecentActivity)
            {
                Name = "listbox",
                Layout = NLog.Layouts.Layout.FromString("[${shortdate} ${date:format=HH\\:mm\\:ss}] ${level:uppercase=true:padding=-5} | ${message}")
            };

            config.AddTarget(debugTarget);
            config.AddTarget(fileTarget);
            config.AddTarget(listBoxTarget);

            config.AddRule(LogLevel.Trace, LogLevel.Fatal, debugTarget);
            config.AddRule(LogLevel.Info, LogLevel.Fatal, fileTarget);
            config.AddRule(LogLevel.Info, LogLevel.Fatal, listBoxTarget);

            LogManager.Configuration = config;
        }


        // Form initialization - test connection and load initial data

        private async void Form1_Load(object sender, EventArgs e)
        {
            logger.Info("Form loading - Entity Framework Core Edition");
            ClearFields();

            // Set default filter options
            cboFilterField.SelectedIndex = 0;
            cboFilterOperator.SelectedIndex = 0;

            UpdateStatus("Testing database connection...");
            ShowProgress(true);

            // Test database connection before proceeding
            bool connected = await _repository.TestConnectionAsync();

            if (connected)
            {
                UpdateConnectionStatus(true);
                UpdateStatus("Connected - Loading records...");
                await LoadRecordsAsync();
                logger.Info("Application started successfully with EF Core");
            }
            else
            {
                UpdateConnectionStatus(false);
                UpdateStatus("Connection failed", true);
                MessageBox.Show("Failed to connect to database. Please check your connection string.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                logger.Warn("Database connection failed");
            }

            ShowProgress(false);

            logger.Info("Form loaded successfully with EF Core");
        }

        #region Status Bar and Progress


        // Update the status bar message

        private void UpdateStatus(string message, bool isError = false)
        {
            if (toolStripStatusLabel.Owner != null && toolStripStatusLabel.Owner.InvokeRequired)
            {
                toolStripStatusLabel.Owner.Invoke(new Action<string, bool>(UpdateStatus), message, isError);
                return;
            }
            toolStripStatusLabel.Text = message;
            toolStripStatusLabel.ForeColor = isError ? Color.Red : (_isDarkMode ? Color.LightGreen : Color.Blue);
        }


        // Show/hide the progress indicator

        private void ShowProgress(bool show)
        {
            if (toolStripProgressBar.Owner != null && toolStripProgressBar.Owner.InvokeRequired)
            {
                toolStripProgressBar.Owner.Invoke(new Action<bool>(ShowProgress), show);
                return;
            }
            toolStripProgressBar.Visible = show;
            if (show)
            {
                toolStripProgressBar.MarqueeAnimationSpeed = 30;
            }
        }


        // Update connection status indicator

        private void UpdateConnectionStatus(bool connected)
        {
            if (toolStripStatusLabelConnection.Owner != null && toolStripStatusLabelConnection.Owner.InvokeRequired)
            {
                toolStripStatusLabelConnection.Owner.Invoke(new Action<bool>(UpdateConnectionStatus), connected);
                return;
            }
            toolStripStatusLabelConnection.Text = connected ? "✓ Connected (EF Core)" : "✗ Disconnected";
            toolStripStatusLabelConnection.ForeColor = connected ? Color.Green : Color.Red;
        }


        // Update the record count display

        private void UpdateRecordCount(int count)
        {
            if (toolStripStatusLabelRecords.Owner != null && toolStripStatusLabelRecords.Owner.InvokeRequired)
            {
                toolStripStatusLabelRecords.Owner.Invoke(new Action<int>(UpdateRecordCount), count);
                return;
            }
            toolStripStatusLabelRecords.Text = $"Records: {count}";
        }


        // Update the clock display every second

        private void timerClock_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabelTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        #endregion

        #region Theme Management


        // Toggle between dark and light mode

        private void toolStripBtnDarkMode_Click(object sender, EventArgs e)
        {
            _isDarkMode = toolStripBtnDarkMode.Checked;
            ApplyTheme();
            logger.Info($"Switched to {(_isDarkMode ? "Dark" : "Light")} mode");
        }


        // Apply the selected theme to all controls

        private void ApplyTheme()
        {
            Color bgColor = _isDarkMode ? _darkBg : _lightBg;
            Color fgColor = _isDarkMode ? _darkFg : _lightFg;
            Color panelBg = _isDarkMode ? Color.FromArgb(37, 37, 38) : Color.FromArgb(240, 240, 240);

            // Apply theme to main form
            this.BackColor = bgColor;
            this.ForeColor = fgColor;

            // Apply theme to tabs
            tabControl1.BackColor = bgColor;
            tabControl1.ForeColor = fgColor;

            foreach (TabPage tab in tabControl1.TabPages)
            {
                tab.BackColor = bgColor;
                tab.ForeColor = fgColor;
            }

            // Apply theme to all child controls
            foreach (Control ctrl in GetAllControls(this))
            {
                if (ctrl is GroupBox || ctrl is Panel)
                {
                    ctrl.BackColor = panelBg;
                    ctrl.ForeColor = fgColor;
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = _isDarkMode ? Color.FromArgb(60, 60, 60) : Color.White;
                    txt.ForeColor = fgColor;
                }
                else if (ctrl is ComboBox cbo)
                {
                    cbo.BackColor = _isDarkMode ? Color.FromArgb(60, 60, 60) : Color.White;
                    cbo.ForeColor = fgColor;
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.BackgroundColor = _isDarkMode ? Color.FromArgb(45, 45, 48) : Color.White;
                    dgv.ForeColor = fgColor;
                    dgv.DefaultCellStyle.BackColor = _isDarkMode ? Color.FromArgb(60, 60, 60) : Color.White;
                    dgv.DefaultCellStyle.ForeColor = fgColor;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = _isDarkMode ? Color.FromArgb(55, 55, 55) : Color.FromArgb(240, 240, 240);
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = _isDarkMode ? Color.FromArgb(45, 45, 48) : Color.FromArgb(230, 230, 230);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = fgColor;
                    dgv.EnableHeadersVisualStyles = false;
                }
                else if (ctrl is ListBox lst)
                {
                    lst.BackColor = _isDarkMode ? Color.FromArgb(60, 60, 60) : Color.White;
                    lst.ForeColor = fgColor;
                }
            }

            // Theme the chart control
            if (_isDarkMode)
            {
                chartAgeDistribution.BackColor = _darkBg;
                chartAgeDistribution.ChartAreas[0].BackColor = Color.FromArgb(60, 60, 60);
                chartAgeDistribution.ChartAreas[0].AxisX.LabelStyle.ForeColor = _darkFg;
                chartAgeDistribution.ChartAreas[0].AxisY.LabelStyle.ForeColor = _darkFg;
                chartAgeDistribution.ChartAreas[0].AxisX.LineColor = _darkFg;
                chartAgeDistribution.ChartAreas[0].AxisY.LineColor = _darkFg;
                chartAgeDistribution.Legends[0].BackColor = Color.FromArgb(60, 60, 60);
                chartAgeDistribution.Legends[0].ForeColor = _darkFg;
            }
            else
            {
                chartAgeDistribution.BackColor = _lightBg;
                chartAgeDistribution.ChartAreas[0].BackColor = Color.White;
                chartAgeDistribution.ChartAreas[0].AxisX.LabelStyle.ForeColor = _lightFg;
                chartAgeDistribution.ChartAreas[0].AxisY.LabelStyle.ForeColor = _lightFg;
                chartAgeDistribution.ChartAreas[0].AxisX.LineColor = Color.Gray;
                chartAgeDistribution.ChartAreas[0].AxisY.LineColor = Color.Gray;
                chartAgeDistribution.Legends[0].BackColor = Color.White;
                chartAgeDistribution.Legends[0].ForeColor = _lightFg;
            }
        }


        // Recursively get all controls in the form

        private IEnumerable<Control> GetAllControls(Control root)
        {
            foreach (Control control in root.Controls)
            {
                yield return control;
                foreach (Control child in GetAllControls(control))
                {
                    yield return child;
                }
            }
        }

        #endregion

        #region Data Loading


        // Load records from the database with pagination support

        private async Task LoadRecordsAsync()
        {
            try
            {
                // Cancel any existing load operations
                _cts?.Cancel();
                _cts = new CancellationTokenSource();

                UpdateStatus("Loading records...");
                ShowProgress(true);

                DataTable dt;

                // Load with pagination if enabled
                if (chkEnablePaging.Checked)
                {
                    _totalRecords = await _repository.GetTotalCountAsync();
                    _totalPages = (int)Math.Ceiling((double)_totalRecords / _pageSize);
                    dt = await _repository.GetPeoplePaginatedAsync(_currentPage, _pageSize);
                    UpdatePaginationUI();
                }
                else
                {
                    dt = await _repository.GetAllPeopleAsync();
                    _totalRecords = dt.Rows.Count;
                }

                dvgRecords.DataSource = dt;
                UpdateRecordCount(_totalRecords);
                UpdateStatus($"Loaded {dt.Rows.Count} records");
                logger.Info($"Loaded {dt.Rows.Count} records (Total: {_totalRecords})");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error loading records: {ex.Message}", true);
                logger.Error(ex, "Failed to load records");
                MessageBox.Show($"Error loading records: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        #endregion

        #region CRUD Operations


        // Save a new person to the database

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                UpdateStatus("Saving person...");
                ShowProgress(true);

                await _repository.AddPersonAsync(
                    txtName.Text.Trim(),
                    dateTimePicker1.Value,
                    txtEmail.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtAddress.Text.Trim()
                );

                MessageBox.Show("Person saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Person saved: {txtName.Text}");

                await LoadRecordsAsync();
                ClearFields();
                UpdateStatus("Person saved successfully");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error saving: {ex.Message}", true);
                logger.Error(ex, "Failed to save person");
                MessageBox.Show($"Error saving person: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Update an existing person in the database

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dvgRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select a person to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs())
                return;

            // Confirm before updating if the checkbox is enabled
            if (chkConfirmUpdate.Checked)
            {
                var result = MessageBox.Show("Are you sure you want to update this person?",
                    "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;
            }

            try
            {
                int id = Convert.ToInt32(dvgRecords.CurrentRow.Cells["Id"].Value);

                UpdateStatus("Updating person...");
                ShowProgress(true);

                await _repository.UpdatePersonAsync(
                    id,
                    txtName.Text.Trim(),
                    dateTimePicker1.Value,
                    txtEmail.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtAddress.Text.Trim()
                );

                MessageBox.Show("Person updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Person updated: ID {id}");

                await LoadRecordsAsync();
                ClearFields();
                UpdateStatus("Person updated successfully");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error updating: {ex.Message}", true);
                logger.Error(ex, "Failed to update person");
                MessageBox.Show($"Error updating person: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Delete a person from the database

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dvgRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select a person to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm before deleting if the checkbox is enabled
            if (chkConfirmDelete.Checked)
            {
                var result = MessageBox.Show("Are you sure you want to delete this person?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;
            }

            try
            {
                int id = Convert.ToInt32(dvgRecords.CurrentRow.Cells["Id"].Value);

                UpdateStatus("Deleting person...");
                ShowProgress(true);

                await _repository.DeletePersonAsync(id);

                MessageBox.Show("Person deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Person deleted: ID {id}");

                await LoadRecordsAsync();
                ClearFields();
                UpdateStatus("Person deleted successfully");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error deleting: {ex.Message}", true);
                logger.Error(ex, "Failed to delete person");
                MessageBox.Show($"Error deleting person: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        #endregion

        #region Search Operations


        // Handle search button click

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await PerformSearchAsync();
        }


        // Debounced search on text change - waits 500ms before searching

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _searchTimer?.Dispose();
            _searchTimer = new System.Threading.Timer(async _ =>
            {
                await PerformSearchAsync();
            }, null, 500, Timeout.Infinite);
        }


        // Execute search with filters

        private async Task PerformSearchAsync()
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Func<Task>(PerformSearchAsync));
                    return;
                }

                UpdateStatus("Searching...");
                ShowProgress(true);

                DataTable dt;

                // Use advanced filter if enabled
                if (chkAdvancedFilter.Checked && !string.IsNullOrWhiteSpace(txtFilterValue.Text))
                {
                    dt = await _repository.SearchAdvancedAsync(
                        cboFilterField.Text,
                        cboFilterOperator.Text,
                        txtFilterValue.Text
                    );
                }
                // Use simple search if text entered
                else if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    dt = await _repository.SearchPeopleAsync(txtSearch.Text);
                }
                // Load all if no search criteria
                else
                {
                    dt = await _repository.GetAllPeopleAsync();
                }

                dvgRecords.DataSource = dt;
                UpdateRecordCount(dt.Rows.Count);
                UpdateStatus($"Found {dt.Rows.Count} records");
                logger.Info($"Search completed: {dt.Rows.Count} results");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Search error: {ex.Message}", true);
                logger.Error(ex, "Search failed");
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Clear all search filters and reload data

        private async void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtFilterValue.Clear();
            cboFilterField.SelectedIndex = 0;
            cboFilterOperator.SelectedIndex = 0;
            await LoadRecordsAsync();
            logger.Info("Filters cleared");
        }

        #endregion

        #region Statistics


        // Refresh statistics display

        private async void btnRefreshStats_Click(object sender, EventArgs e)
        {
            await LoadStatisticsAsync();
        }


        /// Load and display database statistics

        private async Task LoadStatisticsAsync()
        {
            try
            {
                UpdateStatus("Loading statistics...");
                ShowProgress(true);

                var stats = await _repository.GetStatisticsAsync();

                // Update stat labels
                lblTotalRecords.Text = $"Total Records: {stats.TotalRecords}";
                lblAvgAge.Text = $"Average Age: {stats.AverageAge:F1} years";
                lblOldestPerson.Text = $"Oldest Person: {stats.OldestPerson} ({stats.OldestAge} years)";
                lblYoungestPerson.Text = $"Youngest Person: {stats.YoungestPerson} ({stats.YoungestAge} years)";
                lblRecordsThisMonth.Text = $"Added This Month: {stats.RecordsThisMonth}";
                lblRecordsThisYear.Text = $"Added This Year: {stats.RecordsThisYear}";

                // Update age distribution chart
                chartAgeDistribution.Series[0].Points.Clear();
                foreach (var ageGroup in stats.AgeDistribution.OrderBy(x => x.Key))
                {
                    chartAgeDistribution.Series[0].Points.AddXY(ageGroup.Key, ageGroup.Value);
                }

                UpdateStatus("Statistics loaded");
                logger.Info("Statistics refreshed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error loading statistics: {ex.Message}", true);
                logger.Error(ex, "Failed to load statistics");
                MessageBox.Show($"Error loading statistics: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Navigate to statistics tab

        private void toolStripBtnStats_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPageStatistics;
            _ = LoadStatisticsAsync();
        }

        #endregion

        #region Database Management


        // Initialize the EF Core database - creates if needed, applies migrations

        private async void btnInitDB_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateStatus("Checking database...");
                ShowProgress(true);

                // First, check if database already exists and has data
                bool alreadyExists = false;
                int existingRecords = 0;

                try
                {
                    using (var context = new AppDbContext())
                    {
                        if (await context.Database.CanConnectAsync())
                        {
                            alreadyExists = true;
                            existingRecords = await context.People.CountAsync();
                        }
                    }
                }
                catch { }

                if (alreadyExists)
                {
                    var result = MessageBox.Show(
                        $"Database already exists with {existingRecords} records.\n\n" +
                        "Do you want to:\n" +
                        "• YES - Verify database integrity\n" +
                        "• NO - Cancel operation\n\n" +
                        "Note: Existing data will NOT be deleted.",
                        "Database Already Exists",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result != DialogResult.Yes)
                    {
                        UpdateStatus("Initialization cancelled");
                        ShowProgress(false);
                        return;
                    }
                }
                else
                {
                    var result = MessageBox.Show(
                        "This will create a new database.\n\n" +
                        "Continue?",
                        "Initialize Database",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result != DialogResult.Yes)
                    {
                        UpdateStatus("Initialization cancelled");
                        ShowProgress(false);
                        return;
                    }
                }

                UpdateStatus("Initializing database...");

                var progress = new Progress<string>(message =>
                {
                    UpdateStatus(message);
                    logger.Info(message);
                });

                _cts = new CancellationTokenSource();
                await _repository.InitializeDatabaseAsync(progress, _cts.Token);

                UpdateConnectionStatus(true);

                // Get updated count
                using (var context = new AppDbContext())
                {
                    existingRecords = await context.People.CountAsync();
                }

                UpdateStatus($"Database verified - {existingRecords} records");

                MessageBox.Show(
                    $"Database is ready!\n\n" +
                    $"Records: {existingRecords}\n\n" +
                    "You can add, edit, or import data.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                UpdateRecordCount(existingRecords);
                await LoadRecordsAsync();
            }
            catch (Exception ex)
            {
                UpdateStatus($"Initialization failed: {ex.Message}", true);
                logger.Error(ex, "Database initialization failed");
                MessageBox.Show($"Database initialization failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Test the database connection

        private async void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateStatus("Testing connection...");
                ShowProgress(true);

                bool connected = await _repository.TestConnectionAsync();

                if (connected)
                {
                    UpdateConnectionStatus(true);
                    MessageBox.Show("Connection successful!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    logger.Info("Connection test successful");
                }
                else
                {
                    UpdateConnectionStatus(false);
                    MessageBox.Show("Connection failed!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    logger.Warn("Connection test failed");
                }
            }
            catch (Exception ex)
            {
                UpdateConnectionStatus(false);
                logger.Error(ex, "Connection test error");
                MessageBox.Show($"Connection test failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        #endregion

        #region Bulk Operations


        // Bulk delete people older than specified age

        private async void btnBulkDeleteOlderThan_Click(object sender, EventArgs e)
        {
            int age = (int)numericUpDownAge.Value;

            var result = MessageBox.Show(
                $"This will permanently delete all people older than {age} years.\n\n" +
                "This action cannot be undone!\n\n" +
                "Are you sure?",
                "Confirm Bulk Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                UpdateStatus($"Deleting people older than {age}...");
                ShowProgress(true);

                int deletedCount = await _repository.BulkDeleteOlderThanAsync(age);

                MessageBox.Show($"Successfully deleted {deletedCount} records.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Bulk deleted {deletedCount} records older than {age}");

                await LoadRecordsAsync();
                UpdateStatus($"Deleted {deletedCount} records");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Bulk delete failed: {ex.Message}", true);
                logger.Error(ex, "Bulk delete failed");
                MessageBox.Show($"Bulk delete failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Generate 100 fake people using Bogus library - great for testing!

        private async void btnGenerateFake_Click(object sender, EventArgs e)
        {
            try
            {
                // Configure Bogus to generate realistic fake data
                var faker = new Faker<Models.Person>()
                    .RuleFor(p => p.Name, f => f.Name.FullName())
                    .RuleFor(p => p.Birthday, f => f.Date.Past(80, DateTime.Now.AddYears(-18)))
                    .RuleFor(p => p.Email, f => f.Internet.Email())
                    .RuleFor(p => p.Phone, f => f.Phone.PhoneNumber())
                    .RuleFor(p => p.Address, f => f.Address.FullAddress());

                var people = faker.Generate(100);

                UpdateStatus("Generating fake data...");
                ShowProgress(true);

                await _repository.BulkInsertAsync(people);

                MessageBox.Show("100 fake records generated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info("Generated 100 fake records");

                await LoadRecordsAsync();
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error generating data: {ex.Message}", true);
                logger.Error(ex, "Failed to generate fake data");
                MessageBox.Show($"Error generating data:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        #endregion

        #region Export Operations

        private async void btnExportCSV_Click(object sender, EventArgs e)
        {
            await ExportToCSVAsync();
        }


        // Export data to CSV file

        private async Task ExportToCSVAsync()
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = $"People_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                UpdateStatus("Exporting to CSV...");
                ShowProgress(true);

                // Export filtered data or all data based on checkbox
                var dt = chkExportFiltered.Checked
                    ? (DataTable)dvgRecords.DataSource
                    : await _repository.GetAllPeopleAsync();

                using (var writer = new StreamWriter(saveDialog.FileName, false, Encoding.UTF8))
                {
                    // Write header row
                    var headers = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName);
                    await writer.WriteLineAsync(string.Join(",", headers));

                    // Write data rows
                    foreach (DataRow row in dt.Rows)
                    {
                        var fields = row.ItemArray.Select(f => $"\"{f}\"");
                        await writer.WriteLineAsync(string.Join(",", fields));
                    }
                }

                MessageBox.Show($"Data exported successfully to:\n{saveDialog.FileName}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Exported {dt.Rows.Count} records to CSV");
                UpdateStatus("Export completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Export failed: {ex.Message}", true);
                logger.Error(ex, "CSV export failed");
                MessageBox.Show($"Export failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        private async void btnExportExcel_Click(object sender, EventArgs e)
        {
            await ExportToExcelAsync();
        }


        // Export data to Excel file using EPPlus

        private async Task ExportToExcelAsync()
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = $"People_Export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                UpdateStatus("Exporting to Excel...");
                ShowProgress(true);

                var dt = chkExportFiltered.Checked
                    ? (DataTable)dvgRecords.DataSource
                    : await _repository.GetAllPeopleAsync();

                await Task.Run(() =>
                {
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("People");

                        // Add headers with bold formatting
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            worksheet.Cells[1, i + 1].Value = dt.Columns[i].ColumnName;
                            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        }

                        // Add data rows
                        for (int row = 0; row < dt.Rows.Count; row++)
                        {
                            for (int col = 0; col < dt.Columns.Count; col++)
                            {
                                worksheet.Cells[row + 2, col + 1].Value = dt.Rows[row][col];
                            }
                        }

                        // Auto-fit columns for better readability
                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveDialog.FileName));
                    }
                });

                MessageBox.Show($"Data exported successfully to:\n{saveDialog.FileName}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Exported {dt.Rows.Count} records to Excel");
                UpdateStatus("Export completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Export failed: {ex.Message}", true);
                logger.Error(ex, "Excel export failed");
                MessageBox.Show($"Export failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        private async void btnExportPDF_Click(object sender, EventArgs e)
        {
            await ExportToPDFAsync();
        }


        // Export data to PDF using iTextSharp

        private async Task ExportToPDFAsync()
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    FileName = $"People_Export_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                UpdateStatus("Exporting to PDF...");
                ShowProgress(true);

                var dt = chkExportFiltered.Checked
                    ? (DataTable)dvgRecords.DataSource
                    : await _repository.GetAllPeopleAsync();

                await Task.Run(() =>
                {
                    // Use landscape orientation for better table fit
                    Document document = new Document(PageSize.A4.Rotate());
                    PdfWriter.GetInstance(document, new FileStream(saveDialog.FileName, FileMode.Create));
                    document.Open();

                    // Add title with timestamp
                    document.Add(new Paragraph($"People Database Export - {DateTime.Now:yyyy-MM-dd HH:mm:ss}"));
                    document.Add(new Paragraph("\n"));

                    // Create table with all columns
                    PdfPTable table = new PdfPTable(dt.Columns.Count);

                    // Add headers
                    foreach (DataColumn column in dt.Columns)
                    {
                        table.AddCell(new Phrase(column.ColumnName));
                    }

                    // Add data rows
                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (var item in row.ItemArray)
                        {
                            table.AddCell(new Phrase(item?.ToString() ?? ""));
                        }
                    }

                    document.Add(table);
                    document.Close();
                });

                MessageBox.Show($"Data exported successfully to:\n{saveDialog.FileName}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Exported {dt.Rows.Count} records to PDF");
                UpdateStatus("Export completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Export failed: {ex.Message}", true);
                logger.Error(ex, "PDF export failed");
                MessageBox.Show($"Export failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        private async void btnExportJson_Click(object sender, EventArgs e)
        {
            await ExportToJsonAsync();
        }


        // Export data to JSON file with nice formatting

        private async Task ExportToJsonAsync()
        {
            try
            {
                logger.Info("Starting JSON export");

                var saveDialog = new SaveFileDialog
                {
                    Filter = "JSON files (*.json)|*.json",
                    FileName = $"People_Export_{DateTime.Now:yyyyMMdd_HHmmss}.json"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                UpdateStatus("Exporting to JSON...");
                ShowProgress(true);

                var dt = chkExportFiltered.Checked
                    ? (DataTable)dvgRecords.DataSource
                    : await _repository.GetAllPeopleAsync();

                // Convert DataTable to list of DTOs for clean JSON
                var people = new List<PersonExportDto>();
                foreach (DataRow row in dt.Rows)
                {
                    people.Add(new PersonExportDto
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"]?.ToString(),
                        Birthday = Convert.ToDateTime(row["Birthday"]),
                        Age = Convert.ToInt32(row["Age"]),
                        Email = row["Email"]?.ToString(),
                        Phone = row["Phone"]?.ToString(),
                        Address = row["Address"]?.ToString()
                    });
                }

                // Serialize with nice formatting
                var json = JsonConvert.SerializeObject(people, Formatting.Indented,
                    new JsonSerializerSettings
                    {
                        DateFormatString = "yyyy-MM-dd",
                        NullValueHandling = NullValueHandling.Ignore
                    });

                await Task.Run(() => File.WriteAllText(saveDialog.FileName, json));

                MessageBox.Show($"Data exported successfully to:\n{saveDialog.FileName}\n\nRecords exported: {people.Count}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Exported {people.Count} records to JSON");
                UpdateStatus("Export completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Export failed: {ex.Message}", true);
                logger.Error(ex, "JSON export failed");
                MessageBox.Show($"Export failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Export data to XML file

        private async Task ExportToXmlAsync()
        {
            try
            {
                logger.Info("Starting XML export");

                var saveDialog = new SaveFileDialog
                {
                    Filter = "XML files (*.xml)|*.xml",
                    FileName = $"People_Export_{DateTime.Now:yyyyMMdd_HHmmss}.xml"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                UpdateStatus("Exporting to XML...");
                ShowProgress(true);

                var dt = chkExportFiltered.Checked
                    ? (DataTable)dvgRecords.DataSource
                    : await _repository.GetAllPeopleAsync();

                // Convert DataTable to list of DTOs
                var people = new List<PersonExportDto>();
                foreach (DataRow row in dt.Rows)
                {
                    people.Add(new PersonExportDto
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"]?.ToString(),
                        Birthday = Convert.ToDateTime(row["Birthday"]),
                        Age = Convert.ToInt32(row["Age"]),
                        Email = row["Email"]?.ToString(),
                        Phone = row["Phone"]?.ToString(),
                        Address = row["Address"]?.ToString()
                    });
                }

                var wrapper = new PeopleExportWrapper { People = people };

                await Task.Run(() =>
                {
                    var serializer = new XmlSerializer(typeof(PeopleExportWrapper));
                    using (var writer = new StreamWriter(saveDialog.FileName))
                    {
                        serializer.Serialize(writer, wrapper);
                    }
                });

                MessageBox.Show($"Data exported successfully to:\n{saveDialog.FileName}\n\nRecords exported: {people.Count}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Exported {people.Count} records to XML");
                UpdateStatus("Export completed");       
            }
            catch (Exception ex)
            {
                UpdateStatus($"Export failed: {ex.Message}", true);
                logger.Error(ex, "XML export failed");
                MessageBox.Show($"Export failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        /// <summary>
/// Navigate to export tab
/// </summary>
private void toolStripBtnExport_Click(object sender, EventArgs e)
{
    tabControl1.SelectedTab = tabPageBulkOps;
}

        #endregion

        #region Import Operations


        // Browse for import file

        private void btnBrowseImport_Click(object sender, EventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*"
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                txtImportFile.Text = openDialog.FileName;
            }
        }


        // Import data from CSV file

        private async void btnImportCSV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImportFile.Text))
            {
                MessageBox.Show("Please select a file to import.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UpdateStatus("Importing from CSV...");
                ShowProgress(true);

                var people = new List<Models.Person>();

                using (var reader = new StreamReader(txtImportFile.Text))
                {
                    await reader.ReadLineAsync(); // Skip header row

                    string line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var fields = line.Split(',');
                        if (fields.Length >= 5)
                        {
                            people.Add(new Models.Person
                            {
                                Name = fields[0].Trim('"'),
                                Birthday = DateTime.Parse(fields[1].Trim('"')),
                                Email = fields[2].Trim('"'),
                                Phone = fields[3].Trim('"'),
                                Address = fields[4].Trim('"')
                            });
                        }
                    }
                }

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from CSV");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Import failed: {ex.Message}", true);
                logger.Error(ex, "CSV import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Import data from Excel file

        private async void btnImportExcel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImportFile.Text))
            {
                MessageBox.Show("Please select a file to import.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UpdateStatus("Importing from Excel...");
                ShowProgress(true);

                var people = await Task.Run(() =>
                {
                    var list = new List<Models.Person>();
                    using (var package = new ExcelPackage(new FileInfo(txtImportFile.Text)))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        // Start at row 2 to skip header
                        for (int row = 2; row <= rowCount; row++)
                        {
                            list.Add(new Models.Person
                            {
                                Name = worksheet.Cells[row, 1].Value?.ToString(),
                                Birthday = DateTime.Parse(worksheet.Cells[row, 2].Value?.ToString() ?? DateTime.Now.ToString()),
                                Email = worksheet.Cells[row, 3].Value?.ToString(),
                                Phone = worksheet.Cells[row, 4].Value?.ToString(),
                                Address = worksheet.Cells[row, 5].Value?.ToString()
                            });
                        }
                    }
                    return list;
                });

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from Excel");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Import failed: {ex.Message}", true);
                logger.Error(ex, "Excel import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Import data from JSON file
        /// <summary>
        /// Import from JSON button click handler
        /// </summary>
        private async void btnImportJson_Click(object sender, EventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                Title = "Select JSON file to import"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                UpdateStatus("Importing from JSON...");
                ShowProgress(true);

                var json = await Task.Run(() => File.ReadAllText(openDialog.FileName));
                var importedPeople = JsonConvert.DeserializeObject<List<PersonExportDto>>(json);

                if (importedPeople == null || importedPeople.Count == 0)
                {
                    MessageBox.Show("No valid data found in JSON file.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var people = importedPeople.Select(dto => new Models.Person
                {
                    Name = dto.Name,
                    Birthday = dto.Birthday,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Address = dto.Address
                }).ToList();

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records from JSON!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from JSON");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (JsonException jex)
            {
                UpdateStatus($"Invalid JSON format: {jex.Message}", true);
                logger.Error(jex, "JSON import failed - invalid format");
                MessageBox.Show($"Invalid JSON format:\n{jex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                UpdateStatus($"Import failed: {ex.Message}", true);
                logger.Error(ex, "JSON import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Import data from XML file
        /// <summary>
        /// Import from XML button click handler
        /// </summary>
        private async void btnImportXml_Click(object sender, EventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "XML files (*.xml)|*.xml",
                Title = "Select XML file to import"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                UpdateStatus("Importing from XML...");
                ShowProgress(true);

                var wrapper = await Task.Run(() =>
                {
                    var serializer = new XmlSerializer(typeof(PeopleExportWrapper));
                    using (var reader = new StreamReader(openDialog.FileName))
                    {
                        return (PeopleExportWrapper)serializer.Deserialize(reader);
                    }
                });

                if (wrapper?.People == null || wrapper.People.Count == 0)
                {
                    MessageBox.Show("No valid data found in XML file.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var people = wrapper.People.Select(dto => new Models.Person
                {
                    Name = dto.Name,
                    Birthday = dto.Birthday,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Address = dto.Address
                }).ToList();

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records from XML!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from XML");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (InvalidOperationException iex)
            {
                UpdateStatus($"Invalid XML format: {iex.Message}", true);
                logger.Error(iex, "XML import failed - invalid format");
                MessageBox.Show($"Invalid XML format:\n{iex.Message}\n\nPlease ensure the XML was exported from this application.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                UpdateStatus($"Import failed: {ex.Message}", true);
                logger.Error(ex, "XML import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }


        // Import data from PDF file
        /// <summary>
        /// Import data from PDF file (Note: PDF text extraction has limitations)
        /// </summary>
        private async void btnImportPdf_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "PDF Import Limitation:\n\n" +
                "Importing structured data from PDF is complex and may not be accurate.\n" +
                "It's recommended to use CSV, Excel, JSON, or XML formats for importing.\n\n" +
                "PDF import will attempt to extract text, but results may vary.",
                "PDF Import",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            var openDialog = new OpenFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Select PDF file to import"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                UpdateStatus("Importing from PDF...");
                ShowProgress(true);

                // Note: PDF text extraction is complex and may require iTextSharp's PdfReader
                // This is a basic implementation - production apps should use more robust parsing
                var extractedText = await Task.Run(() =>
                {
                    var text = new StringBuilder();
                    using (var reader = new PdfReader(openDialog.FileName))
                    {
                        for (int page = 1; page <= reader.NumberOfPages; page++)
                        {
                            text.Append(iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page));
                        }
                    }
                    return text.ToString();
                });

                MessageBox.Show(
                    "PDF text extraction completed.\n\n" +
                    "However, automatic parsing of PDF tables into database records is not reliable.\n\n" +
                    "Please use CSV, Excel, JSON, or XML for data import.",
                    "PDF Import Not Recommended",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                logger.Warn("PDF import attempted - format not recommended for structured data");
                UpdateStatus("PDF import not suitable for structured data", true);
            }
            catch (Exception ex)
            {
                UpdateStatus($"PDF import failed: {ex.Message}", true);
                logger.Error(ex, "PDF import failed");
                MessageBox.Show($"PDF import failed:\n{ex.Message}\n\nPlease use CSV, Excel, JSON, or XML formats.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        #endregion

        #region Backup/Restore Operations

        /// <summary>
        /// Browse for backup file location
        /// </summary>
        private void btnBrowseBackup_Click(object sender, EventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                FileName = $"Backup_{DateTime.Now:yyyyMMdd_HHmmss}.json"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                txtBackupPath.Text = saveDialog.FileName;
            }
        }

        /// <summary>
        /// Create a backup of all database records to JSON
        /// </summary>
        private async void btnBackupData_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBackupPath.Text))
            {
                MessageBox.Show("Please specify a backup file path.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UpdateStatus("Creating backup...");
                ShowProgress(true);

                var dt = await _repository.GetAllPeopleAsync();
                var json = JsonConvert.SerializeObject(dt, Formatting.Indented);

                // Use Task.Run for .NET Framework 4.7.2 compatibility
                await Task.Run(() => File.WriteAllText(txtBackupPath.Text, json));

                MessageBox.Show($"Backup created successfully!\n\nRecords backed up: {dt.Rows.Count}\nFile: {txtBackupPath.Text}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Backup created with {dt.Rows.Count} records");
                UpdateStatus("Backup completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Backup failed: {ex.Message}", true);
                logger.Error(ex, "Backup failed");
                MessageBox.Show($"Backup failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        // Restore data from a backup file

        private async void btnRestoreData_Click(object sender, EventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            var result = MessageBox.Show(
                "This will restore data from the backup file.\n\n" +
                "Warning: This will add all records from the backup.\n" +
                "Duplicate records may be created if they already exist.\n\n" +
                "Continue?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                UpdateStatus("Restoring from backup...");
                ShowProgress(true);

                // Use Task.Run for .NET Framework 4.7.2 compatibility
                var json = await Task.Run(() => File.ReadAllText(openDialog.FileName));
                var dt = JsonConvert.DeserializeObject<DataTable>(json);

                var people = new List<Models.Person>();
                foreach (DataRow row in dt.Rows)
                {
                    people.Add(new Models.Person
                    {
                        Name = row["Name"].ToString(),
                        Birthday = Convert.ToDateTime(row["Birthday"]),
                        Email = row["Email"].ToString(),
                        Phone = row["Phone"].ToString(),
                        Address = row["Address"].ToString()
                    });
                }

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully restored {people.Count} records!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Restored {people.Count} records from backup");

                await LoadRecordsAsync();
                UpdateStatus("Restore completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Restore failed: {ex.Message}", true);
                logger.Error(ex, "Restore failed");
                MessageBox.Show($"Restore failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        #endregion

        #region Pagination


        // Toggle pagination on/off

        private void chkEnablePaging_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = chkEnablePaging.Checked;
            numericPageSize.Enabled = enabled;
            btnFirstPage.Enabled = enabled;
            btnPrevPage.Enabled = enabled;
            btnNextPage.Enabled = enabled;
            btnLastPage.Enabled = enabled;

            if (enabled)
            {
                _pageSize = (int)numericPageSize.Value;
                _currentPage = 1;
                _ = LoadRecordsAsync();
            }
            else
            {
                _ = LoadRecordsAsync();
            }

            logger.Info($"Pagination {(enabled ? "enabled" : "disabled")}");
        }

        private async void btnFirstPage_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            await LoadRecordsAsync();
        }

        private async void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadRecordsAsync();
            }
        }

        private async void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                await LoadRecordsAsync();
            }
        }

        private async void btnLastPage_Click(object sender, EventArgs e)
        {
            _currentPage = _totalPages;
            await LoadRecordsAsync();
        }


        // Update pagination button states and info label

        private void UpdatePaginationUI()
        {
            lblPageInfo.Text = $"Page {_currentPage} of {_totalPages}";
            btnPrevPage.Enabled = _currentPage > 1;
            btnFirstPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
            btnLastPage.Enabled = _currentPage < _totalPages;
        }

        #endregion

        #region Auto-Refresh


        //Toggle auto-refresh feature

        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = chkAutoRefresh.Checked;
            numericAutoRefresh.Enabled = enabled;
            timerAutoRefresh.Enabled = enabled;

            if (enabled)
            {
                timerAutoRefresh.Interval = (int)numericAutoRefresh.Value * 1000;
                logger.Info($"Auto-refresh enabled: {numericAutoRefresh.Value} seconds");
            }
            else
            {
                logger.Info("Auto-refresh disabled");
            }
        }


        // Auto-refresh timer tick - reload data

        private async void timerAutoRefresh_Tick(object sender, EventArgs e)
        {
            await LoadRecordsAsync();
            logger.Debug("Auto-refresh triggered");
        }

        #endregion

        #region UI Helpers


        //Load selected row data into input fields

        private void dvgRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dvgRecords.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Birthday"].Value);
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";

                logger.Debug($"Selected person ID: {row.Cells["Id"].Value}");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error loading person details");
            }
        }


        // Calculate and display age when birthday changes


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            var age = DateTime.Today.Year - dateTimePicker1.Value.Year;
            if (dateTimePicker1.Value.Date > DateTime.Today.AddYears(-age)) age--;
            lblAge.Text = $"(Age: {age})";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        // Clear all input fields

        private void ClearFields()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            dateTimePicker1.Value = DateTime.Now;
            lblAge.Text = "(Age: --)";
            dvgRecords.ClearSelection();
        }


        // Validate form inputs before saving/updating

        private bool ValidateInputs()
        {
            // Name is required
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Validate email format if provided
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!emailRegex.IsMatch(txtEmail.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }

            return true;
        }


        // Toggle advanced filter panel visibility

        private void chkAdvancedFilter_CheckedChanged(object sender, EventArgs e)
        {
            panelAdvancedFilter.Visible = chkAdvancedFilter.Checked;
        }

        // Toolbar button handlers
        private void toolStripBtnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            tabControl1.SelectedTab = tabPageManage;
            txtName.Focus();
        }

        private void toolStripBtnSave_Click(object sender, EventArgs e)
        {
            btnSave_Click(sender, e);
        }

        private void toolStripBtnDelete_Click(object sender, EventArgs e)
        {
            btnDelete_Click(sender, e);
        }

        private async void toolStripBtnRefresh_Click(object sender, EventArgs e)
        {
            await LoadRecordsAsync();
        }


        //Open the logs directory in Windows Explorer

        private void btnViewLogs_Click(object sender, EventArgs e)
        {
            try
            {
                var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                if (Directory.Exists(logPath))
                {
                    System.Diagnostics.Process.Start("explorer.exe", logPath);
                }
                else
                {
                    MessageBox.Show("Logs directory not found.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to open logs directory");
                MessageBox.Show($"Failed to open logs:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Custom NLog Target Classes


        //Custom NLog target for displaying logs in a ListBox control
        //Keeps the most recent 50 log entries

        public class ListBoxTarget : TargetWithLayout
        {
            private ListBox _listBox;
            private const int MaxItems = 50;

            public ListBoxTarget(ListBox listBox)
            {
                _listBox = listBox;
            }

            protected override void Write(LogEventInfo logEvent)
            {
                string message = this.Layout.Render(logEvent);

                // Thread-safe UI update
                if (_listBox.InvokeRequired)
                {
                    _listBox.Invoke(new Action(() => AddMessage(message)));
                }
                else
                {
                    AddMessage(message);
                }
            }

            private void AddMessage(string message)
            {
                // Add to top (most recent first)
                _listBox.Items.Insert(0, message);

                // Keep only the most recent MaxItems entries
                while (_listBox.Items.Count > MaxItems)
                {
                    _listBox.Items.RemoveAt(_listBox.Items.Count - 1);
                }
            }
        }

        #endregion

        #region Export/Import DTOs


        //Data transfer object for exporting person records

        public class PersonExportDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime Birthday { get; set; }
            public int Age { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
        }


        // Wrapper class for XML serialization

        [XmlRoot("People")]
        public class PeopleExportWrapper
        {
            [XmlElement("Person")]
            public List<PersonExportDto> People { get; set; }
        }

        #endregion

        #region Settings Management

        /// <summary>
        /// Apply loaded settings to the application
        /// </summary>
        private void ApplySettings()
        {
            // Apply UI settings
            _isDarkMode = _appSettings.DarkMode;
            toolStripBtnDarkMode.Checked = _isDarkMode;

            // Apply window size if enabled
            if (_appSettings.RememberWindowSize)
            {
                this.Width = _appSettings.WindowWidth;
                this.Height = _appSettings.WindowHeight;
                this.WindowState = _appSettings.WindowMaximized ? FormWindowState.Maximized : FormWindowState.Normal;
            }

            // Apply auto-refresh settings
            chkAutoRefresh.Checked = _appSettings.AutoRefreshEnabled;
            numericAutoRefresh.Value = _appSettings.AutoRefreshInterval;
            numericAutoRefresh.Enabled = _appSettings.AutoRefreshEnabled;
            timerAutoRefresh.Enabled = _appSettings.AutoRefreshEnabled;
            if (_appSettings.AutoRefreshEnabled)
            {
                timerAutoRefresh.Interval = _appSettings.AutoRefreshInterval * 1000;
            }

            // Apply confirmation settings
            chkConfirmDelete.Checked = _appSettings.ConfirmDelete;
            chkConfirmUpdate.Checked = _appSettings.ConfirmUpdate;

            // Apply pagination settings
            chkEnablePaging.Checked = _appSettings.PagingEnabled;
            numericPageSize.Value = _appSettings.PageSize;
            numericPageSize.Enabled = _appSettings.PagingEnabled;
            _pageSize = _appSettings.PageSize;

            // Apply toolbar/statusbar visibility
            toolStrip1.Visible = _appSettings.ShowToolbar;
            statusStrip1.Visible = _appSettings.ShowStatusBar;

            logger.Info("All settings applied successfully");
        }


        /// Save current application state to settings

        private void SaveCurrentSettings()
        {
            // Update settings from current form state
            _appSettings.DarkMode = _isDarkMode;
            _appSettings.WindowWidth = this.Width;
            _appSettings.WindowHeight = this.Height;

            SettingsManager.SaveSettings(_appSettings);
        }

        /// <summary>
        /// Show settings dialog
        /// </summary>
        private void ShowSettings()
        {
            using (var settingsForm = new SettingsForm(_appSettings))
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    _appSettings = settingsForm.GetSettings();
                    SettingsManager.SaveSettings(_appSettings);
                    ApplySettings();
                    ApplyTheme();

                    MessageBox.Show("Settings saved successfully!\n\nSome settings may require restarting the application.",
                        "Settings Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    logger.Info("Settings updated by user");
                }
            }
        }


        /// Open settings dialog

        private void toolStripBtnSettings_Click(object sender, EventArgs e)
        {
            ShowSettings();
        }


        /// Save settings when form is closing

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveCurrentSettings();
            logger.Info("Application closing - settings saved");
        }

        #endregion

        /// <summary>
        /// Smart import - automatically detects file format and imports accordingly
        /// </summary>
        private async void btnSmartImport_Click(object sender, EventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "Supported files|*.csv;*.xlsx;*.json;*.xml|CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx|JSON files (*.json)|*.json|XML files (*.xml)|*.xml|All files (*.*)|*.*",
                Title = "Select file to import"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            txtImportFile.Text = openDialog.FileName;
            string extension = Path.GetExtension(openDialog.FileName).ToLower();

            switch (extension)
            {
                case ".csv":
                    await ImportFromCSVAsync(openDialog.FileName);
                    break;
                case ".xlsx":
                    await ImportFromExcelAsync(openDialog.FileName);
                    break;
                case ".json":
                    await ImportFromJsonAsync(openDialog.FileName);
                    break;
                case ".xml":
                    await ImportFromXmlAsync(openDialog.FileName);
                    break;
                default:
                    MessageBox.Show($"Unsupported file format: {extension}\n\nSupported formats: CSV, Excel (.xlsx), JSON, XML",
                        "Unsupported Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        /// <summary>
        /// Extract CSV import logic to reusable method
        /// </summary>
        private async Task ImportFromCSVAsync(string filePath)
        {
            try
            {
                UpdateStatus("Importing from CSV...");
                ShowProgress(true);

                var people = new List<Models.Person>();

                using (var reader = new StreamReader(filePath))
                {
                    await reader.ReadLineAsync(); // Skip header

                    string line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var fields = line.Split(',');
                        if (fields.Length >= 5)
                        {
                            people.Add(new Models.Person
                            {
                                Name = fields[0].Trim('"'),
                                Birthday = DateTime.Parse(fields[1].Trim('"')),
                                Email = fields[2].Trim('"'),
                                Phone = fields[3].Trim('"'),
                                Address = fields[4].Trim('"')
                            });
                        }
                    }
                }

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records from CSV!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from CSV");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"CSV import failed: {ex.Message}", true);
                logger.Error(ex, "CSV import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        /// <summary>
        /// Extract Excel import logic to reusable method
        /// </summary>
        private async Task ImportFromExcelAsync(string filePath)
        {
            try
            {
                UpdateStatus("Importing from Excel...");
                ShowProgress(true);

                var people = await Task.Run(() =>
                {
                    var list = new List<Models.Person>();
                    using (var package = new ExcelPackage(new FileInfo(filePath)))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            list.Add(new Models.Person
                            {
                                Name = worksheet.Cells[row, 1].Value?.ToString(),
                                Birthday = DateTime.Parse(worksheet.Cells[row, 2].Value?.ToString() ?? DateTime.Now.ToString()),
                                Email = worksheet.Cells[row, 3].Value?.ToString(),
                                Phone = worksheet.Cells[row, 4].Value?.ToString(),
                                Address = worksheet.Cells[row, 5].Value?.ToString()
                            });
                        }
                    }
                    return list;
                });

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from Excel");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Excel import failed: {ex.Message}", true);
                logger.Error(ex, "Excel import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        /// <summary>
        /// Extract JSON import logic to reusable method
        /// </summary>
        private async Task ImportFromJsonAsync(string filePath)
        {
            try
            {
                UpdateStatus("Importing from JSON...");
                ShowProgress(true);

                var json = await Task.Run(() => File.ReadAllText(filePath));
                var importedPeople = JsonConvert.DeserializeObject<List<PersonExportDto>>(json);

                if (importedPeople == null || importedPeople.Count == 0)
                {
                    MessageBox.Show("No valid data found in JSON file.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var people = importedPeople.Select(dto => new Models.Person
                {
                    Name = dto.Name,
                    Birthday = dto.Birthday,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Address = dto.Address
                }).ToList();

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from JSON");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"JSON import failed: {ex.Message}", true);
                logger.Error(ex, "JSON import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }

        
        //tract XML import logic to reusable method
       
        private async Task ImportFromXmlAsync(string filePath)
        {
            try
            {
                UpdateStatus("Importing from XML...");
                ShowProgress(true);

                var wrapper = await Task.Run(() =>
                {
                    var serializer = new XmlSerializer(typeof(PeopleExportWrapper));
                    using (var reader = new StreamReader(filePath))
                    {
                        return (PeopleExportWrapper)serializer.Deserialize(reader);
                    }
                });

                if (wrapper?.People == null || wrapper.People.Count == 0)
                {
                    MessageBox.Show("No valid data found in XML file.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var people = wrapper.People.Select(dto => new Models.Person
                {
                    Name = dto.Name,
                    Birthday = dto.Birthday,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Address = dto.Address
                }).ToList();

                await _repository.BulkInsertAsync(people);

                MessageBox.Show($"Successfully imported {people.Count} records!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                logger.Info($"Imported {people.Count} records from XML");

                await LoadRecordsAsync();
                UpdateStatus("Import completed");
            }
            catch (Exception ex)
            {
                UpdateStatus($"XML import failed: {ex.Message}", true);
                logger.Error(ex, "XML import failed");
                MessageBox.Show($"Import failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowProgress(false);
            }
        }
    }
}
   
