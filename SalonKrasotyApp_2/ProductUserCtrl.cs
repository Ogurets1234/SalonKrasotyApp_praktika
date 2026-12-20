using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class ProductUserCtrl : UserControl
    {
        // свойства товара, участвующие в фильтрации и сортировке
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string Manufacturer { get; set; }

        public delegate void MyHandler(string message, int id);
        public event MyHandler Notify;

        public ProductUserCtrl() { InitializeComponent(); }

        public ProductUserCtrl(Product prd)
        {
            InitializeComponent();
            ID = prd.ID;
            Title = prd.Title;
            Description = prd.Description;
            Cost = prd.Cost;
            Manufacturer = prd.ManufacturerID.HasValue ? prd.Manufacturer.Name : "";

            TitleLbl.Text = prd.Title + " (" + prd.Product1.Count + ")";
            DescriptionLbl.Text = Description;
            ManufacturerLbl.Text = Manufacturer;
            CostLbl.Text = "Цена: " + Cost.ToString("0.00");
            if (!string.IsNullOrWhiteSpace(prd.MainImagePath) && File.Exists(prd.MainImagePath.Trim()))
                ProductPic.Image = Image.FromFile(prd.MainImagePath.Trim());
            else
                ProductPic.Image = Properties.Resources.beauty_logo;
            DateTime today = DateTime.Today;
            DateTime date1 = today.AddDays(-30);
            int nSale = prd.ProductSale.Where(s => s.SaleDate >= date1).Sum(x => x.Quantity);
            SummaLbl.Text = "Продажи: " + (nSale * prd.Cost).ToString("0.00");
            // неактивный товар: серый фон и красный квадрат
            ActivePic.BackColor = prd.IsActive ? Color.Green : Color.Red;
            BackColor = prd.IsActive ? Color.White : Color.LightGray;
        }

        private void Product_Mouse(MouseEventArgs e)
        {
            if (Notify == null) return;
            if (e.Button == MouseButtons.Right)
            {
                // правая кнопка - выбрать товар или снять выбор
                if (MainFrm.lstSelectedIdData.Contains(ID))
                {
                    MainFrm.lstSelectedIdData.Remove(ID);
                    BackColor = ActivePic.BackColor == Color.Green ? Color.White : Color.LightGray;
                }
                else
                {
                    MainFrm.lstSelectedIdData.Add(ID);
                    BackColor = Color.LightBlue;
                }
                Notify("выбрать", ID);
            }
            if (e.Button == MouseButtons.Left) Notify("изменить", ID);
        }

        private void ProductUserCtrl_MouseClick(object sender, MouseEventArgs e) { Product_Mouse(e); }
        private void ProductPic_MouseClick(object sender, MouseEventArgs e) { Product_Mouse(e); }
        private void TitleLbl_MouseClick(object sender, MouseEventArgs e) { Product_Mouse(e); }
        private void DescriptionLbl_MouseClick(object sender, MouseEventArgs e) { Product_Mouse(e); }
        private void ManufacturerLbl_MouseClick(object sender, MouseEventArgs e) { Product_Mouse(e); }
        private void CostLbl_MouseClick(object sender, MouseEventArgs e) { Product_Mouse(e); }
        private void SummaLbl_MouseClick(object sender, MouseEventArgs e) { Product_Mouse(e); }

        private void SalesBtn_Click(object sender, EventArgs e) { Notify?.Invoke("продажи", ID); }
        private void DeleteBtn_Click(object sender, EventArgs e) { Notify?.Invoke("удалить", ID); }
    }
}
