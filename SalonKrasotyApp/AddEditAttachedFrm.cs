using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class AddEditAttachedFrm : Form
    {
        public Product prod { get; set; }

        public AddEditAttachedFrm() { InitializeComponent(); }

        private void AddEditAttachedFrm_Load(object sender, EventArgs e)
        {
            productDataGridView.DataSource = Program.db.Product.OrderBy(p => p.Title).ToList();
            ShowAttached();
        }

        void ShowAttached()
        {
            attachedDataGridView.DataSource = prod.Product1.OrderBy(p => p.Title).ToList();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (productDataGridView.CurrentRow == null) return;
            Product newprod = (Product)productDataGridView.CurrentRow.DataBoundItem;
            if (newprod == prod)
            {
                MessageBox.Show("Нельзя рекомендовать товар для самого себя!");
                return;
            }
            if (!newprod.IsActive)
            {
                MessageBox.Show("Нельзя прикрепить неактивный товар!");
                return;
            }
            if (prod.Product1.Contains(newprod))
            {
                MessageBox.Show("Товар " + newprod.Title + " уже рекомендован!");
                return;
            }
            prod.Product1.Add(newprod);
            Save();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (attachedDataGridView.CurrentRow == null) return;
            prod.Product1.Remove((Product)attachedDataGridView.CurrentRow.DataBoundItem);
            Save();
        }

        void Save()
        {
            try { Program.db.SaveChanges(); }
            catch (Exception ex) { MessageBox.Show("Ошибка - " + ex.Message); }
            ShowAttached();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }
    }
}
