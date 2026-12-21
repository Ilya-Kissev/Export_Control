using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;
using ExportControl.Contracts;
using System.Globalization;

namespace ExportControlApp_v1._0
{
    partial class AddRoleForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private Label lblP;
        private ComboBox cmbPersonPost;
        private Label lblR;
        private ComboBox cmbRoleType;
        private Label lblS;
        private DateTimePicker dtpStart;
        private Label lblE;
        private DateTimePicker dtpEnd;
        private Button btnSave;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblP = new Label();
            this.cmbPersonPost = new ComboBox();
            this.lblR = new Label();
            this.cmbRoleType = new ComboBox();
            this.lblS = new Label();
            this.dtpStart = new DateTimePicker();
            this.lblE = new Label();
            this.dtpEnd = new DateTimePicker();
            this.btnSave = new Button();
            this.Text = "AddRoleForm";
            this.Width = 430;
            this.Height = 260;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.lblP.Name = "lblP";
            this.lblP.Text = "Сотрудник (активный):";
            this.lblP.Left = 10;
            this.lblP.Top = 20;
            this.lblP.Width = 140;
            this.cmbPersonPost.Name = "cmbPersonPost";
            this.cmbPersonPost.Left = 160;
            this.cmbPersonPost.Top = 18;
            this.cmbPersonPost.Width = 230;
            this.cmbPersonPost.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblR.Name = "lblR";
            this.lblR.Text = "Тип роли:";
            this.lblR.Left = 10;
            this.lblR.Top = 55;
            this.lblR.Width = 140;
            this.cmbRoleType.Name = "cmbRoleType";
            this.cmbRoleType.Left = 160;
            this.cmbRoleType.Top = 53;
            this.cmbRoleType.Width = 230;
            this.cmbRoleType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblS.Name = "lblS";
            this.lblS.Text = "Дата начала приказа:";
            this.lblS.Left = 10;
            this.lblS.Top = 90;
            this.lblS.Width = 140;
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Left = 160;
            this.dtpStart.Top = 88;
            this.dtpStart.Width = 120;
            this.dtpStart.Format = DateTimePickerFormat.Short;
            this.lblE.Name = "lblE";
            this.lblE.Text = "Дата окончания:";
            this.lblE.Left = 10;
            this.lblE.Top = 125;
            this.lblE.Width = 140;
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Left = 160;
            this.dtpEnd.Top = 123;
            this.dtpEnd.Width = 120;
            this.dtpEnd.Format = DateTimePickerFormat.Short;
            this.dtpEnd.ShowCheckBox = true;
            this.dtpEnd.Checked = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Внести в приказ";
            this.btnSave.Left = 160;
            this.btnSave.Top = 170;
            this.btnSave.Width = 150;
            this.btnSave.Height = 30;
            this.Controls.AddRange(new Control[] { this.lblP, this.cmbPersonPost, this.lblR, this.cmbRoleType, this.lblS, this.dtpStart, this.lblE, this.dtpEnd, this.btnSave });
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            this.Name = "AddRoleForm";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
