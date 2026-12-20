namespace SalonKrasotyApp
{
    partial class AddEditProductFrm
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
            this.TitleLbl = new System.Windows.Forms.Label();
            this.IdLbl = new System.Windows.Forms.Label();
            this.idTextBox = new System.Windows.Forms.TextBox();
            this.NameLbl = new System.Windows.Forms.Label();
            this.titleTextBox = new System.Windows.Forms.TextBox();
            this.CostLbl = new System.Windows.Forms.Label();
            this.costUpDown = new System.Windows.Forms.NumericUpDown();
            this.DescLbl = new System.Windows.Forms.Label();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.ManLbl = new System.Windows.Forms.Label();
            this.manufacturerComboBox = new System.Windows.Forms.ComboBox();
            this.isActiveCheckBox = new System.Windows.Forms.CheckBox();
            this.ProductPic = new System.Windows.Forms.PictureBox();
            this.SelectPictBtn = new System.Windows.Forms.Button();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Location = new System.Drawing.Point(20, 10);
            this.TitleLbl.Size = new System.Drawing.Size(400, 23);
            this.TitleLbl.Text = "Товар";
            this.Controls.Add(this.TitleLbl);
            this.IdLbl.Name = "IdLbl";
            this.IdLbl.Location = new System.Drawing.Point(20, 45);
            this.IdLbl.Size = new System.Drawing.Size(120, 23);
            this.IdLbl.Text = "Идентификатор";
            this.Controls.Add(this.IdLbl);
            this.idTextBox.Name = "idTextBox";
            this.idTextBox.Location = new System.Drawing.Point(160, 45);
            this.idTextBox.Size = new System.Drawing.Size(100, 24);
            this.idTextBox.ReadOnly = true;
            this.Controls.Add(this.idTextBox);
            this.NameLbl.Name = "NameLbl";
            this.NameLbl.Location = new System.Drawing.Point(20, 80);
            this.NameLbl.Size = new System.Drawing.Size(120, 23);
            this.NameLbl.Text = "Наименование";
            this.Controls.Add(this.NameLbl);
            this.titleTextBox.Name = "titleTextBox";
            this.titleTextBox.Location = new System.Drawing.Point(160, 80);
            this.titleTextBox.Size = new System.Drawing.Size(370, 24);
            this.Controls.Add(this.titleTextBox);
            this.CostLbl.Name = "CostLbl";
            this.CostLbl.Location = new System.Drawing.Point(20, 115);
            this.CostLbl.Size = new System.Drawing.Size(120, 23);
            this.CostLbl.Text = "Стоимость";
            this.Controls.Add(this.CostLbl);
            this.costUpDown.Name = "costUpDown";
            this.costUpDown.Location = new System.Drawing.Point(160, 115);
            this.costUpDown.Size = new System.Drawing.Size(150, 24);
            this.costUpDown.DecimalPlaces = 2;
            this.costUpDown.Maximum = 10000000;
            this.Controls.Add(this.costUpDown);
            this.DescLbl.Name = "DescLbl";
            this.DescLbl.Location = new System.Drawing.Point(20, 150);
            this.DescLbl.Size = new System.Drawing.Size(120, 23);
            this.DescLbl.Text = "Описание";
            this.Controls.Add(this.DescLbl);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Location = new System.Drawing.Point(160, 150);
            this.descriptionTextBox.Size = new System.Drawing.Size(370, 90);
            this.descriptionTextBox.Multiline = true;
            this.Controls.Add(this.descriptionTextBox);
            this.ManLbl.Name = "ManLbl";
            this.ManLbl.Location = new System.Drawing.Point(20, 255);
            this.ManLbl.Size = new System.Drawing.Size(120, 23);
            this.ManLbl.Text = "Производитель";
            this.Controls.Add(this.ManLbl);
            this.manufacturerComboBox.Name = "manufacturerComboBox";
            this.manufacturerComboBox.Location = new System.Drawing.Point(160, 255);
            this.manufacturerComboBox.Size = new System.Drawing.Size(250, 24);
            this.manufacturerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Controls.Add(this.manufacturerComboBox);
            this.isActiveCheckBox.Name = "isActiveCheckBox";
            this.isActiveCheckBox.Location = new System.Drawing.Point(160, 290);
            this.isActiveCheckBox.Size = new System.Drawing.Size(200, 24);
            this.isActiveCheckBox.Text = "Товар продаётся";
            this.Controls.Add(this.isActiveCheckBox);
            this.ProductPic.Name = "ProductPic";
            this.ProductPic.Location = new System.Drawing.Point(160, 320);
            this.ProductPic.Size = new System.Drawing.Size(140, 140);
            this.ProductPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Controls.Add(this.ProductPic);
            this.SelectPictBtn.Name = "SelectPictBtn";
            this.SelectPictBtn.Location = new System.Drawing.Point(310, 320);
            this.SelectPictBtn.Size = new System.Drawing.Size(130, 30);
            this.SelectPictBtn.Text = "Выбрать";
            this.SelectPictBtn.Click += new System.EventHandler(this.SelectPictBtn_Click);
            this.Controls.Add(this.SelectPictBtn);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Location = new System.Drawing.Point(160, 475);
            this.SaveBtn.Size = new System.Drawing.Size(130, 30);
            this.SaveBtn.Text = "Сохранить";
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            this.Controls.Add(this.SaveBtn);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(300, 475);
            this.ExitBtn.Size = new System.Drawing.Size(130, 30);
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(560, 520);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "AddEditProductFrm";
            this.Text = "Товар";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.AddEditProductFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label IdLbl;
        private System.Windows.Forms.TextBox idTextBox;
        private System.Windows.Forms.Label NameLbl;
        private System.Windows.Forms.TextBox titleTextBox;
        private System.Windows.Forms.Label CostLbl;
        private System.Windows.Forms.NumericUpDown costUpDown;
        private System.Windows.Forms.Label DescLbl;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.Label ManLbl;
        private System.Windows.Forms.ComboBox manufacturerComboBox;
        private System.Windows.Forms.CheckBox isActiveCheckBox;
        private System.Windows.Forms.PictureBox ProductPic;
        private System.Windows.Forms.Button SelectPictBtn;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
