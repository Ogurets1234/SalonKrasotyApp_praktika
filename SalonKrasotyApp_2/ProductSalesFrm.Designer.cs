namespace SalonKrasotyApp
{
    partial class ProductSalesFrm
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
            this.ProductLbl = new System.Windows.Forms.Label();
            this.FiltrCmb = new System.Windows.Forms.ComboBox();
            this.productSaleDataGridView = new System.Windows.Forms.DataGridView();
            this.productSaleDataGridViewCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productSaleDataGridViewCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddBtn = new System.Windows.Forms.Button();
            this.EditBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.ProductLbl.Name = "ProductLbl";
            this.ProductLbl.Location = new System.Drawing.Point(20, 10);
            this.ProductLbl.Size = new System.Drawing.Size(480, 23);
            this.ProductLbl.Text = "Товар";
            this.Controls.Add(this.ProductLbl);
            this.FiltrCmb.Name = "FiltrCmb";
            this.FiltrCmb.Location = new System.Drawing.Point(20, 40);
            this.FiltrCmb.Size = new System.Drawing.Size(480, 24);
            this.FiltrCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.FiltrCmb.SelectedIndexChanged += new System.EventHandler(this.FiltrCmb_SelectedIndexChanged);
            this.Controls.Add(this.FiltrCmb);
            this.productSaleDataGridView.Name = "productSaleDataGridView";
            this.productSaleDataGridView.Location = new System.Drawing.Point(20, 75);
            this.productSaleDataGridView.Size = new System.Drawing.Size(480, 320);
            this.productSaleDataGridView.AutoGenerateColumns = false;
            this.productSaleDataGridView.ReadOnly = true;
            this.productSaleDataGridView.AllowUserToAddRows = false;
            this.productSaleDataGridView.RowHeadersVisible = false;
            this.productSaleDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productSaleDataGridViewCol0.Name = "productSaleDataGridViewCol0";
            this.productSaleDataGridViewCol0.DataPropertyName = "SaleDate";
            this.productSaleDataGridViewCol0.HeaderText = "Дата и время";
            this.productSaleDataGridViewCol0.Width = 300;
            this.productSaleDataGridView.Columns.Add(this.productSaleDataGridViewCol0);
            this.productSaleDataGridViewCol1.Name = "productSaleDataGridViewCol1";
            this.productSaleDataGridViewCol1.DataPropertyName = "Quantity";
            this.productSaleDataGridViewCol1.HeaderText = "Количество";
            this.productSaleDataGridViewCol1.Width = 150;
            this.productSaleDataGridView.Columns.Add(this.productSaleDataGridViewCol1);
            this.Controls.Add(this.productSaleDataGridView);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Location = new System.Drawing.Point(20, 410);
            this.AddBtn.Size = new System.Drawing.Size(110, 30);
            this.AddBtn.Text = "Добавить";
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            this.Controls.Add(this.AddBtn);
            this.EditBtn.Name = "EditBtn";
            this.EditBtn.Location = new System.Drawing.Point(140, 410);
            this.EditBtn.Size = new System.Drawing.Size(110, 30);
            this.EditBtn.Text = "Изменить";
            this.EditBtn.Click += new System.EventHandler(this.EditBtn_Click);
            this.Controls.Add(this.EditBtn);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Location = new System.Drawing.Point(260, 410);
            this.DeleteBtn.Size = new System.Drawing.Size(110, 30);
            this.DeleteBtn.Text = "Удалить";
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            this.Controls.Add(this.DeleteBtn);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(390, 410);
            this.ExitBtn.Size = new System.Drawing.Size(110, 30);
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(520, 460);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "ProductSalesFrm";
            this.Text = "Продажи товара";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ProductSalesFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label ProductLbl;
        private System.Windows.Forms.ComboBox FiltrCmb;
        private System.Windows.Forms.DataGridView productSaleDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn productSaleDataGridViewCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn productSaleDataGridViewCol1;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button EditBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
