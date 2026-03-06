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
    public partial class SalesForm : Form
    {
        string connectionString = DatabaseConfig.ConnectionString;
        SqlConnection connection;
        SqlDataAdapter adapter;
        DataTable dataTable;
        public SalesForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            dataGridView.ReadOnly = false;
            dataGridView.AllowUserToDeleteRows = true;
        }

        private void searchPropertyButton_Click(object sender, EventArgs e)
        {
            SearchPropertyForm searchPropertyForm = new SearchPropertyForm(this);
            searchPropertyForm.Visible = true;
        }

        private void searchClientButton_Click(object sender, EventArgs e)
        {
            SearchClientForm searchClientForm = new SearchClientForm(this);
            searchClientForm.Visible = true;
        }
        public void setProperty(string propertyId)
        {
            propertyIdTextBox.Text = propertyId;
        }
        public void setClient(string clientId)
        {
            clientIdTextBox.Text = clientId;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                string sql = "INSERT INTO Sale (Id, ClientId, PropertyId, Price, Date) VALUES (@Id, @ClientId, @PropertyId, @Price, @Date)";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", saleIdTextBox.Text.Trim()); 
                command.Parameters.AddWithValue("@ClientId", clientIdTextBox.Text.Trim());
                command.Parameters.AddWithValue("@PropertyId", propertyIdTextBox.Text.Trim());
                command.Parameters.AddWithValue("@Price", sellingPriceNumBox.Text.Trim());
                command.Parameters.AddWithValue("@Date", dateTimePicker.Value);
                command.ExecuteNonQuery();
                MessageBox.Show("Sale added successfully.");
                dataTable.Clear();
                adapter.Fill(dataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding sale: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                string sql = "Select * from Sale";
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
