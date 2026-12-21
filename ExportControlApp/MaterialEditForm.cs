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
    public partial class MaterialEditForm : Form
    {
        // --- НОВЫЕ КОНТРОЛЫ ---
        // ----------------------
        private int _materialId;
        private string expectedVersion = "";
        public MaterialEditForm() : this(-1)
        {
        }

        public MaterialEditForm(int materialId)
        {
            _materialId = materialId;
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            dtpReceipt.Value = DateTime.Today;
            dtpOfficial.Value = DateTime.Today;
            Text = _materialId == -1 ? "Добавление материала" : "Редактирование материала";
            LoadInitialData();
            if (_materialId != -1)
                LoadMaterialData();
        }

        private void LoadInitialData()
        {
            DataTable dtTypes = DatabaseHelper.GetDataTable("SELECT material_type_id, type_name FROM material_types", cmd => cmd.CommandType = CommandType.Text);
            cmbType.DataSource = dtTypes;
            cmbType.DisplayMember = "type_name";
            cmbType.ValueMember = "material_type_id";
            DataTable dtAuthors = DatabaseHelper.GetDataTable("SELECT a.author_id, CONCAT(np.surname, ' ', np.name, ' ', COALESCE(np.patronymic, '')) as display " + "FROM author a JOIN natural_person np ON a.natperson_id = np.natperson_id", cmd => cmd.CommandType = CommandType.Text);
            foreach (DataRow row in dtAuthors.Rows)
            {
                clbAuthors.Items.Add(new KeyValuePair<int, string>((int)row["author_id"], row["display"].ToString()));
            }

            clbAuthors.DisplayMember = "Value";
            clbAuthors.ValueMember = "Key";
        }

        private void LoadMaterialData()
        {
            DataTable dt = DatabaseHelper.GetDataTable("SELECT * FROM materials WHERE material_id = @id", cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", _materialId);
            });
            if (dt.Rows.Count > 0)
            {
                expectedVersion = Convert.ToString(dt.ExtendedProperties["Version"]);
                DataRow row = dt.Rows[0];
                cmbType.SelectedValue = row["material_type_id"];
                txtHeading.Text = row["heading"].ToString();
                txtLink.Text = row["link"].ToString();
                txtAdditionalAuthors.Text = row["additional_authors"].ToString();
                if (row["date_receipt"] != DBNull.Value)
                    dtpReceipt.Value = Convert.ToDateTime(row["date_receipt"]);
                if (row["date_official"] != DBNull.Value)
                    dtpOfficial.Value = Convert.ToDateTime(row["date_official"]);
                // --- ЗАГРУЗКА НОВЫХ ПОЛЕЙ ---
                if (row.Table.Columns.Contains("field") && row["field"] != DBNull.Value)
                    txtField.Text = row["field"].ToString();
                if (row.Table.Columns.Contains("jname") && row["jname"] != DBNull.Value)
                    txtJName.Text = row["jname"].ToString();
                if (row.Table.Columns.Contains("pages") && row["pages"] != DBNull.Value)
                    nudPages.Value = Convert.ToInt32(row["pages"]);
                if (row.Table.Columns.Contains("fig") && row["fig"] != DBNull.Value)
                    nudFig.Value = Convert.ToInt32(row["fig"]);
            // -----------------------------
            }

            DataTable dtAuth = DatabaseHelper.GetDataTable("SELECT author_id FROM author_material WHERE material_id = @id", cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", _materialId);
            });
            List<int> authIds = new List<int>();
            foreach (DataRow r in dtAuth.Rows)
                authIds.Add(Convert.ToInt32(r["author_id"]));
            for (int i = 0; i < clbAuthors.Items.Count; i++)
            {
                var item = (KeyValuePair<int, string>)clbAuthors.Items[i];
                if (authIds.Contains(item.Key))
                {
                    clbAuthors.SetItemChecked(i, true);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHeading.Text))
            {
                MessageBox.Show("Поле 'Название' не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppConnection.UseApi)
            {
                ApiClient.PostAsync<SaveResult>("api/business/materials", new MaterialSave { Id = _materialId, ExpectedVersion = expectedVersion, TypeId = Convert.ToInt32(cmbType.SelectedValue), Heading = txtHeading.Text.Trim(), Link = txtLink.Text.Trim(), AdditionalAuthors = txtAdditionalAuthors.Text.Trim(), DateReceipt = dtpReceipt.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), DateOfficial = dtpOfficial.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Field = txtField.Text.Trim(), Jname = txtJName.Text.Trim(), Pages = (int)nudPages.Value, Fig = (int)nudFig.Value, AuthorIds = clbAuthors.CheckedItems.Cast<KeyValuePair<int, string>>().Select(author => author.Key).ToArray() }).GetAwaiter().GetResult();
                MessageBox.Show("Материал успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        int activeMatId = _materialId;
                        if (_materialId == -1)
                        {
                            using (var cmd = new MySqlCommand("add_material1", conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@p_type_id", cmbType.SelectedValue);
                                cmd.Parameters.AddWithValue("@p_heading", txtHeading.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_link", string.IsNullOrWhiteSpace(txtLink.Text) ? (object)DBNull.Value : txtLink.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_date_receipt", dtpReceipt.Value.Date);
                                cmd.Parameters.AddWithValue("@p_date_official", dtpOfficial.Value.Date);
                                cmd.Parameters.AddWithValue("@p_additional_authors", string.IsNullOrWhiteSpace(txtAdditionalAuthors.Text) ? (object)DBNull.Value : txtAdditionalAuthors.Text.Trim());
                                // --- ПЕРЕДАЧА НОВЫХ ПОЛЕЙ ---
                                cmd.Parameters.AddWithValue("@p_field", string.IsNullOrWhiteSpace(txtField.Text) ? (object)DBNull.Value : txtField.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_jname", string.IsNullOrWhiteSpace(txtJName.Text) ? (object)DBNull.Value : txtJName.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_pages", nudPages.Value);
                                cmd.Parameters.AddWithValue("@p_fig", nudFig.Value);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmdId = new MySqlCommand("SELECT LAST_INSERT_ID();", conn, trans))
                            {
                                activeMatId = Convert.ToInt32(cmdId.ExecuteScalar());
                            }
                        }
                        else
                        {
                            using (var cmd = new MySqlCommand("update_material", conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@p_material_id", activeMatId);
                                cmd.Parameters.AddWithValue("@p_type_id", cmbType.SelectedValue);
                                cmd.Parameters.AddWithValue("@p_heading", txtHeading.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_link", string.IsNullOrWhiteSpace(txtLink.Text) ? (object)DBNull.Value : txtLink.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_date_receipt", dtpReceipt.Value.Date);
                                cmd.Parameters.AddWithValue("@p_date_official", dtpOfficial.Value.Date);
                                cmd.Parameters.AddWithValue("@p_additional_authors", string.IsNullOrWhiteSpace(txtAdditionalAuthors.Text) ? (object)DBNull.Value : txtAdditionalAuthors.Text.Trim());
                                // --- ПЕРЕДАЧА НОВЫХ ПОЛЕЙ ---
                                cmd.Parameters.AddWithValue("@p_field", string.IsNullOrWhiteSpace(txtField.Text) ? (object)DBNull.Value : txtField.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_jname", string.IsNullOrWhiteSpace(txtJName.Text) ? (object)DBNull.Value : txtJName.Text.Trim());
                                cmd.Parameters.AddWithValue("@p_pages", nudPages.Value);
                                cmd.Parameters.AddWithValue("@p_fig", nudFig.Value);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmdClear = new MySqlCommand("clear_material_authors", conn, trans))
                            {
                                cmdClear.CommandType = CommandType.StoredProcedure;
                                cmdClear.Parameters.AddWithValue("@p_material_id", activeMatId);
                                cmdClear.ExecuteNonQuery();
                            }
                        }

                        foreach (KeyValuePair<int, string> author in clbAuthors.CheckedItems)
                        {
                            using (var cmdAuth = new MySqlCommand("add_material_author", conn, trans))
                            {
                                cmdAuth.CommandType = CommandType.StoredProcedure;
                                cmdAuth.Parameters.AddWithValue("@p_material_id", activeMatId);
                                cmdAuth.Parameters.AddWithValue("@p_author_id", author.Key);
                                cmdAuth.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        MessageBox.Show("Материал успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
