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
    public partial class SearchPropertyForm : Form
    {
        string connectionString = DatabaseConfig.ConnectionString;
        SqlConnection connection;
        SqlDataAdapter adapter;
        DataTable dataTable;
        SalesForm salesForm;
        OwnerForm ownerForm;
        public SearchPropertyForm(SalesForm form)
        {
            InitializeComponent();
            salesForm = form;
            dataGridView.ReadOnly = true;
            ThemeManager.ApplyTheme(this);
        }
        public SearchPropertyForm(OwnerForm form)
        {
            InitializeComponent();
            selectButton.Visible = false;
            ownerForm = form;
            dataGridView.ReadOnly = true;
            ThemeManager.ApplyTheme(this);
        }

        private void SearchPropertyForm_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                string sql = "Select * from Property";
                if (ownerForm != null)
                {
                    sql= "Select * from Property where owner= '"+ownerForm.getID()+"';";
                }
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

        private void selectButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                MessageBox.Show("Property selected successfully.");
                var value = dataGridView.SelectedRows[0].Cells[0].Value;
                salesForm.setProperty(value.ToString());
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }
    }
}
