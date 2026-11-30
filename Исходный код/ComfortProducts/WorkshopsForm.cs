using System;
using System.Windows.Forms;

namespace ComfortProducts
{
    public partial class WorkshopsForm : Form
    {
        private DatabaseHelper dbHelper;
        private int productId;

        public WorkshopsForm(DatabaseHelper dbHelper, int productId, string productName)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
            this.productId = productId;
            this.Text = "Цеха — " + productName;
        }

        private void WorkshopsForm_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.app;
            try
            {
                dataGridViewWorkshops.DataSource = dbHelper.GetWorkshopsByProduct(productId);
                lblTotalTime.Text = "Общее время изготовления: " +
                    dbHelper.CalculateManufacturingTime(productId) + " ч.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список цехов: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}