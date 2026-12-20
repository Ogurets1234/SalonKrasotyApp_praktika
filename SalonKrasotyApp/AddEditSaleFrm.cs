using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class AddEditSaleFrm : Form
    {
        public Product prod { get; set; }
        public ProductSale prdSale { get; set; } = null;

        public AddEditSaleFrm() { InitializeComponent(); }

        private void AddEditSaleFrm_Load(object sender, EventArgs e)
        {
            if (prdSale == null) return;
            saleDatePicker.Value = prdSale.SaleDate;
            quantityUpDown.Value = prdSale.Quantity;
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (prdSale == null)
            {
                prdSale = new ProductSale();
                prdSale.ProductID = prod.ID;
                Program.db.ProductSale.Add(prdSale);
            }
            prdSale.SaleDate = saleDatePicker.Value;
            prdSale.Quantity = (int)quantityUpDown.Value;
            try
            {
                Program.db.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
