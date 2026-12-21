using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;
using ExportControl.Contracts;
using System.Globalization;

namespace ExportControlApp_v1._0
{
    public partial class DirectoriesForm : Form
    {
        // НОВАЯ ПАНЕЛЬ
        // Элементы панелей
        // Элементы для списков продукции
        public DirectoriesForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
        }

        // ------------------ УПРАВЛЕНИЕ СПИСКАМИ ПРОДУКЦИИ (НОВОЕ) ------------------
        private void LoadProductsList()
        {
            lbProducts.Items.Clear();
            txtProductContent.Text = "";
            string sql = "SELECT list_id, list_text, date_start, date_end FROM vkek_control_lists ORDER BY date_start DESC";
            DataTable dt = DatabaseHelper.GetDataTable(sql, cmd => cmd.CommandType = CommandType.Text);
            foreach (DataRow row in dt.Rows)
            {
                DateTime start = Convert.ToDateTime(row["date_start"]);
                string endStr = row["date_end"] != DBNull.Value ? Convert.ToDateTime(row["date_end"]).ToShortDateString() : "по наст. время";
                string displayText = $"С {start.ToShortDateString()} {endStr}";
                lbProducts.Items.Add(new ProductListItem { Id = Convert.ToInt32(row["list_id"]), StartDate = start, EndDate = row["date_end"], Content = row["list_text"].ToString(), DisplayText = displayText });
            }

            lbProducts.DisplayMember = "DisplayText";
            if (lbProducts.Items.Count > 0)
                lbProducts.SelectedIndex = 0;
        }

        private void LbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbProducts.SelectedItem == null)
                return;
            var item = (ProductListItem)lbProducts.SelectedItem;
            txtProductContent.Text = item.Content;
        }

        private void BtnSaveProduct_Click(object sender, EventArgs e)
        {
            if (lbProducts.SelectedItem == null)
                return;
            var item = (ProductListItem)lbProducts.SelectedItem;
            bool success = DatabaseHelper.ExecuteUpdate("UPDATE vkek_control_lists SET list_text = @txt WHERE list_id = @id AND COALESCE(list_text,'') = @expected_text", cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@txt", txtProductContent.Text);
                cmd.Parameters.AddWithValue("@id", item.Id);
                cmd.Parameters.AddWithValue("@expected_text", item.Content);
            });
            if (success)
            {
                MessageBox.Show("Текст списка успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                item.Content = txtProductContent.Text;
            }
        }

        private void BtnCreateProduct_Click(object sender, EventArgs e)
        {
            using (var form = new AddControlListForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadProductsList();
            }
        }

        private class ProductListItem
        {
            public int Id { get; set; }
            public DateTime StartDate { get; set; }
            public object EndDate { get; set; }
            public string Content { get; set; }
            public string DisplayText { get; set; }
        }

        // ---------------------------------------------------------------------------
        private void CmbTypeSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSectionGroupData();
        }

        private void CmbSectionGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSectionGroup.SelectedValue != null && int.TryParse(cmbSectionGroup.SelectedValue.ToString(), out _))
            {
                LoadOrdersList();
            }
        }

        private void LbOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrderMembers();
        }

        private void LoadSectionGroupData()
        {
            string isEc = cmbTypeSelector.SelectedItem.ToString();
            string table = (isEc == "ЭК") ? "ec_sections" : "vkek_groups";
            string idCol = (isEc == "ЭК") ? "ec_id" : "vkek_id";
            DataTable dt = DatabaseHelper.GetDataTable($"SELECT {idCol}, name FROM {table}", cmd => cmd.CommandType = CommandType.Text);
            cmbSectionGroup.SelectedIndexChanged -= CmbSectionGroup_SelectedIndexChanged;
            cmbSectionGroup.DataSource = dt;
            cmbSectionGroup.DisplayMember = "name";
            cmbSectionGroup.ValueMember = idCol;
            cmbSectionGroup.SelectedIndexChanged += CmbSectionGroup_SelectedIndexChanged;
            LoadOrdersList();
        }

        private void LoadOrdersList()
        {
            lbOrders.Items.Clear();
            dgvMembers.DataSource = null;
            if (cmbSectionGroup.SelectedValue == null || !int.TryParse(cmbSectionGroup.SelectedValue.ToString(), out int secId))
                return;
            string isEc = cmbTypeSelector.SelectedItem.ToString();
            string table = (isEc == "ЭК") ? "ec_role" : "vkek_role";
            string idCol = (isEc == "ЭК") ? "ec_id" : "vkek_id";
            string sql = $@"SELECT DISTINCT date_start, date_end 
                            FROM {table} 
                            WHERE {idCol} = @p_id 
                            ORDER BY date_start DESC";
            DataTable dt = DatabaseHelper.GetDataTable(sql, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@p_id", secId);
            });
            foreach (DataRow row in dt.Rows)
            {
                DateTime start = Convert.ToDateTime(row["date_start"]);
                string endStr = row["date_end"] != DBNull.Value ? Convert.ToDateTime(row["date_end"]).ToShortDateString() : "по наст. время";
                string displayText = $"Приказ (с {start.ToShortDateString()} {endStr})";
                lbOrders.Items.Add(new OrderPeriodItem { StartDate = start, EndDate = row["date_end"], DisplayText = displayText });
            }

            lbOrders.DisplayMember = "DisplayText";
            if (lbOrders.Items.Count > 0)
                lbOrders.SelectedIndex = 0;
            btnAddRole.Enabled = lbOrders.Items.Count > 0;
        }

        private void LoadOrderMembers()
        {
            dgvMembers.DataSource = null;
            if (lbOrders.SelectedItem == null || cmbSectionGroup.SelectedValue == null || !int.TryParse(cmbSectionGroup.SelectedValue.ToString(), out int secId))
                return;
            var period = (OrderPeriodItem)lbOrders.SelectedItem;
            string isEc = cmbTypeSelector.SelectedItem.ToString();
            string sql;
            if (isEc == "ЭК")
            {
                sql = @"SELECT r.ec_role_id AS `ID Роли`, p.surname AS `Фамилия`, p.name AS `Имя`, p.patronymic AS `Отчество`, rt.name AS `Роль`
                        FROM ec_role r
                        JOIN natperson_post np ON r.natperson_post_id = np.natperson_post_id
                        JOIN natural_person p ON np.natperson_id = p.natperson_id
                        JOIN ec_role_types rt ON r.ec_role_type_id = rt.ec_role_type_id
                        WHERE r.ec_id = @p_sec_id AND r.date_start = @p_start AND r.date_end <=> @p_end";
            }
            else
            {
                sql = @"SELECT r.vkek_role_id AS `ID Роли`, p.surname AS `Фамилия`, p.name AS `Имя`, p.patronymic AS `Отчество`, rt.name AS `Роль`
                        FROM vkek_role r
                        JOIN natperson_post np ON r.natperson_post_id = np.natperson_post_id
                        JOIN natural_person p ON np.natperson_id = p.natperson_id
                        JOIN vkek_role_types rt ON r.vkek_role_type_id = rt.vkek_role_type_id
                        WHERE r.vkek_id = @p_sec_id AND r.date_start = @p_start AND r.date_end <=> @p_end";
            }

            DataTable dt = DatabaseHelper.GetDataTable(sql, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@p_sec_id", secId);
                cmd.Parameters.AddWithValue("@p_start", period.StartDate);
                cmd.Parameters.AddWithValue("@p_end", period.EndDate ?? DBNull.Value);
            });
            dgvMembers.DataSource = dt;
        }

        private void BtnAddRole_Click(object sender, EventArgs e)
        {
            if (lbOrders.SelectedItem == null || cmbSectionGroup.SelectedValue == null)
                return;
            var period = (OrderPeriodItem)lbOrders.SelectedItem;
            int secId = Convert.ToInt32(cmbSectionGroup.SelectedValue);
            string isEc = cmbTypeSelector.SelectedItem.ToString();
            using (var form = new AddRoleForm(isEc, secId, period.StartDate, period.EndDate))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadOrdersList();
            }
        }

        private void BtnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbSectionGroup.SelectedValue == null)
                return;
            int secId = Convert.ToInt32(cmbSectionGroup.SelectedValue);
            string isEc = cmbTypeSelector.SelectedItem.ToString();
            using (var form = new AddRoleForm(isEc, secId, null, null))
            {
                form.Text = "Создать новый приказ (добавить первого человека)";
                if (form.ShowDialog() == DialogResult.OK)
                    LoadOrdersList();
            }
        }

        private class OrderPeriodItem
        {
            public DateTime StartDate { get; set; }
            public object EndDate { get; set; }
            public string DisplayText { get; set; }
        }

        private void btnCommissionsCategory_Click0(object s, System.EventArgs e)
        {
            panelCategories.Visible = false;
            panelCommissions.Visible = true;
            LoadSectionGroupData();
        }

        private void btnProductsCategory_Click1(object s, System.EventArgs e)
        {
            panelCategories.Visible = false;
            panelProducts.Visible = true;
            LoadProductsList();
        }

        private void btnBackCommissions_Click2(object s, System.EventArgs e)
        {
            panelCommissions.Visible = false;
            panelCategories.Visible = true;
        }

        private void btnBackProducts_Click3(object s, System.EventArgs e)
        {
            panelProducts.Visible = false;
            panelCategories.Visible = true;
        }
    }
}
