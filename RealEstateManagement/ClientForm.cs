using Microsoft.ReportingServices.Diagnostics.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstateManagement
{
    public partial class ClientForm : Form
    {
        string connectionString = DatabaseConfig.ConnectionString;
        SqlConnection connection;
        SqlDataAdapter adapter;
        DataTable dataTable;
        public ClientForm()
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
                string sql = "INSERT INTO Client (Id, Name, Phone, Email, Address) VALUES (@Id, @Name, @Phone, @Email, @Address)";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", idTextBox.Text.Trim()); // Assuming Id is a unique identifier
                command.Parameters.AddWithValue("@Name", nameTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Phone", phoneTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Email", emailTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Address", addressRichTextBox.Text.Trim());
                command.ExecuteNonQuery();
                MessageBox.Show("Client added successfully.");
                dataTable.Clear();
                adapter.Fill(dataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding client: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                string sql = "Select * from Client";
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
    }
}
