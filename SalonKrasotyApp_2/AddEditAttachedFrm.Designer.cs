namespace SalonKrasotyApp
{
    partial class AddEditAttachedFrm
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
            this.AllLbl = new System.Windows.Forms.Label();
            this.productDataGridView = new System.Windows.Forms.DataGridView();
            this.productDataGridViewCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productDataGridViewCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productDataGridViewCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AttLbl = new System.Windows.Forms.Label();
            this.attachedDataGridView = new System.Windows.Forms.DataGridView();
            this.attachedDataGridViewCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.attachedDataGridViewCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.attachedDataGridViewCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.AllLbl.Name = "AllLbl";
            this.AllLbl.Location = new System.Drawing.Point(20, 10);
            this.AllLbl.Size = new System.Drawing.Size(200, 23);
            this.AllLbl.Text = "Все товары";
            this.Controls.Add(this.AllLbl);
            this.productDataGridView.Name = "productDataGridView";
            this.productDataGridView.Location = new System.Drawing.Point(20, 40);
            this.productDataGridView.Size = new System.Drawing.Size(360, 340);
            this.productDataGridView.AutoGenerateColumns = false;
            this.productDataGridView.ReadOnly = true;
            this.productDataGridView.AllowUserToAddRows = false;
            this.productDataGridView.RowHeadersVisible = false;
            this.productDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productDataGridViewCol0.Name = "productDataGridViewCol0";
            this.productDataGridViewCol0.DataPropertyName = "ID";
            this.productDataGridViewCol0.HeaderText = "ID";
            this.productDataGridViewCol0.Width = 50;
            this.productDataGridView.Columns.Add(this.productDataGridViewCol0);
            this.productDataGridViewCol1.Name = "productDataGridViewCol1";
            this.productDataGridViewCol1.DataPropertyName = "Title";
            this.productDataGridViewCol1.HeaderText = "Название";
            this.productDataGridViewCol1.Width = 200;
            this.productDataGridView.Columns.Add(this.productDataGridViewCol1);
            this.productDataGridViewCol2.Name = "productDataGridViewCol2";
            this.productDataGridViewCol2.DataPropertyName = "Cost";
            this.productDataGridViewCol2.HeaderText = "Стоимость";
            this.productDataGridViewCol2.Width = 100;
            this.productDataGridView.Columns.Add(this.productDataGridViewCol2);
            this.Controls.Add(this.productDataGridView);
            this.AttLbl.Name = "AttLbl";
            this.AttLbl.Location = new System.Drawing.Point(520, 10);
            this.AttLbl.Size = new System.Drawing.Size(200, 23);
            this.AttLbl.Text = "Рекомендуемые";
            this.Controls.Add(this.AttLbl);
            this.attachedDataGridView.Name = "attachedDataGridView";
            this.attachedDataGridView.Location = new System.Drawing.Point(520, 40);
            this.attachedDataGridView.Size = new System.Drawing.Size(360, 340);
            this.attachedDataGridView.AutoGenerateColumns = false;
            this.attachedDataGridView.ReadOnly = true;
            this.attachedDataGridView.AllowUserToAddRows = false;
            this.attachedDataGridView.RowHeadersVisible = false;
            this.attachedDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.attachedDataGridViewCol0.Name = "attachedDataGridViewCol0";
            this.attachedDataGridViewCol0.DataPropertyName = "ID";
            this.attachedDataGridViewCol0.HeaderText = "ID";
            this.attachedDataGridViewCol0.Width = 50;
            this.attachedDataGridView.Columns.Add(this.attachedDataGridViewCol0);
            this.attachedDataGridViewCol1.Name = "attachedDataGridViewCol1";
            this.attachedDataGridViewCol1.DataPropertyName = "Title";
            this.attachedDataGridViewCol1.HeaderText = "Название";
            this.attachedDataGridViewCol1.Width = 200;
            this.attachedDataGridView.Columns.Add(this.attachedDataGridViewCol1);
            this.attachedDataGridViewCol2.Name = "attachedDataGridViewCol2";
            this.attachedDataGridViewCol2.DataPropertyName = "Cost";
            this.attachedDataGridViewCol2.HeaderText = "Стоимость";
            this.attachedDataGridViewCol2.Width = 100;
            this.attachedDataGridView.Columns.Add(this.attachedDataGridViewCol2);
            this.Controls.Add(this.attachedDataGridView);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Location = new System.Drawing.Point(390, 140);
            this.AddBtn.Size = new System.Drawing.Size(120, 30);
            this.AddBtn.Text = "Добавить ==>";
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            this.Controls.Add(this.AddBtn);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Location = new System.Drawing.Point(390, 190);
            this.DeleteBtn.Size = new System.Drawing.Size(120, 30);
            this.DeleteBtn.Text = "<== Удалить";
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            this.Controls.Add(this.DeleteBtn);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(750, 395);
            this.ExitBtn.Size = new System.Drawing.Size(130, 30);
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 440);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "AddEditAttachedFrm";
            this.Text = "Изменение рекомендуемых товаров";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.AddEditAttachedFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label AllLbl;
        private System.Windows.Forms.DataGridView productDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn productDataGridViewCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn productDataGridViewCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn productDataGridViewCol2;
        private System.Windows.Forms.Label AttLbl;
        private System.Windows.Forms.DataGridView attachedDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn attachedDataGridViewCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn attachedDataGridViewCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn attachedDataGridViewCol2;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
