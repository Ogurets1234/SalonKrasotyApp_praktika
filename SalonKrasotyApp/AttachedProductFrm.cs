using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class AttachedProductFrm : Form
    {
        public Product prod { get; set; }
        DialogResult dr = DialogResult.Cancel;
        ToolTip toolTip = new ToolTip();

        public AttachedProductFrm() { InitializeComponent(); }

        private void AttachedProductFrm_Load(object sender, EventArgs e)
        {
            NameLbl.Text = prod.Title;
            ShowImages();
        }

        // миниатюры рекомендуемых товаров с подсказкой
        void ShowImages()
        {
            ImagesPnl.Controls.Clear();
            foreach (Product p in prod.Product1.OrderBy(x => x.Title).ToList())
            {
                PictureBox pic = new PictureBox();
                pic.Size = new Size(100, 100);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                if (!string.IsNullOrWhiteSpace(p.MainImagePath) && File.Exists(p.MainImagePath.Trim()))
                    pic.Image = Image.FromFile(p.MainImagePath.Trim());
                else
                    pic.Image = Properties.Resources.beauty_logo;
                toolTip.SetToolTip(pic, p.Title + ", " + p.Cost.ToString("0.00") + " руб.");
                Product item = p;
                pic.Click += (s, a) =>
                {
                    AddEditProductFrm form = new AddEditProductFrm();
                    form.prod = item;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        dr = DialogResult.OK;
                        ShowImages();
                    }
                };
                ImagesPnl.Controls.Add(pic);
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            AddEditAttachedFrm form = new AddEditAttachedFrm();
            form.prod = prod;
            if (form.ShowDialog() == DialogResult.OK)
            {
                dr = DialogResult.OK;
                ShowImages();
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            DialogResult = dr;
        }
    }
}
