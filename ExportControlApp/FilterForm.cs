using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    public partial class FilterForm : Form
    {
        private DataTable currentTable;
        public string ResultFilterString { get; private set; } = "";

        public FilterForm() : this(new DataTable())
        {
        }

        public FilterForm(DataTable data)
        {
            InitializeComponent();
            currentTable = data;
            foreach (DataColumn column in currentTable.Columns)
            {
                cmbColumns.Items.Add(column.ColumnName);
            }

            cmbColumns.SelectedIndexChanged += CmbColumns_SelectedIndexChanged;
            if (cmbColumns.Items.Count > 0)
                cmbColumns.SelectedIndex = 0;
        }

        private void CmbColumns_SelectedIndexChanged(object sender, EventArgs e)
        {
            clbValues.Items.Clear();
            string selectedColumn = cmbColumns.SelectedItem.ToString();
            DataView view = new DataView(currentTable);
            DataTable distinctValues = view.ToTable(true, selectedColumn);
            foreach (DataRow row in distinctValues.Rows)
            {
                string value = row[0].ToString();
                if (string.IsNullOrWhiteSpace(value))
                    value = "(Пусто)";
                clbValues.Items.Add(value, true);
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string selectedColumn = cmbColumns.SelectedItem.ToString();
            List<string> selectedValues = new List<string>();
            foreach (var item in clbValues.CheckedItems)
            {
                string val = item.ToString();
                if (val == "(Пусто)")
                    val = "";
                selectedValues.Add($"'{val.Replace("'", "''")}'");
            }

            if (selectedValues.Count == 0)
            {
                ResultFilterString = "1=0";
            }
            else
            {
                ResultFilterString = $"[{selectedColumn}] IN ({string.Join(",", selectedValues)})";
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResultFilterString = "";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
