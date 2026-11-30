using System;
using System.Data;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ComfortProducts
{
    public partial class ProductEditForm : Form
    {
        private DatabaseHelper dbHelper;
        private int? productId;

        public ProductEditForm(DatabaseHelper dbHelper, int? productId)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
            this.productId = productId;
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.app;
            this.Text = productId.HasValue ? "Редактирование продукта" : "Добавление продукта";

            cmbType.DataSource = dbHelper.GetProductTypes();
            cmbType.DisplayMember = "TypeName";
            cmbType.ValueMember = "Id";

            cmbMaterial.DataSource = dbHelper.GetMaterialTypes();
            cmbMaterial.DisplayMember = "MaterialTypeName";
            cmbMaterial.ValueMember = "Id";

            if (productId.HasValue)
            {
                DataRow row = dbHelper.GetProductById(productId.Value);
                if (row != null)
                {
                    txtArticle.Text = row["Article"].ToString();
                    cmbType.SelectedValue = row["ProductTypeId"];
                    txtName.Text = row["ProductName"].ToString();
                    txtPrice.Text = row["MinPartnerPrice"].ToString();
                    cmbMaterial.SelectedValue = row["MainMaterialId"];
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArticle.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    cmbType.SelectedValue == null || cmbMaterial.SelectedValue == null)
                {
                    MessageBox.Show("Заполните артикул, наименование, тип продукта и основной материал.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal price;
                if (!decimal.TryParse(txtPrice.Text, out price) || price < 0)
                {
                    MessageBox.Show("Минимальная стоимость должна быть числом не меньше 0 (с точностью до сотых).",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                price = Math.Round(price, 2);

                int typeId = Convert.ToInt32(cmbType.SelectedValue);
                int materialId = Convert.ToInt32(cmbMaterial.SelectedValue);

                if (productId.HasValue)
                    dbHelper.UpdateProduct(productId.Value, txtArticle.Text, typeId, txtName.Text, price, materialId);
                else
                    dbHelper.SaveProduct(txtArticle.Text, typeId, txtName.Text, price, materialId);

                MessageBox.Show("Данные о продукте сохранены.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить продукт: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}