using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class ProductSalesFrm : Form
    {
        public Product prod { get; set; } = null;

        public ProductSalesFrm() { InitializeComponent(); }

        private void ProductSalesFrm_Load(object sender, EventArgs e)
        {
            int id = prod.ID;
            FiltrCmb.DisplayMember = "Title";
            FiltrCmb.DataSource = Program.db.Product.OrderBy(p => p.Title).ToList();
            FiltrCmb.SelectedItem = Program.db.Product.Find(id);
            ShowSales();
        }

        // продажи выбранного товара, новые сверху
        void ShowSales()
        {
            ProductLbl.Text = prod.Title;
            productSaleDataGridView.DataSource = Program.db.ProductSale
                .Where(s => s.ProductID == prod.ID)
                .OrderByDescending(s => s.SaleDate).ToList();
        }

        private void FiltrCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            Product selected = FiltrCmb.SelectedItem as Product;
            if (selected == null) return;
            prod = selected;
            ShowSales();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddEditSaleFrm form = new AddEditSaleFrm();
            form.prod = prod;
            if (form.ShowDialog() == DialogResult.OK) ShowSales();
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (productSaleDataGridView.CurrentRow == null) return;
            AddEditSaleFrm form = new AddEditSaleFrm();
            form.prod = prod;
            form.prdSale = (ProductSale)productSaleDataGridView.CurrentRow.DataBoundItem;
            if (form.ShowDialog() == DialogResult.OK) ShowSales();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (productSaleDataGridView.CurrentRow == null) return;
            if (MessageBox.Show("Удалить данные о продаже?", "Удаление",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Program.db.ProductSale.Remove((ProductSale)productSaleDataGridView.CurrentRow.DataBoundItem);
            try { Program.db.SaveChanges(); }
            catch (Exception ex) { MessageBox.Show("Возникла ошибка " + ex.Message); }
            ShowSales();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }
    }
}
