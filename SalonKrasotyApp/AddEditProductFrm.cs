using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class AddEditProductFrm : Form
    {
        // изменяемый товар (null - добавление нового)
        public Product prod { get; set; } = null;
        string filePath = "";

        public AddEditProductFrm() { InitializeComponent(); }

        private void AddEditProductFrm_Load(object sender, EventArgs e)
        {
            manufacturerComboBox.DisplayMember = "Name";
            manufacturerComboBox.ValueMember = "ID";
            manufacturerComboBox.DataSource = Program.db.Manufacturer.ToList();
            ProductPic.Image = Properties.Resources.beauty_logo;
            if (prod == null)
            {
                TitleLbl.Text = "Ввод данных нового товара";
                IdLbl.Visible = idTextBox.Visible = false;
                isActiveCheckBox.Checked = true;
            }
            else
            {
                TitleLbl.Text = "Изменение данных выбранного товара";
                idTextBox.Text = prod.ID.ToString();
                titleTextBox.Text = prod.Title;
                costUpDown.Value = prod.Cost;
                descriptionTextBox.Text = prod.Description;
                isActiveCheckBox.Checked = prod.IsActive;
                if (prod.ManufacturerID.HasValue)
                    manufacturerComboBox.SelectedValue = prod.ManufacturerID.Value;
                else
                    manufacturerComboBox.SelectedIndex = -1;
                filePath = prod.MainImagePath;
                if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath.Trim()))
                    ProductPic.Image = Image.FromFile(filePath.Trim());
            }
        }

        private void SelectPictBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Файлы картинок|*.jpg;*.jpeg;*.png";
            ofd.InitialDirectory = Path.Combine(Application.StartupPath, "Товары салона красоты");
            ofd.RestoreDirectory = true;
            if (ofd.ShowDialog() != DialogResult.OK) return;
            if (new FileInfo(ofd.FileName).Length > 2 * 1024 * 1024)
            {
                MessageBox.Show("Размер файла больше 2 Мб.");
                return;
            }
            // сохраняется только относительный путь
            int n = ofd.FileName.IndexOf("Товары салона красоты");
            if (n < 0)
            {
                MessageBox.Show("Выберите файл из папки «Товары салона красоты».");
                return;
            }
            filePath = ofd.FileName.Substring(n);
            ProductPic.Image = Image.FromFile(filePath);
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (titleTextBox.Text.Trim() == "")
            {
                MessageBox.Show("Введите наименование товара.");
                return;
            }
            if (prod == null)
            {
                prod = new Product();
                Program.db.Product.Add(prod);
            }
            prod.Title = titleTextBox.Text.Trim();
            prod.Cost = costUpDown.Value;
            prod.Description = descriptionTextBox.Text;
            prod.Manufacturer = manufacturerComboBox.SelectedItem as Manufacturer;
            prod.IsActive = isActiveCheckBox.Checked;
            prod.MainImagePath = filePath;
            try
            {
                Program.db.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка " + ex.Message); }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
