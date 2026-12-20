using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class CostChangeFrm : Form
    {
        public CostChangeFrm() { InitializeComponent(); }

        private void CostChangeFrm_Load(object sender, EventArgs e)
        {
            // по умолчанию - средняя цена выбранных товаров
            decimal sred = 0;
            foreach (int id in MainFrm.lstSelectedIdData)
                sred += Program.db.Product.Find(id).Cost;
            sred = sred / MainFrm.lstSelectedIdData.Count;
            AddCostTxt.Text = sred.ToString("0.00");
        }

        private void EditCostBtn_Click(object sender, EventArgs e)
        {
            decimal delta;
            if (!decimal.TryParse(AddCostTxt.Text, out delta))
            {
                MessageBox.Show("Не задана величина изменения цены.");
                return;
            }
            foreach (int id in MainFrm.lstSelectedIdData)
                if (Program.db.Product.Find(id).Cost + delta < 0)
                {
                    MessageBox.Show("Стоимость не может быть отрицательной.");
                    return;
                }
            foreach (int id in MainFrm.lstSelectedIdData)
                Program.db.Product.Find(id).Cost += delta;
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

        private void AddCostTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '-' && e.KeyChar != 8)
                e.Handled = true;
        }
    }
}
