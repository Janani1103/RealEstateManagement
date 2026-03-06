namespace RealEstateManagement
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            this.WindowState = FormWindowState.Maximized;
        }

        private void propertyButton_Click(object sender, EventArgs e)
        {
            var propertyForm = new PropertyForm();
            propertyForm.Visible = true;
        }

        private void ownerButton_Click(object sender, EventArgs e)
        {
            var ownerForm = new OwnerForm();
            ownerForm.Visible = true;
        }

        private void clientButton_Click(object sender, EventArgs e)
        {
            var clientForm = new ClientForm();
            clientForm.Visible = true;
        }

        private void saleButton_Click(object sender, EventArgs e)
        {
            var salesForm = new SalesForm();
            salesForm.Visible = true;
        }

        private void reportButton_Click(object sender, EventArgs e)
        {
            var reportForm = new ReportForm();
            reportForm.Visible = true;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
