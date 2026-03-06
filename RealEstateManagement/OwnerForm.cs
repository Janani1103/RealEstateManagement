using System.Data;
using System.Data.SqlClient;


namespace RealEstateManagement
{
    public partial class OwnerForm : Form
    {
        string connectionString = DatabaseConfig.ConnectionString;
        SqlConnection connection;
        SqlDataAdapter adapter;
        DataTable dataTable;
        public OwnerForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            dataGridView.ReadOnly = false;
            dataGridView.AllowUserToDeleteRows = true;

        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                string sql = "INSERT INTO Owner (Id, Name, Phone, Email, Address) VALUES (@Id, @Name, @Phone, @Email, @Address)";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", idTextBox.Text.Trim()); // Assuming Id is a unique identifier
                command.Parameters.AddWithValue("@Name", nameTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Phone", phoneTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Email", emailTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Address", addressRichTextBox.Text.Trim());
                command.ExecuteNonQuery();
                MessageBox.Show("Owner added successfully.");
                dataTable.Clear();
                adapter.Fill(dataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding owner: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void OwnerForm_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                string sql = "Select * from Owner";
                adapter = new SqlDataAdapter(sql, connection);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                dataGridView.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }

        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                adapter.Update(dataTable);
                MessageBox.Show("Changes saved successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving changes: " + ex.Message);
            }

        }

        private void showPropertiesButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                SearchPropertyForm searchPropertyForm = new SearchPropertyForm(this);
                searchPropertyForm.Visible = true;
            }
            else
            {
                MessageBox.Show("Please select an owner first.");
            }
            
        }

        public string getID()
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                return dataGridView.SelectedRows[0].Cells["Id"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select an owner first.");
                return null;
            }
        }
    }
}
