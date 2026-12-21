using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;
using ExportControl.Contracts;
using System.Globalization;

namespace ExportControlApp_v1._0
{
    public partial class AddRoleForm : Form
    {
        public AddRoleForm() : this("ЭК", 0, null, null)
        {
        }

        private string _type;
        private int _secGroupId;
        public AddRoleForm(string type, int secGroupId, DateTime? presetStart, object presetEnd)
        {
            _type = type;
            _secGroupId = secGroupId;
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            Text = presetStart.HasValue ? $"Добавление в приказ ({_type})" : $"Создание нового приказа ({_type})";
            if (presetStart.HasValue)
            {
                dtpStart.Value = presetStart.Value;
                dtpStart.Enabled = false;
                if (presetEnd != null && presetEnd != DBNull.Value)
                {
                    dtpEnd.Value = Convert.ToDateTime(presetEnd);
                    dtpEnd.Checked = true;
                }
                else
                {
                    dtpEnd.Checked = false;
                }

                dtpEnd.Enabled = false;
            }

            LoadData();
        }

        private void LoadData()
        {
            string sqlPeople = @"SELECT np.natperson_post_id, CONCAT(p.surname, ' ', p.name, ' — ', post.post_name) AS display
                                 FROM natperson_post np
                                 JOIN natural_person p ON np.natperson_id = p.natperson_id
                                 JOIN post ON np.post_id = post.post_id
                                 WHERE NOW() BETWEEN np.date_start AND COALESCE(np.date_end, '9999-12-31')";
            DataTable dtPeople = DatabaseHelper.GetDataTable(sqlPeople, cmd => cmd.CommandType = CommandType.Text);
            cmbPersonPost.DataSource = dtPeople;
            cmbPersonPost.DisplayMember = "display";
            cmbPersonPost.ValueMember = "natperson_post_id";
            string roleTable = (_type == "ЭК") ? "ec_role_types" : "vkek_role_types";
            string roleIdCol = (_type == "ЭК") ? "ec_role_type_id" : "vkek_role_type_id";
            DataTable dtRoles = DatabaseHelper.GetDataTable($"SELECT {roleIdCol}, name FROM {roleTable}", cmd => cmd.CommandType = CommandType.Text);
            cmbRoleType.DataSource = dtRoles;
            cmbRoleType.DisplayMember = "name";
            cmbRoleType.ValueMember = roleIdCol;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbPersonPost.SelectedValue == null || cmbRoleType.SelectedValue == null)
                return;
            if (dtpEnd.Checked && dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("Дата окончания действия приказа не может быть раньше даты начала.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string procName = (_type == "ЭК") ? "add_ec_role1" : "add_vkek_role1";
            bool success = DatabaseHelper.ExecuteUpdate(procName, cmd =>
            {
                if (_type == "ЭК")
                {
                    cmd.Parameters.AddWithValue("@a_natperson_post_id", cmbPersonPost.SelectedValue);
                    cmd.Parameters.AddWithValue("@b_ec_role_type_id", cmbRoleType.SelectedValue);
                    cmd.Parameters.AddWithValue("@c_ec_id", _secGroupId);
                    cmd.Parameters.AddWithValue("@d_date_start", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@e_date_end", dtpEnd.Checked ? (object)dtpEnd.Value.Date : DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@p_natperson_post_id", cmbPersonPost.SelectedValue);
                    cmd.Parameters.AddWithValue("@p_role_type_id", cmbRoleType.SelectedValue);
                    cmd.Parameters.AddWithValue("@p_vkek_group_id", _secGroupId);
                    cmd.Parameters.AddWithValue("@p_date_start", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@p_date_end", dtpEnd.Checked ? (object)dtpEnd.Value.Date : DBNull.Value);
                }
            });
            if (success)
            {
                MessageBox.Show("Запись успешно внесена в приказ!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
