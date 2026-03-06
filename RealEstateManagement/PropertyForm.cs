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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RealEstateManagement
{
    public partial class PropertyForm : Form
    {
        string connectionString = DatabaseConfig.ConnectionString;
        SqlConnection connection;
        SqlDataAdapter adapter;
        DataTable dataTable;
        public PropertyForm()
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
                string sql = "INSERT INTO Property (Id, Type, Size, Owner, Price, Address) VALUES (@Id, @Type, @Size, @Owner, @Price, @Address)";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", idTextBox.Text.Trim()); // Assuming Id is a unique identifier
                command.Parameters.AddWithValue("@Type", typeComboBox.Text);
                command.Parameters.AddWithValue("@Size", sizeNumBox.Text.Trim());
                command.Parameters.AddWithValue("@Owner", ownerTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Price", priceNumBox.Text.Trim());
                command.Parameters.AddWithValue("@Address", addressRichTextBox.Text.Trim());
                command.ExecuteNonQuery();
                MessageBox.Show("Property added successfully.");
                dataTable.Clear();
                adapter.Fill(dataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding property: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void PropertyForm_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                string sql = "Select * from Property";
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

        private void searchButton_Click(object sender, EventArgs e)
        {
            SearchOwnerForm searchForm = new SearchOwnerForm(this);
            searchForm.Visible = true;
        }

        public void setOwner(string ownerID)
        {
            ownerTextBox.Text = ownerID;
        }
    }
}
