using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ExportControl.Contracts;
using System.Globalization;
using System.Linq;

namespace ExportControlApp_v1._0
{
    partial class CommissionEditForm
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
        private Label lblCheck;
        private ComboBox cmbCheck;
        private Label lblSec;
        private ComboBox cmbSectionGroup;
        private Label lblProtocol;
        private TextBox txtProtocol;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblAct;
        private TextBox txtActNumber;
        private Label lblComp;
        private CheckedListBox clbComposition;
        private Button btnSelectAll;
        private Button btnSave;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblMat = new Label();
            this.cmbMaterial = new ComboBox();
            this.lblCheck = new Label();
            this.cmbCheck = new ComboBox();
            this.lblSec = new Label();
            this.cmbSectionGroup = new ComboBox();
            this.lblProtocol = new Label();
            this.txtProtocol = new TextBox();
            this.lblDate = new Label();
            this.dtpDate = new DateTimePicker();
            this.lblAct = new Label();
            this.txtActNumber = new TextBox();
            this.lblComp = new Label();
            this.clbComposition = new CheckedListBox();
            this.btnSelectAll = new Button();
            this.btnSave = new Button();
            this.Text = "CommissionEditForm";
            this.Width = 550;
            this.Height = 560;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.lblMat.Name = "lblMat";
            this.lblMat.Text = "Материал:";
            this.lblMat.Left = 10;
            this.lblMat.Top = 20;
            this.lblMat.Width = 110;
            this.cmbMaterial.Name = "cmbMaterial";
            this.cmbMaterial.Left = 130;
            this.cmbMaterial.Top = 18;
            this.cmbMaterial.Width = 380;
            this.cmbMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblCheck.Name = "lblCheck";
            this.lblCheck.Text = "Проверка:";
            this.lblCheck.Left = 10;
            this.lblCheck.Top = 55;
            this.lblCheck.Width = 110;
            this.cmbCheck.Name = "cmbCheck";
            this.cmbCheck.Left = 130;
            this.cmbCheck.Top = 53;
            this.cmbCheck.Width = 380;
            this.cmbCheck.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblSec.Name = "lblSec";
            this.lblSec.Text = "Секция ЭК:";
            this.lblSec.Left = 10;
            this.lblSec.Top = 90;
            this.lblSec.Width = 110;
            this.cmbSectionGroup.Name = "cmbSectionGroup";
            this.cmbSectionGroup.Left = 130;
            this.cmbSectionGroup.Top = 88;
            this.cmbSectionGroup.Width = 380;
            this.cmbSectionGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblProtocol.Name = "lblProtocol";
            this.lblProtocol.Text = "№ Протокола:";
            this.lblProtocol.Left = 10;
            this.lblProtocol.Top = 125;
            this.lblProtocol.Width = 110;
            this.txtProtocol.Name = "txtProtocol";
            this.txtProtocol.Left = 130;
            this.txtProtocol.Top = 123;
            this.txtProtocol.Width = 150;
            this.lblDate.Name = "lblDate";
            this.lblDate.Text = "Дата:";
            this.lblDate.Left = 290;
            this.lblDate.Top = 125;
            this.lblDate.Width = 100;
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Left = 390;
            this.dtpDate.Top = 123;
            this.dtpDate.Width = 120;
            this.dtpDate.Format = DateTimePickerFormat.Short;
            this.lblAct.Name = "lblAct";
            this.lblAct.Text = "№ Акта:";
            this.lblAct.Left = 10;
            this.lblAct.Top = 160;
            this.lblAct.Width = 110;
            this.txtActNumber.Name = "txtActNumber";
            this.txtActNumber.Left = 130;
            this.txtActNumber.Top = 158;
            this.txtActNumber.Width = 150;
            this.Controls.Add(this.lblAct);
            this.Controls.Add(this.txtActNumber);
            this.lblComp.Name = "lblComp";
            this.lblComp.Text = "Выберите состав комиссии (из действующего приказа):";
            this.lblComp.Left = 10;
            this.lblComp.Top = 195;
            this.lblComp.Width = 500;
            this.clbComposition.Name = "clbComposition";
            this.clbComposition.Left = 10;
            this.clbComposition.Top = 220;
            this.clbComposition.Width = 500;
            this.clbComposition.Height = 220;
            this.clbComposition.CheckOnClick = true;
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Text = "Выбрать всех";
            this.btnSelectAll.Left = 500;
            this.btnSelectAll.Top = 185;
            this.btnSelectAll.Width = 110;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Сохранить комиссию";
            this.btnSave.Left = 180;
            this.btnSave.Top = 460;
            this.btnSave.Width = 180;
            this.btnSave.Height = 35;
            this.dtpDate.ValueChanged += new System.EventHandler(this.DtpDate_ValueChanged);
            this.Controls.AddRange(new Control[] { this.lblMat, this.cmbMaterial, this.lblCheck, this.cmbCheck, this.lblSec, this.cmbSectionGroup, this.lblProtocol, this.txtProtocol, this.lblDate, this.dtpDate, this.lblComp, this.clbComposition, this.btnSave });
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click0);
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            this.cmbMaterial.SelectedIndexChanged += new System.EventHandler(this.CmbMaterial_SelectedIndexChanged);
            this.cmbCheck.SelectedIndexChanged += new System.EventHandler(this.CmbCheck_SelectedIndexChanged);
            this.cmbSectionGroup.SelectedIndexChanged += new System.EventHandler(this.cmbSectionGroup_SelectedIndexChanged1);
            this.Name = "CommissionEditForm";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
