namespace SalonKrasotyApp
{
    partial class ProductUserCtrl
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
            this.ProductPic = new System.Windows.Forms.PictureBox();
            this.TitleLbl = new System.Windows.Forms.Label();
            this.DescriptionLbl = new System.Windows.Forms.Label();
            this.ManufacturerLbl = new System.Windows.Forms.Label();
            this.CostLbl = new System.Windows.Forms.Label();
            this.SummaLbl = new System.Windows.Forms.Label();
            this.ActivePic = new System.Windows.Forms.PictureBox();
            this.SalesBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.ProductPic.Name = "ProductPic";
            this.ProductPic.Location = new System.Drawing.Point(4, 4);
            this.ProductPic.Size = new System.Drawing.Size(70, 70);
            this.ProductPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ProductPic.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ProductPic_MouseClick);
            this.Controls.Add(this.ProductPic);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Location = new System.Drawing.Point(85, 5);
            this.TitleLbl.Size = new System.Drawing.Size(450, 22);
            this.TitleLbl.MouseClick += new System.Windows.Forms.MouseEventHandler(this.TitleLbl_MouseClick);
            this.Controls.Add(this.TitleLbl);
            this.DescriptionLbl.Name = "DescriptionLbl";
            this.DescriptionLbl.Location = new System.Drawing.Point(85, 28);
            this.DescriptionLbl.Size = new System.Drawing.Size(450, 22);
            this.DescriptionLbl.MouseClick += new System.Windows.Forms.MouseEventHandler(this.DescriptionLbl_MouseClick);
            this.Controls.Add(this.DescriptionLbl);
            this.ManufacturerLbl.Name = "ManufacturerLbl";
            this.ManufacturerLbl.Location = new System.Drawing.Point(85, 52);
            this.ManufacturerLbl.Size = new System.Drawing.Size(250, 22);
            this.ManufacturerLbl.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ManufacturerLbl_MouseClick);
            this.Controls.Add(this.ManufacturerLbl);
            this.CostLbl.Name = "CostLbl";
            this.CostLbl.Location = new System.Drawing.Point(550, 15);
            this.CostLbl.Size = new System.Drawing.Size(150, 22);
            this.CostLbl.MouseClick += new System.Windows.Forms.MouseEventHandler(this.CostLbl_MouseClick);
            this.Controls.Add(this.CostLbl);
            this.SummaLbl.Name = "SummaLbl";
            this.SummaLbl.Location = new System.Drawing.Point(550, 45);
            this.SummaLbl.Size = new System.Drawing.Size(220, 22);
            this.SummaLbl.MouseClick += new System.Windows.Forms.MouseEventHandler(this.SummaLbl_MouseClick);
            this.Controls.Add(this.SummaLbl);
            this.ActivePic.Name = "ActivePic";
            this.ActivePic.Location = new System.Drawing.Point(790, 30);
            this.ActivePic.Size = new System.Drawing.Size(20, 20);
            this.Controls.Add(this.ActivePic);
            this.SalesBtn.Name = "SalesBtn";
            this.SalesBtn.Location = new System.Drawing.Point(835, 8);
            this.SalesBtn.Size = new System.Drawing.Size(100, 30);
            this.SalesBtn.Text = "Продажи";
            this.SalesBtn.Click += new System.EventHandler(this.SalesBtn_Click);
            this.Controls.Add(this.SalesBtn);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Location = new System.Drawing.Point(835, 42);
            this.DeleteBtn.Size = new System.Drawing.Size(100, 30);
            this.DeleteBtn.Text = "Удалить";
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            this.Controls.Add(this.DeleteBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Size = new System.Drawing.Size(955, 80);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "ProductUserCtrl";
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ProductUserCtrl_MouseClick);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.PictureBox ProductPic;
        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label DescriptionLbl;
        private System.Windows.Forms.Label ManufacturerLbl;
        private System.Windows.Forms.Label CostLbl;
        private System.Windows.Forms.Label SummaLbl;
        private System.Windows.Forms.PictureBox ActivePic;
        private System.Windows.Forms.Button SalesBtn;
        private System.Windows.Forms.Button DeleteBtn;
    }
}
