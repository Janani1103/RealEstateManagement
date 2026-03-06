using Microsoft.Reporting.WinForms;
using System.Data;
using System.Data.SqlClient;

namespace RealEstateManagement
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }
        // Add SalesReport.rdlc to this form

        private void ReportForm_Load(object sender, EventArgs e)
        {
            // Step 1: Set the path to the RDLC file (ensure it's in your project and 'Copy to Output Directory' is set to 'Copy if newer')
            reportViewer1.LocalReport.ReportPath = 
    "C:\\Users\\Janani Nethma\\Desktop\\RealEstateManagement\\RealEstateManagement\\SalesReport.rdlc";
            // Step 2: Provide data source (you can replace this with real data from DB)
            DataTable salesData = GetSalesData(); // Your method to get DataTable
            DataTable salesData2 = GetSalesByType(); // Your method to get DataTable
            ReportDataSource rds = new ReportDataSource("DataSet1", salesData); // "SalesDataSet" = name used in RDLC
            ReportDataSource rds2 = new ReportDataSource("DataSet2", salesData2);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.LocalReport.DataSources.Add(rds2);
            // Step 3: Refresh the report
            reportViewer1.RefreshReport();
        }
        private DataTable GetSalesByType()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(string));
            dt.Columns.Add("type", typeof(string));

            // Get data from database and add it to row
            string connectionString = DatabaseConfig.ConnectionString;

            // Define your query
            string query = "SELECT id,type from Property where id in (Select propertyId from Sale)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        adapter.Fill(dt);
                    }
                }
            }



            return dt;
        }
        private DataTable GetSalesData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("propertyId", typeof(string));
            dt.Columns.Add("price", typeof(decimal));
            dt.Columns.Add("Date", typeof(DateTime));

            // Get data from database and add it to row
            string connectionString = DatabaseConfig.ConnectionString;

            // Define your query
            string query = "SELECT propertyId, price, Date FROM Sale";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        adapter.Fill(dt);
                    }
                }
            }



            return dt;
        }
    }
}
