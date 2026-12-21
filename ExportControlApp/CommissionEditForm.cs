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
    public partial class CommissionEditForm : Form
    {
        public CommissionEditForm() : this("Комиссии ЭК", -1)
        {
        }

        private string _type;
        private int _commissionId;
        private bool _isUpdatingSelection = false;
        public CommissionEditForm(string type) : this(type, -1)
        {
        }

        public CommissionEditForm(string type, int commissionId)
        {
            _type = type;
            _commissionId = commissionId;
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            dtpDate.Value = DateTime.Today;
            Text = _commissionId == -1 ? $"Добавление записи: {_type}" : $"Редактирование записи: {_type}";
            lblAct.Visible = txtActNumber.Visible = _type == "Комиссии ВКЭК";
            lblSec.Text = _type == "Комиссии ЭК" ? "Секция ЭК:" : "Группа ВКЭК:";
            LoadInitialData();
            if (_commissionId != -1)
                LoadCommissionData();
        }

        private void DtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && !DesignMode)
                LoadActiveOrderComposition();
        }

        private void LoadInitialData()
        {
            DataTable dtMaterials = DatabaseHelper.GetDataTable("SELECT material_id, CONCAT('[ID: ', material_id, '] ', heading) as display FROM materials", cmd => cmd.CommandType = CommandType.Text);
            cmbMaterial.DataSource = dtMaterials;
            cmbMaterial.DisplayMember = "display";
            cmbMaterial.ValueMember = "material_id";
            string checkTable = (_type == "Комиссии ЭК") ? "ec_check" : "vkek_check";
            string idCheckCol = (_type == "Комиссии ЭК") ? "ec_check_id" : "vkek_check_id";
            DataTable dtChecks = DatabaseHelper.GetDataTable($"SELECT {idCheckCol}, material_id, CONCAT('Проверка ID: ', {idCheckCol}, ' (Мат. ID: ', material_id, ')') as display FROM {checkTable}", cmd => cmd.CommandType = CommandType.Text);
            cmbCheck.DataSource = dtChecks;
            cmbCheck.DisplayMember = "display";
            cmbCheck.ValueMember = idCheckCol;
            string secTable = (_type == "Комиссии ЭК") ? "ec_sections" : "vkek_groups";
            string secIdCol = (_type == "Комиссии ЭК") ? "ec_id" : "vkek_id";
            DataTable dtSec = DatabaseHelper.GetDataTable($"SELECT {secIdCol}, name FROM {secTable}", cmd => cmd.CommandType = CommandType.Text);
            cmbSectionGroup.DataSource = dtSec;
            cmbSectionGroup.DisplayMember = "name";
            cmbSectionGroup.ValueMember = secIdCol;
            LoadActiveOrderComposition();
        }

        private string expectedVersion = "";
        private void LoadCommissionData()
        {
            _isUpdatingSelection = true;
            string sql = _type == "Комиссии ЭК" ? "SELECT * FROM ec_commission WHERE ec_commission_id = @id" : "SELECT * FROM vkek_commission WHERE vkek_commission_id = @id";
            DataTable dt = DatabaseHelper.GetDataTable(sql, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", _commissionId);
            });
            if (dt.Rows.Count > 0)
            {
                expectedVersion = Convert.ToString(dt.ExtendedProperties["Version"]);
                DataRow row = dt.Rows[0];
                cmbMaterial.SelectedValue = row["material_id"];
                cmbCheck.SelectedValue = _type == "Комиссии ЭК" ? row["ec_check_id"] : row["vkek_check_id"];
                cmbSectionGroup.SelectedValue = _type == "Комиссии ЭК" ? row["ec_id"] : row["vkek_id"];
                txtProtocol.Text = row["protocol_number"].ToString();
                if (_type == "Комиссии ВКЭК" && row["act_number"] != DBNull.Value)
                    txtActNumber.Text = row["act_number"].ToString();
                if (row["date"] != DBNull.Value)
                    dtpDate.Value = Convert.ToDateTime(row["date"]);
            }

            _isUpdatingSelection = false;
            LoadActiveOrderComposition();
            string roleSql = _type == "Комиссии ЭК" ? "SELECT ec_role_id AS role_id FROM ec_role_in_commission WHERE ec_commission_id = @id" : "SELECT vkek_role_id AS role_id FROM vkek_role_in_commission WHERE vkek_commission_id = @id";
            DataTable dtRoles = DatabaseHelper.GetDataTable(roleSql, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", _commissionId);
            });
            List<int> roleIds = new List<int>();
            foreach (DataRow r in dtRoles.Rows)
                roleIds.Add(Convert.ToInt32(r["role_id"]));
            for (int i = 0; i < clbComposition.Items.Count; i++)
            {
                var item = (KeyValuePair<int, string>)clbComposition.Items[i];
                if (roleIds.Contains(item.Key))
                {
                    clbComposition.SetItemChecked(i, true);
                }
            }
        }

        private void CmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSelection || cmbMaterial.SelectedValue == null || !(cmbMaterial.SelectedValue is int))
                return;
            _isUpdatingSelection = true;
            string idCheckCol = (_type == "Комиссии ЭК") ? "ec_check_id" : "vkek_check_id";
            int matId = Convert.ToInt32(cmbMaterial.SelectedValue);
            bool found = false;
            foreach (DataRowView item in cmbCheck.Items)
            {
                if (item[idCheckCol] != DBNull.Value && item["material_id"] != DBNull.Value && Convert.ToInt32(item["material_id"]) == matId)
                {
                    cmbCheck.SelectedValue = item[idCheckCol];
                    found = true;
                    break;
                }
            }

            if (!found)
                cmbCheck.SelectedIndex = -1;
            _isUpdatingSelection = false;
        }

        private void CmbCheck_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSelection || cmbCheck.SelectedValue == null || cmbCheck.SelectedValue == DBNull.Value)
                return;
            _isUpdatingSelection = true;
            DataRowView selectedCheck = (DataRowView)cmbCheck.SelectedItem;
            if (selectedCheck["material_id"] != DBNull.Value)
            {
                cmbMaterial.SelectedValue = selectedCheck["material_id"];
            }

            _isUpdatingSelection = false;
        }

        private void LoadActiveOrderComposition()
        {
            if (_isUpdatingSelection)
                return;
            clbComposition.Items.Clear();
            if (cmbSectionGroup.SelectedValue == null)
                return;
            int sectionGroupId = Convert.ToInt32(cmbSectionGroup.SelectedValue);
            DateTime comDate = dtpDate.Value.Date;
            string sql;
            if (_type == "Комиссии ЭК")
            {
                sql = @"SELECT r.ec_role_id AS role_id, CONCAT(p.surname, ' ', p.name, ' ', p.patronymic, ' (', rt.name, ')') AS display 
                        FROM ec_role r
                        JOIN natperson_post np ON r.natperson_post_id = np.natperson_post_id
                        JOIN natural_person p ON np.natperson_id = p.natperson_id
                        JOIN ec_role_types rt ON r.ec_role_type_id = rt.ec_role_type_id
                        WHERE r.ec_id = @p_sec_id AND @p_date BETWEEN r.date_start AND COALESCE(r.date_end, '9999-12-31')";
            }
            else
            {
                sql = @"SELECT r.vkek_role_id AS role_id, CONCAT(p.surname, ' ', p.name, ' ', p.patronymic, ' (', rt.name, ')') AS display 
                        FROM vkek_role r
                        JOIN natperson_post np ON r.natperson_post_id = np.natperson_post_id
                        JOIN natural_person p ON np.natperson_id = p.natperson_id
                        JOIN vkek_role_types rt ON r.vkek_role_type_id = rt.vkek_role_type_id
                        WHERE r.vkek_id = @p_sec_id AND @p_date BETWEEN r.date_start AND COALESCE(r.date_end, '9999-12-31')";
            }

            DataTable dt = DatabaseHelper.GetDataTable(sql, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@p_sec_id", sectionGroupId);
                cmd.Parameters.AddWithValue("@p_date", comDate);
            });
            foreach (DataRow row in dt.Rows)
            {
                clbComposition.Items.Add(new KeyValuePair<int, string>((int)row["role_id"], row["display"].ToString()));
            }

            clbComposition.DisplayMember = "Value";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProtocol.Text))
            {
                MessageBox.Show("Введите номер протокола!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_type == "Комиссии ВКЭК" && string.IsNullOrWhiteSpace(txtActNumber.Text))
            {
                MessageBox.Show("Введите номер акта!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCheck.SelectedValue == null || cmbCheck.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Выберите связанную проверку!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clbComposition.CheckedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного члена комиссии!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppConnection.UseApi)
            {
                int protocol, act = 0;
                if (!int.TryParse(txtProtocol.Text.Trim(), out protocol) || protocol <= 0 || (_type == "Комиссии ВКЭК" && (!int.TryParse(txtActNumber.Text.Trim(), out act) || act <= 0)))
                {
                    MessageBox.Show("Номера протокола и акта должны быть положительными целыми числами.");
                    return;
                }

                ApiClient.PostAsync<SaveResult>("api/business/commissions", new CommissionSave { Id = _commissionId, ExpectedVersion = expectedVersion, Family = _type == "Комиссии ЭК" ? "ec" : "vkek", MaterialId = Convert.ToInt32(cmbMaterial.SelectedValue), CheckId = Convert.ToInt32(cmbCheck.SelectedValue), SectionId = Convert.ToInt32(cmbSectionGroup.SelectedValue), ProtocolNumber = protocol, ActNumber = act, Date = dtpDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), RoleIds = clbComposition.CheckedItems.Cast<KeyValuePair<int, string>>().Select(role => role.Key).ToArray() }).GetAwaiter().GetResult();
                MessageBox.Show("Комиссия и её состав успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            using (var conn = new MySqlConnection(DatabaseHelper.ConnectionString))
            {
                try
                {
                    conn.Open();
                    using (var trans = conn.BeginTransaction())
                    {
                        int activeCommId = _commissionId;
                        if (_commissionId == -1)
                        {
                            string procName = (_type == "Комиссии ЭК") ? "create_ec_commission" : "create_vkek_commission";
                            using (var cmd = new MySqlCommand(procName, conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@p_material_id", cmbMaterial.SelectedValue);
                                if (_type == "Комиссии ЭК")
                                {
                                    cmd.Parameters.AddWithValue("@p_ec_check_id", cmbCheck.SelectedValue);
                                    cmd.Parameters.AddWithValue("@p_ec_section_id", cmbSectionGroup.SelectedValue);
                                }
                                else
                                {
                                    cmd.Parameters.AddWithValue("@p_vkek_check_id", cmbCheck.SelectedValue);
                                    cmd.Parameters.AddWithValue("@p_vkek_group_id", cmbSectionGroup.SelectedValue);
                                    cmd.Parameters.AddWithValue("@p_act_number", txtActNumber.Text.Trim());
                                }

                                cmd.Parameters.AddWithValue("@p_protocol_number", txtProtocol.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_commission_date", dtpDate.Value.Date);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmdId = new MySqlCommand("SELECT LAST_INSERT_ID();", conn, trans))
                            {
                                activeCommId = Convert.ToInt32(cmdId.ExecuteScalar());
                            }
                        }
                        else
                        {
                            string updateProc = (_type == "Комиссии ЭК") ? "update_ec_commission" : "update_vkek_commission";
                            using (var cmd = new MySqlCommand(updateProc, conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@p_commission_id", activeCommId);
                                cmd.Parameters.AddWithValue("@p_material_id", cmbMaterial.SelectedValue);
                                if (_type == "Комиссии ЭК")
                                {
                                    cmd.Parameters.AddWithValue("@p_ec_check_id", cmbCheck.SelectedValue);
                                    cmd.Parameters.AddWithValue("@p_ec_section_id", cmbSectionGroup.SelectedValue);
                                }
                                else
                                {
                                    cmd.Parameters.AddWithValue("@p_vkek_check_id", cmbCheck.SelectedValue);
                                    cmd.Parameters.AddWithValue("@p_vkek_group_id", cmbSectionGroup.SelectedValue);
                                    cmd.Parameters.AddWithValue("@p_act_number", txtActNumber.Text.Trim());
                                }

                                cmd.Parameters.AddWithValue("@p_protocol_number", txtProtocol.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_date", dtpDate.Value.Date);
                                cmd.ExecuteNonQuery();
                            }

                            string clearProc = (_type == "Комиссии ЭК") ? "clear_ec_commission_roles" : "clear_vkek_commission_roles";
                            using (var cmdClear = new MySqlCommand(clearProc, conn, trans))
                            {
                                cmdClear.CommandType = CommandType.StoredProcedure;
                                cmdClear.Parameters.AddWithValue("@p_commission_id", activeCommId);
                                cmdClear.ExecuteNonQuery();
                            }
                        }

                        string roleInCommProc = (_type == "Комиссии ЭК") ? "add_role_to_ec_commission" : "add_role_to_vkek_commission";
                        foreach (KeyValuePair<int, string> checkedItem in clbComposition.CheckedItems)
                        {
                            using (var cmdRole = new MySqlCommand(roleInCommProc, conn, trans))
                            {
                                cmdRole.CommandType = CommandType.StoredProcedure;
                                cmdRole.Parameters.AddWithValue("@commission_id", activeCommId);
                                cmdRole.Parameters.AddWithValue("@role_id", checkedItem.Key);
                                cmdRole.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        MessageBox.Show("Комиссия и её состав успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка транзакции", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSelectAll_Click0(object s, System.EventArgs e)
        {
            for (int i = 0; i < clbComposition.Items.Count; i++)
            {
                clbComposition.SetItemChecked(i, true);
            }
        }

        private void cmbSectionGroup_SelectedIndexChanged1(object s, System.EventArgs e)
        {
            LoadActiveOrderComposition();
        }
    }
}
