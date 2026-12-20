using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public class NewProduct
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string Manufacturer { get; set; }
        public int DopProducts { get; set; }
        public decimal SummaSale { get; set; }
        public Image Picture { get; set; }
        public bool IsActive { get; set; }

        public NewProduct() { }

        public NewProduct(Product prd)
        {
            ID = prd.ID;
            DopProducts = prd.Product1.Count;
            Title = prd.Title + " (" + DopProducts + ")";
            Description = prd.Description;
            Cost = prd.Cost;
            Manufacturer = prd.ManufacturerID.HasValue ? prd.Manufacturer.Name : "";
            if (!string.IsNullOrWhiteSpace(prd.MainImagePath) && File.Exists(prd.MainImagePath.Trim()))
                Picture = Image.FromFile(prd.MainImagePath.Trim());
            else
                Picture = Properties.Resources.beauty_logo;
            DateTime today = DateTime.Today;
            DateTime date1 = today.AddDays(-30);
            int nSale = prd.ProductSale.Where(s => s.SaleDate >= date1).Sum(x => x.Quantity);
            SummaSale = nSale * prd.Cost;
            IsActive = prd.IsActive;
        }
    }
}
