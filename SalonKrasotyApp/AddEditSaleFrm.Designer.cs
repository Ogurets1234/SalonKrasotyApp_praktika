namespace SalonKrasotyApp
{
    partial class AddEditSaleFrm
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
            this.DateLbl = new System.Windows.Forms.Label();
            this.saleDatePicker = new System.Windows.Forms.DateTimePicker();
            this.QtyLbl = new System.Windows.Forms.Label();
            this.quantityUpDown = new System.Windows.Forms.NumericUpDown();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.DateLbl.Name = "DateLbl";
            this.DateLbl.Location = new System.Drawing.Point(20, 20);
            this.DateLbl.Size = new System.Drawing.Size(120, 23);
            this.DateLbl.Text = "Дата продажи";
            this.Controls.Add(this.DateLbl);
            this.saleDatePicker.Name = "saleDatePicker";
            this.saleDatePicker.Location = new System.Drawing.Point(150, 20);
            this.saleDatePicker.Size = new System.Drawing.Size(190, 24);
            this.saleDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.saleDatePicker.CustomFormat = "dd.MM.yyyy HH:mm";
            this.Controls.Add(this.saleDatePicker);
            this.QtyLbl.Name = "QtyLbl";
            this.QtyLbl.Location = new System.Drawing.Point(20, 60);
            this.QtyLbl.Size = new System.Drawing.Size(120, 23);
            this.QtyLbl.Text = "Количество";
            this.Controls.Add(this.QtyLbl);
            this.quantityUpDown.Name = "quantityUpDown";
            this.quantityUpDown.Location = new System.Drawing.Point(150, 60);
            this.quantityUpDown.Size = new System.Drawing.Size(100, 24);
            this.quantityUpDown.Maximum = 10000;
            this.quantityUpDown.Minimum = 1;
            this.Controls.Add(this.quantityUpDown);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Location = new System.Drawing.Point(20, 115);
            this.SaveBtn.Size = new System.Drawing.Size(130, 30);
            this.SaveBtn.Text = "Сохранить";
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            this.Controls.Add(this.SaveBtn);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(200, 115);
            this.ExitBtn.Size = new System.Drawing.Size(130, 30);
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(360, 170);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "AddEditSaleFrm";
            this.Text = "Данные о продаже";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.AddEditSaleFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label DateLbl;
        private System.Windows.Forms.DateTimePicker saleDatePicker;
        private System.Windows.Forms.Label QtyLbl;
        private System.Windows.Forms.NumericUpDown quantityUpDown;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
