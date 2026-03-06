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
    public partial class SearchOwnerForm : Form
    {
        string connectionString = DatabaseConfig.ConnectionString;
        SqlConnection connection;
        SqlDataAdapter adapter;
        DataTable dataTable;
        PropertyForm propertyForm;
        public SearchOwnerForm(PropertyForm form)
        {
            InitializeComponent();
            propertyForm = form;
            dataGridView.ReadOnly = true;
            ThemeManager.ApplyTheme(this);
        }

        private void selectButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                MessageBox.Show("Owner selected successfully.");
                var value = dataGridView.SelectedRows[0].Cells[0].Value;
                propertyForm.setOwner(value.ToString());
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private void SearchOwnerForm_Load(object sender, EventArgs e)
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

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
