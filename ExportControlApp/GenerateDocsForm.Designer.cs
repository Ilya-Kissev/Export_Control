using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace ExportControlApp_v1._0
{
    partial class GenerateDocsForm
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
        private Label lblDocs;
        private CheckedListBox clbDocs;
        private Label lblDir;
        private TextBox txtOutputDir;
        private Button btnBrowse;
        private Button btnSave;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblMat = new Label();
            this.cmbMaterial = new ComboBox();
            this.lblDocs = new Label();
            this.clbDocs = new CheckedListBox();
            this.lblDir = new Label();
            this.txtOutputDir = new TextBox();
            this.btnBrowse = new Button();
            this.btnSave = new Button();
            this.Text = "Создание документов";
            this.Width = 500;
            this.Height = 350;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.lblMat.Name = "lblMat";
            this.lblMat.Text = "Материал:";
            this.lblMat.Left = 10;
            this.lblMat.Top = 20;
            this.lblMat.Width = 100;
            this.cmbMaterial.Name = "cmbMaterial";
            this.cmbMaterial.Left = 120;
            this.cmbMaterial.Top = 18;
            this.cmbMaterial.Width = 350;
            this.cmbMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblDocs.Name = "lblDocs";
            this.lblDocs.Text = "Документы:";
            this.lblDocs.Left = 10;
            this.lblDocs.Top = 60;
            this.lblDocs.Width = 100;
            this.clbDocs.Name = "clbDocs";
            this.clbDocs.Left = 120;
            this.clbDocs.Top = 60;
            this.clbDocs.Width = 350;
            this.clbDocs.Height = 90;
            this.clbDocs.CheckOnClick = true;
            this.clbDocs.Items.AddRange(new object[] { "Заключение", "Акт", "Протокол ЭК", "Протокол ВКЭК" });
            this.lblDir.Name = "lblDir";
            this.lblDir.Text = "Папка сохр.:";
            this.lblDir.Left = 10;
            this.lblDir.Top = 170;
            this.lblDir.Width = 100;
            this.txtOutputDir.Name = "txtOutputDir";
            this.txtOutputDir.Left = 120;
            this.txtOutputDir.Top = 168;
            this.txtOutputDir.Width = 260;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Text = "Обзор...";
            this.btnBrowse.Left = 390;
            this.btnBrowse.Top = 167;
            this.btnBrowse.Width = 80;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Сохранить";
            this.btnSave.Left = 120;
            this.btnSave.Top = 220;
            this.btnSave.Width = 150;
            this.btnSave.Height = 40;
            this.Controls.AddRange(new Control[] { this.lblMat, this.cmbMaterial, this.lblDocs, this.clbDocs, this.lblDir, this.txtOutputDir, this.btnBrowse, this.btnSave });
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click0);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click1);
            this.Name = "GenerateDocsForm";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
