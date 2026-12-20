namespace SalonKrasotyApp
{
    partial class AttachedProductFrm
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
            this.NameLbl = new System.Windows.Forms.Label();
            this.ImagesPnl = new System.Windows.Forms.FlowLayoutPanel();
            this.EditBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.NameLbl.Name = "NameLbl";
            this.NameLbl.Location = new System.Drawing.Point(20, 10);
            this.NameLbl.Size = new System.Drawing.Size(600, 23);
            this.NameLbl.Text = "Товар";
            this.Controls.Add(this.NameLbl);
            this.ImagesPnl.Name = "ImagesPnl";
            this.ImagesPnl.Location = new System.Drawing.Point(20, 40);
            this.ImagesPnl.Size = new System.Drawing.Size(600, 320);
            this.ImagesPnl.AutoScroll = true;
            this.Controls.Add(this.ImagesPnl);
            this.EditBtn.Name = "EditBtn";
            this.EditBtn.Location = new System.Drawing.Point(20, 375);
            this.EditBtn.Size = new System.Drawing.Size(150, 30);
            this.EditBtn.Text = "Изменить список";
            this.EditBtn.Click += new System.EventHandler(this.EditBtn_Click);
            this.Controls.Add(this.EditBtn);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(190, 375);
            this.ExitBtn.Size = new System.Drawing.Size(130, 30);
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(640, 420);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "AttachedProductFrm";
            this.Text = "Рекомендуемые товары";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.AttachedProductFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label NameLbl;
        private System.Windows.Forms.FlowLayoutPanel ImagesPnl;
        private System.Windows.Forms.Button EditBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
