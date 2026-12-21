using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;
using ExportControl.Contracts;
using System.Globalization;

namespace ExportControlApp_v1._0
{
    partial class AddControlListForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private Label lblS;
        private DateTimePicker dtpStart;
        private Label lblE;
        private DateTimePicker dtpEnd;
        private Button btnSave;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblS = new Label();
            this.dtpStart = new DateTimePicker();
            this.lblE = new Label();
            this.dtpEnd = new DateTimePicker();
            this.btnSave = new Button();
            this.Text = "Новый список контролируемой продукции";
            this.Width = 350;
            this.Height = 200;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.lblS.Name = "lblS";
            this.lblS.Text = "Дата начала:";
            this.lblS.Left = 10;
            this.lblS.Top = 20;
            this.lblS.Width = 140;
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Left = 160;
            this.dtpStart.Top = 18;
            this.dtpStart.Width = 120;
            this.dtpStart.Format = DateTimePickerFormat.Short;
            this.lblE.Name = "lblE";
            this.lblE.Text = "Дата окончания:";
            this.lblE.Left = 10;
            this.lblE.Top = 60;
            this.lblE.Width = 140;
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Left = 160;
            this.dtpEnd.Top = 58;
            this.dtpEnd.Width = 120;
            this.dtpEnd.Format = DateTimePickerFormat.Short;
            this.dtpEnd.ShowCheckBox = true;
            this.dtpEnd.Checked = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Создать";
            this.btnSave.Left = 100;
            this.btnSave.Top = 110;
            this.btnSave.Width = 120;
            this.btnSave.Height = 30;
            this.Controls.AddRange(new Control[] { this.lblS, this.dtpStart, this.lblE, this.dtpEnd, this.btnSave });
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            this.Name = "AddControlListForm";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
