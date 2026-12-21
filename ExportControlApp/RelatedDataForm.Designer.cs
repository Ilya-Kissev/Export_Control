using System.Data;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    partial class RelatedDataForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private DataGridView dgv;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.dgv = new DataGridView();
            this.Text = "Связанные данные";
            this.Width = 600;
            this.Height = 400;
            this.StartPosition = FormStartPosition.CenterParent;
            this.dgv.Name = "dgv";
            this.dgv.Dock = DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Controls.Add(this.dgv);
            this.Name = "RelatedDataForm";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
