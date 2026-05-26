using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using NLog;

namespace Databasework
{
    public partial class MainForm : Form
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private DatabaseHelper _dbHelper;

        public MainForm()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            Logger.Info("Application started");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Test database connection
            if (_dbHelper.TestConnection())
            {
                MessageBox.Show("Database connected successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                Logger.Warn("Failed to connect to database on startup");
                MessageBox.Show("Failed to connect to database. Check the Output window for details.", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Populate numeric dropdown
            for (int i = 1; i <= 100; i++)
            {
                numericComboBox.Items.Add(i);
            }
            
            // Populate category combo box
            comboBox1.Items.AddRange(new object[] { "Member", "Volunteer", "Guest", "Staff" });
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT PersonID, Name, Birthday, NumericValue, Category, CreatedDate FROM People ORDER BY CreatedDate DESC";
                DataTable data = _dbHelper.ExecuteQuery(query);
                dataGridView1.DataSource = data;
                Logger.Info("Data loaded into grid successfully");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to load data");
                Logger.Warn("Data loading operation failed");
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                DateTime birthday = dateTimePicker1.Value;
                
                if (string.IsNullOrWhiteSpace(name))
                {
                    Logger.Warn("Attempted to save with empty name field");
                    MessageBox.Show("Please enter a name.", "Validation", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "INSERT INTO People (Name, Birthday, NumericValue, Category) VALUES (@Name, @Birthday, @NumericValue, @Category)";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Birthday", birthday),
                    new SqlParameter("@NumericValue", numericComboBox.SelectedItem ?? DBNull.Value),
                    new SqlParameter("@Category", comboBox1.SelectedItem?.ToString() ?? (object)DBNull.Value)
                };

                _dbHelper.ExecuteNonQuery(query, parameters);
                Logger.Info($"Record saved: {name}, {birthday:yyyy-MM-dd}");
                
                MessageBox.Show("Record saved successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadData(); // Refresh the grid
                
                // Clear form
                txtName.Clear();
                dateTimePicker1.Value = DateTime.Now;
                numericComboBox.SelectedIndex = -1;
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to save record");
                Logger.Warn($"Save operation failed for name: {txtName.Text}");
                MessageBox.Show($"Error saving record: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}