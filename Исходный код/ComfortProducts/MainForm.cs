using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ComfortProducts
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();
        private int? selectedId = null;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            pictureBoxLogo.Image = Properties.Resources.Logo;
            this.Icon = Properties.Resources.app;
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                flowLayoutPanelProducts.Controls.Clear();
                DataTable dt = dbHelper.GetProducts();
                foreach (DataRow row in dt.Rows)
                    flowLayoutPanelProducts.Controls.Add(MakeCard(row));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список продукции: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Карточка продукта по макету
        private Panel MakeCard(DataRow row)
        {
            int id = Convert.ToInt32(row["Id"]);
            Panel card = new Panel();
            card.Size = new Size(810, 110);
            card.Margin = new Padding(5);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.BackColor = (selectedId == id) ? Color.FromArgb(210, 223, 255) : Color.White;
            card.Cursor = Cursors.Hand;
            card.Tag = id;

            Label title = new Label();
            title.Text = row["Тип продукции"] + " | " + row["Наименование"];
            title.Font = new Font("Candara", 12F, FontStyle.Bold);
            title.Location = new Point(10, 8);
            title.Size = new Size(540, 26);
            title.AutoEllipsis = true;

            Label time = new Label();
            time.Text = "Время изготовления: " + row["Время изготовления, ч"] + " ч.";
            time.Location = new Point(560, 12);
            time.AutoSize = true;

            Label article = new Label();
            article.Text = "Артикул: " + row["Артикул"];
            article.Location = new Point(10, 38);
            article.AutoSize = true;

            Label price = new Label();
            price.Text = "Минимальная стоимость для партнера: " + row["Мин. стоимость"];
            price.Location = new Point(10, 58);
            price.AutoSize = true;

            Label material = new Label();
            material.Text = "Основной материал: " + row["Основной материал"];
            material.Location = new Point(10, 78);
            material.AutoSize = true;

            card.Controls.Add(title);
            card.Controls.Add(time);
            card.Controls.Add(article);
            card.Controls.Add(price);
            card.Controls.Add(material);

            card.Click += Card_Click;
            foreach (Control c in card.Controls) c.Click += Card_Click;

            // отдельная кнопка перехода к цехам конкретного продукта
            Button workshops = new Button();
            workshops.Text = "Цеха";
            workshops.Size = new Size(90, 28);
            workshops.Location = new Point(700, 70);
            workshops.BackColor = Color.FromArgb(210, 223, 255);
            workshops.FlatStyle = FlatStyle.Flat;
            workshops.Tag = id;
            workshops.Click += WorkshopsCard_Click;
            card.Controls.Add(workshops);

            return card;
        }

        // Нажатие на карточку = редактирование
        private void Card_Click(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            if (!(c is Panel)) c = c.Parent;
            selectedId = Convert.ToInt32(c.Tag);
            new ProductEditForm(dbHelper, selectedId).ShowDialog();
            LoadProducts();
        }

        private void WorkshopsCard_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(((Button)sender).Tag);
            DataRow row = dbHelper.GetProductById(id);
            new WorkshopsForm(dbHelper, id, row["ProductName"].ToString()).ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            new ProductEditForm(dbHelper, null).ShowDialog();
            LoadProducts();
        }
    }
}