using System;
using System.Data;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    public partial class CheckEditForm : Form
    {
        public CheckEditForm() : this("Проверки ЭК", null)
        {
        }

        private int? _checkId;
        private string _checkType;
        private string expectedVersion = "";
        public CheckEditForm(string checkType, int? checkId = null)
        {
            _checkId = checkId;
            _checkType = checkType;
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            Text = _checkId.HasValue ? $"Редактирование ({_checkType})" : $"Добавление ({_checkType})";
            LoadMaterials();
            if (_checkId.HasValue)
                LoadExistingData();
        }

        private void LoadMaterials()
        {
            DataTable dt = DatabaseHelper.GetDataTable("SELECT material_id, CONCAT('[ID: ', material_id, '] ', heading) as display FROM materials", cmd => cmd.CommandType = CommandType.Text);
            cmbMaterial.DataSource = dt;
            cmbMaterial.DisplayMember = "display";
            cmbMaterial.ValueMember = "material_id";
        }

        private void LoadExistingData()
        {
            DataTable dt = DatabaseHelper.GetDataTable(_checkType == "Проверки ЭК" ? "SELECT * FROM ec_check WHERE ec_check_id = @id" : "SELECT * FROM vkek_check WHERE vkek_check_id = @id", cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", _checkId.Value);
            });
            if (dt.Rows.Count > 0)
            {
                expectedVersion = Convert.ToString(dt.ExtendedProperties["Version"]);
                var row = dt.Rows[0];
                cmbMaterial.SelectedValue = row["material_id"];
                if (row["result"] != DBNull.Value)
                    cmbResult.SelectedItem = row["result"].ToString();
                dtpStart.Value = Convert.ToDateTime(row["date_start"]);
                if (row["date_end"] != DBNull.Value)
                {
                    dtpEnd.Value = Convert.ToDateTime(row["date_end"]);
                    dtpEnd.Checked = true;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Checked && dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("Дата окончания проверки не может быть раньше даты начала.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string procName;
            if (_checkType == "Проверки ЭК")
                procName = _checkId.HasValue ? "update_ec_check" : "add_ec_check";
            else
                procName = _checkId.HasValue ? "update_vkek_check" : "add_vkek_check";
            bool success = DatabaseHelper.ExecuteUpdate(procName, cmd =>
            {
                if (_checkId.HasValue)
                    cmd.Parameters.AddWithValue("@p_check_id", _checkId.Value);
                cmd.Parameters.AddWithValue("@p_material_id", cmbMaterial.SelectedValue);
                cmd.Parameters.AddWithValue("@p_date_start", dtpStart.Value.Date);
                cmd.Parameters.AddWithValue("@p_date_end", dtpEnd.Checked ? (object)dtpEnd.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@p_result", cmbResult.SelectedItem.ToString());
            }, expectedVersion);
            if (success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
