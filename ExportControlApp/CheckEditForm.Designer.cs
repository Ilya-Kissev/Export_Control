using System;
using System.Data;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    partial class CheckEditForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private Label lblMat;
        private ComboBox cmbMaterial;
        private Label lblRes;
        private ComboBox cmbResult;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Button btnSave;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblMat = new Label();
            this.cmbMaterial = new ComboBox();
            this.lblRes = new Label();
            this.cmbResult = new ComboBox();
            this.lblStart = new Label();
            this.dtpStart = new DateTimePicker();
            this.lblEnd = new Label();
            this.dtpEnd = new DateTimePicker();
            this.btnSave = new Button();
            this.Text = "CheckEditForm";
            this.Width = 450;
            this.Height = 300;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.lblMat.Name = "lblMat";
            this.lblMat.Text = "Материал:";
            this.lblMat.Left = 10;
            this.lblMat.Top = 20;
            this.lblMat.Width = 100;
            this.cmbMaterial.Name = "cmbMaterial";
            this.cmbMaterial.Left = 120;
            this.cmbMaterial.Top = 20;
            this.cmbMaterial.Width = 300;
            this.cmbMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblRes.Name = "lblRes";
            this.lblRes.Text = "Результат:";
            this.lblRes.Left = 10;
            this.lblRes.Top = 60;
            this.lblRes.Width = 100;
            this.cmbResult.Name = "cmbResult";
            this.cmbResult.Left = 120;
            this.cmbResult.Top = 60;
            this.cmbResult.Width = 100;
            this.cmbResult.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbResult.Items.AddRange(new string[] { "0", "+", "-" });
            this.cmbResult.SelectedIndex = 0;
            this.lblStart.Name = "lblStart";
            this.lblStart.Text = "Дата начала:";
            this.lblStart.Left = 10;
            this.lblStart.Top = 100;
            this.lblStart.Width = 100;
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Left = 120;
            this.dtpStart.Top = 100;
            this.dtpStart.Width = 120;
            this.dtpStart.Format = DateTimePickerFormat.Short;
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Text = "Окончание:";
            this.lblEnd.Left = 10;
            this.lblEnd.Top = 140;
            this.lblEnd.Width = 100;
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Left = 120;
            this.dtpEnd.Top = 140;
            this.dtpEnd.Width = 120;
            this.dtpEnd.Format = DateTimePickerFormat.Short;
            this.dtpEnd.ShowCheckBox = true;
            this.dtpEnd.Checked = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Сохранить";
            this.btnSave.Left = 120;
            this.btnSave.Top = 200;
            this.btnSave.Width = 120;
            this.Controls.AddRange(new Control[] { this.lblMat, this.cmbMaterial, this.lblRes, this.cmbResult, this.lblStart, this.dtpStart, this.lblEnd, this.dtpEnd, this.btnSave });
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            this.Name = "CheckEditForm";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
