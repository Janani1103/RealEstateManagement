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
    public partial class SearchClientForm : Form
    {
        string connectionString = DatabaseConfig.ConnectionString;
        SqlConnection connection;
        SqlDataAdapter adapter;
        DataTable dataTable;
        SalesForm salesForm;
        public SearchClientForm(SalesForm form)
        {
            InitializeComponent();
            salesForm = form;
            dataGridView.ReadOnly = true;
            ThemeManager.ApplyTheme(this);
        }

        private void selectButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                MessageBox.Show("Client selected successfully.");
                var value = dataGridView.SelectedRows[0].Cells[0].Value;
                salesForm.setClient(value.ToString());
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private void SearchClientForm_Load(object sender, EventArgs e)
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
    }
}
