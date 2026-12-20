using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class MainFrm : Form
    {
        // коллекция выбранных товаров
        public static List<int> lstSelectedIdData = new List<int>();

        // параметры поиска, сортировки и фильтрации
        string search = "";
        string sort = "Без сортировки";
        string filtr = "Все производители";

        // постраничный показ
        static int nDataInPage = 20;
        static int nButtons = 4;
        int nPageAll = 0;
        int nPageFirst = 1;
        int nPageCurrent = 1;
        Button[] btnsList = new Button[nButtons];
        bool isLoaded = false;

        List<NewProduct> lstFormatData = new List<NewProduct>();

        public MainFrm() { InitializeComponent(); }

        private void MainFrm_Load(object sender, EventArgs e)
        {
            btnsList[0] = button1;
            btnsList[1] = button2;
            btnsList[2] = button3;
            btnsList[3] = button4;
            foreach (Button b in btnsList) b.Click += buttonN_Click;

            SortCmb.SelectedIndex = 0;
            List<string> lstFiltr = Program.db.Manufacturer.Select(a => a.Name).OrderBy(s => s).ToList();
            lstFiltr.Insert(0, "Все производители");
            FiltrCmb.DataSource = lstFiltr;

            newProductDataGridView.RowTemplate.Height = 70;
            newProductDataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            newProductDataGridView.CellFormatting += newProductDataGridView_CellFormatting;
            newProductDataGridView.SelectionChanged += (s, a) => ShowSelectButtons();

            isLoaded = true;
            Podgotovka();
        }

        // фильтрация поиск сортировка
        public void Podgotovka()
        {
            if (!isLoaded) return;
            lstSelectedIdData.Clear();
            lstFormatData.Clear();
            foreach (Product prd in Program.db.Product.ToList())
                lstFormatData.Add(new NewProduct(prd));
            if (filtr != "Все производители")
                lstFormatData = lstFormatData.Where(p => p.Manufacturer == filtr).ToList();
            if (search != "")
                lstFormatData = lstFormatData.Where(p =>
                    p.Title.ToLower().Contains(search.ToLower()) ||
                    (p.Description ?? "").ToLower().Contains(search.ToLower())).ToList();
            if (sort == "Название")
                lstFormatData = DownChk.Checked
                    ? lstFormatData.OrderByDescending(p => p.Title).ToList()
                    : lstFormatData.OrderBy(p => p.Title).ToList();
            if (sort == "Стоимость")
                lstFormatData = DownChk.Checked
                    ? lstFormatData.OrderByDescending(p => p.Cost).ToList()
                    : lstFormatData.OrderBy(p => p.Cost).ToList();

            nPageCurrent = 1;
            nPageFirst = 1;
            nPageAll = lstFormatData.Count / nDataInPage;
            if (nPageAll * nDataInPage < lstFormatData.Count) nPageAll++;
            ShowData();
            ShowButtons();
        }

        // показ текущей страницы
        private void ShowData()
        {
            int nDataMax = lstFormatData.Count;
            int begin = (nPageCurrent - 1) * nDataInPage;
            int end = begin + nDataInPage;
            if (end > nDataMax) end = nDataMax;
            newProductDataGridView.DataSource = lstFormatData.Skip(begin).Take(end - begin).ToList();
            int all = Program.db.Product.Count();
            if (nDataMax == 0)
                RangeLbl.Text = "Ничего не найдено (0 из " + all + ")";
            else
                RangeLbl.Text = "Товары с " + (begin + 1) + " по " + end + " (выбрано " + nDataMax + " из " + all + ")";
            ShowSelectButtons();
        }

        // кнопки с номерами страниц
        void ShowButtons()
        {
            for (int i = 0; i < nButtons; i++)
            {
                int nPage = nPageFirst + i;
                btnsList[i].Text = nPage.ToString();
                btnsList[i].Visible = nPage <= nPageAll;
                btnsList[i].BackColor = nPage == nPageCurrent ? Color.LightBlue : Color.White;
            }
            LeftBtn.Enabled = nPageCurrent > 1;
            RightBtn.Enabled = nPageCurrent < nPageAll;
        }

        private void LeftBtn_Click(object sender, EventArgs e)
        {
            nPageCurrent--;
            if (nPageCurrent < nPageFirst) nPageFirst--;
            ShowButtons();
            ShowData();
        }

        private void RightBtn_Click(object sender, EventArgs e)
        {
            nPageCurrent++;
            if (nPageCurrent >= nPageFirst + nButtons) nPageFirst++;
            ShowButtons();
            ShowData();
        }

        private void buttonN_Click(object sender, EventArgs e)
        {
            nPageCurrent = Convert.ToInt32(((Button)sender).Text);
            ShowButtons();
            ShowData();
        }

        private void FiltrCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtr = FiltrCmb.Text;
            Podgotovka();
        }

        private void SortCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            sort = SortCmb.Text;
            Podgotovka();
        }

        private void DownChk_CheckedChanged(object sender, EventArgs e)
        {
            Podgotovka();
        }

        private void SearchTxt_TextChanged(object sender, EventArgs e)
        {
            search = SearchTxt.Text;
            Podgotovka();
        }

        private void AddProductBtn_Click(object sender, EventArgs e)
        {
            AddEditProductFrm form = new AddEditProductFrm();
            form.prod = null;
            if (form.ShowDialog() == DialogResult.OK) Podgotovka();
        }

        void EditProduct(int id)
        {
            AddEditProductFrm form = new AddEditProductFrm();
            form.prod = Program.db.Product.Find(id);
            if (form.ShowDialog() == DialogResult.OK) Podgotovka();
        }

        void DeleteProduct(int id)
        {
            Product prd = Program.db.Product.Find(id);
            if (MessageBox.Show("Вы действительно хотите удалить товар - " + prd.Title, "Удаление товара",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (prd.ProductSale.Count > 0)
            {
                MessageBox.Show("Данный товар удалить нельзя, так как есть данные о продажах!");
                return;
            }
            // удаляются только связи с рекомендуемыми товарами
            prd.Product1.Clear();
            prd.Product2.Clear();
            Program.db.Product.Remove(prd);
            try
            {
                Program.db.SaveChanges();
                Podgotovka();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void ShowSales(int id)
        {
            ProductSalesFrm form = new ProductSalesFrm();
            form.prod = Program.db.Product.Find(id);
            form.ShowDialog();
            Podgotovka();
        }

        private void CostChangeBtn_Click(object sender, EventArgs e)
        {
            CostChangeFrm form = new CostChangeFrm();
            if (form.ShowDialog() == DialogResult.OK) Podgotovka();
        }

        private void AttachedProductBtn_Click(object sender, EventArgs e)
        {
            AttachedProductFrm form = new AttachedProductFrm();
            form.prod = Program.db.Product.Find(lstSelectedIdData[0]);
            if (form.ShowDialog() == DialogResult.OK) Podgotovka();
        }

        void ShowSelectButtons()
        {
            lstSelectedIdData.Clear();
            foreach (DataGridViewRow row in newProductDataGridView.SelectedRows)
                lstSelectedIdData.Add(((NewProduct)row.DataBoundItem).ID);
            CostChangeBtn.Visible = AttachedProductBtn.Visible = lstSelectedIdData.Count > 0;
        }

        // неактивные товары - серым цветом
        private void newProductDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            NewProduct p = newProductDataGridView.Rows[e.RowIndex].DataBoundItem as NewProduct;
            if (p != null && !p.IsActive) e.CellStyle.BackColor = Color.LightGray;
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (lstSelectedIdData.Count > 0) EditProduct(lstSelectedIdData[0]);
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (lstSelectedIdData.Count > 0) DeleteProduct(lstSelectedIdData[0]);
        }

        private void SalesBtn_Click(object sender, EventArgs e)
        {
            if (lstSelectedIdData.Count > 0) ShowSales(lstSelectedIdData[0]);
        }
    }
}
