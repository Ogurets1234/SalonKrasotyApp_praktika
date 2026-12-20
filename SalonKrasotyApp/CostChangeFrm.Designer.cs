namespace SalonKrasotyApp
{
    partial class CostChangeFrm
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
            this.InfoLbl = new System.Windows.Forms.Label();
            this.AddCostTxt = new System.Windows.Forms.TextBox();
            this.EditCostBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.InfoLbl.Name = "InfoLbl";
            this.InfoLbl.Location = new System.Drawing.Point(20, 15);
            this.InfoLbl.Size = new System.Drawing.Size(200, 23);
            this.InfoLbl.Text = "Увеличить стоимость на:";
            this.Controls.Add(this.InfoLbl);
            this.AddCostTxt.Name = "AddCostTxt";
            this.AddCostTxt.Location = new System.Drawing.Point(20, 40);
            this.AddCostTxt.Size = new System.Drawing.Size(200, 24);
            this.AddCostTxt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.AddCostTxt_KeyPress);
            this.Controls.Add(this.AddCostTxt);
            this.EditCostBtn.Name = "EditCostBtn";
            this.EditCostBtn.Location = new System.Drawing.Point(20, 80);
            this.EditCostBtn.Size = new System.Drawing.Size(130, 30);
            this.EditCostBtn.Text = "Изменить";
            this.EditCostBtn.Click += new System.EventHandler(this.EditCostBtn_Click);
            this.Controls.Add(this.EditCostBtn);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(170, 80);
            this.ExitBtn.Size = new System.Drawing.Size(130, 30);
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(340, 130);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "CostChangeFrm";
            this.Text = "Изменение стоимости";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.CostChangeFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label InfoLbl;
        private System.Windows.Forms.TextBox AddCostTxt;
        private System.Windows.Forms.Button EditCostBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
