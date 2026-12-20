namespace SalonKrasotyApp
{
    partial class MainFrm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows
        private void InitializeComponent()
        {
            this.HeadLbl = new System.Windows.Forms.Label();
            this.SearchLbl = new System.Windows.Forms.Label();
            this.SearchTxt = new System.Windows.Forms.TextBox();
            this.FiltrLbl = new System.Windows.Forms.Label();
            this.FiltrCmb = new System.Windows.Forms.ComboBox();
            this.SortLbl = new System.Windows.Forms.Label();
            this.SortCmb = new System.Windows.Forms.ComboBox();
            this.DownChk = new System.Windows.Forms.CheckBox();
            this.ProductFlowPnl = new System.Windows.Forms.FlowLayoutPanel();
            this.RangeLbl = new System.Windows.Forms.Label();
            this.LeftBtn = new System.Windows.Forms.Button();
            this.RightBtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.AddProductBtn = new System.Windows.Forms.Button();
            this.CostChangeBtn = new System.Windows.Forms.Button();
            this.AttachedProductBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.HeadLbl.Name = "HeadLbl";
            this.HeadLbl.Location = new System.Drawing.Point(20, 8);
            this.HeadLbl.Size = new System.Drawing.Size(400, 23);
            this.HeadLbl.Text = "Товары салона красоты";
            this.Controls.Add(this.HeadLbl);
            this.SearchLbl.Name = "SearchLbl";
            this.SearchLbl.Location = new System.Drawing.Point(20, 42);
            this.SearchLbl.Size = new System.Drawing.Size(50, 23);
            this.SearchLbl.Text = "Поиск";
            this.Controls.Add(this.SearchLbl);
            this.SearchTxt.Name = "SearchTxt";
            this.SearchTxt.Location = new System.Drawing.Point(75, 40);
            this.SearchTxt.Size = new System.Drawing.Size(220, 24);
            this.SearchTxt.TextChanged += new System.EventHandler(this.SearchTxt_TextChanged);
            this.Controls.Add(this.SearchTxt);
            this.FiltrLbl.Name = "FiltrLbl";
            this.FiltrLbl.Location = new System.Drawing.Point(310, 42);
            this.FiltrLbl.Size = new System.Drawing.Size(105, 23);
            this.FiltrLbl.Text = "Производитель";
            this.Controls.Add(this.FiltrLbl);
            this.FiltrCmb.Name = "FiltrCmb";
            this.FiltrCmb.Location = new System.Drawing.Point(420, 40);
            this.FiltrCmb.Size = new System.Drawing.Size(200, 24);
            this.FiltrCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.FiltrCmb.SelectedIndexChanged += new System.EventHandler(this.FiltrCmb_SelectedIndexChanged);
            this.Controls.Add(this.FiltrCmb);
            this.SortLbl.Name = "SortLbl";
            this.SortLbl.Location = new System.Drawing.Point(635, 42);
            this.SortLbl.Size = new System.Drawing.Size(85, 23);
            this.SortLbl.Text = "Сортировка";
            this.Controls.Add(this.SortLbl);
            this.SortCmb.Name = "SortCmb";
            this.SortCmb.Location = new System.Drawing.Point(725, 40);
            this.SortCmb.Size = new System.Drawing.Size(140, 24);
            this.SortCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SortCmb.Items.AddRange(new object[] { "Без сортировки", "Название", "Стоимость" });
            this.SortCmb.SelectedIndexChanged += new System.EventHandler(this.SortCmb_SelectedIndexChanged);
            this.Controls.Add(this.SortCmb);
            this.DownChk.Name = "DownChk";
            this.DownChk.Location = new System.Drawing.Point(880, 40);
            this.DownChk.Size = new System.Drawing.Size(130, 24);
            this.DownChk.Text = "по убыванию";
            this.DownChk.CheckedChanged += new System.EventHandler(this.DownChk_CheckedChanged);
            this.Controls.Add(this.DownChk);
            this.ProductFlowPnl.Name = "ProductFlowPnl";
            this.ProductFlowPnl.Location = new System.Drawing.Point(20, 75);
            this.ProductFlowPnl.Size = new System.Drawing.Size(990, 520);
            this.ProductFlowPnl.AutoScroll = true;
            this.Controls.Add(this.ProductFlowPnl);
            this.RangeLbl.Name = "RangeLbl";
            this.RangeLbl.Location = new System.Drawing.Point(20, 605);
            this.RangeLbl.Size = new System.Drawing.Size(500, 23);
            this.RangeLbl.Text = "";
            this.Controls.Add(this.RangeLbl);
            this.LeftBtn.Name = "LeftBtn";
            this.LeftBtn.Location = new System.Drawing.Point(760, 602);
            this.LeftBtn.Size = new System.Drawing.Size(35, 30);
            this.LeftBtn.Text = "<";
            this.LeftBtn.Click += new System.EventHandler(this.LeftBtn_Click);
            this.Controls.Add(this.LeftBtn);
            this.RightBtn.Name = "RightBtn";
            this.RightBtn.Location = new System.Drawing.Point(965, 602);
            this.RightBtn.Size = new System.Drawing.Size(35, 30);
            this.RightBtn.Text = ">";
            this.RightBtn.Click += new System.EventHandler(this.RightBtn_Click);
            this.Controls.Add(this.RightBtn);
            this.button1.Name = "button1";
            this.button1.Location = new System.Drawing.Point(800, 602);
            this.button1.Size = new System.Drawing.Size(38, 30);
            this.button1.Text = "1";
            this.Controls.Add(this.button1);
            this.button2.Name = "button2";
            this.button2.Location = new System.Drawing.Point(841, 602);
            this.button2.Size = new System.Drawing.Size(38, 30);
            this.button2.Text = "2";
            this.Controls.Add(this.button2);
            this.button3.Name = "button3";
            this.button3.Location = new System.Drawing.Point(882, 602);
            this.button3.Size = new System.Drawing.Size(38, 30);
            this.button3.Text = "3";
            this.Controls.Add(this.button3);
            this.button4.Name = "button4";
            this.button4.Location = new System.Drawing.Point(923, 602);
            this.button4.Size = new System.Drawing.Size(38, 30);
            this.button4.Text = "4";
            this.Controls.Add(this.button4);
            this.AddProductBtn.Name = "AddProductBtn";
            this.AddProductBtn.Location = new System.Drawing.Point(20, 645);
            this.AddProductBtn.Size = new System.Drawing.Size(130, 30);
            this.AddProductBtn.Text = "Добавить товар";
            this.AddProductBtn.Click += new System.EventHandler(this.AddProductBtn_Click);
            this.Controls.Add(this.AddProductBtn);
            this.CostChangeBtn.Name = "CostChangeBtn";
            this.CostChangeBtn.Location = new System.Drawing.Point(450, 645);
            this.CostChangeBtn.Size = new System.Drawing.Size(170, 30);
            this.CostChangeBtn.Text = "Изменить стоим. на...";
            this.CostChangeBtn.Click += new System.EventHandler(this.CostChangeBtn_Click);
            this.Controls.Add(this.CostChangeBtn);
            this.AttachedProductBtn.Name = "AttachedProductBtn";
            this.AttachedProductBtn.Location = new System.Drawing.Point(630, 645);
            this.AttachedProductBtn.Size = new System.Drawing.Size(150, 30);
            this.AttachedProductBtn.Text = "Рекоменд. товары";
            this.AttachedProductBtn.Click += new System.EventHandler(this.AttachedProductBtn_Click);
            this.Controls.Add(this.AttachedProductBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1030, 690);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "MainFrm";
            this.Text = "Информационная система «Салон красоты»";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MainFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label HeadLbl;
        private System.Windows.Forms.Label SearchLbl;
        private System.Windows.Forms.TextBox SearchTxt;
        private System.Windows.Forms.Label FiltrLbl;
        private System.Windows.Forms.ComboBox FiltrCmb;
        private System.Windows.Forms.Label SortLbl;
        private System.Windows.Forms.ComboBox SortCmb;
        private System.Windows.Forms.CheckBox DownChk;
        private System.Windows.Forms.FlowLayoutPanel ProductFlowPnl;
        private System.Windows.Forms.Label RangeLbl;
        private System.Windows.Forms.Button LeftBtn;
        private System.Windows.Forms.Button RightBtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button AddProductBtn;
        private System.Windows.Forms.Button CostChangeBtn;
        private System.Windows.Forms.Button AttachedProductBtn;
    }
}
