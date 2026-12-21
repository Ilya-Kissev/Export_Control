using System;
using System.Collections.Generic;
using MySqlConnector;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace ExportControlApp_v1._0
{
    public partial class MainForm : Form
    {
        private BindingSource bindingSource;
        private string currentSection = "";
        public MainForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            UpdateConnectionTitle();
            bindingSource = new BindingSource();
            ApplyPermissions();
        }

        private void UpdateConnectionTitle()
        {
            if (AppConnection.UseApi)
            {
                Text = "Система экспортного контроля — " + ApiClient.CurrentUser.DisplayName + " (" + ApiClient.ServerAddress + ")";
                return;
            }

            var settings = new MySqlConnectionStringBuilder(DatabaseHelper.ConnectionString);
            Text = $"Система экспортного контроля — {settings.Database} ({settings.Server}:{settings.Port})";
        }

        private async void UsersMenu_Click(object sender, EventArgs e)
        {
            using (var form = new UsersForm())
            {
                form.ShowDialog(this);
                if (form.ReLoginRequired)
                    await ChangeUserAsync();
            }
        }

        private void treeViewNav_AfterSelect(object sender, TreeViewEventArgs e)
        {
            currentSection = e.Node.Text;
            bindingSource.Filter = string.Empty;
            RefreshCurrentSection();
        }

        private void RefreshCurrentSection()
        {
            if (AppConnection.UseApi)
                ApiClient.RefreshProfileAsync().GetAwaiter().GetResult();
            ApplyPermissions();
            if (AppConnection.UseApi && !ApiClient.HasPermission(SectionPermission() + ".view"))
            {
                bindingSource.DataSource = null;
                return;
            }

            switch (currentSection)
            {
                case "Все материалы":
                    LoadMaterials();
                    break;
                case "Проверки ЭК":
                    LoadECChecks();
                    break;
                case "Проверки ВКЭК":
                    LoadVKEKChecks();
                    break;
                case "Комиссии ЭК":
                    GetEcCommissions();
                    break;
                case "Комиссии ВКЭК":
                    GetVkekCommissions();
                    break;
                case "Полная инфа ЭК":
                    LoadFullInfoEC();
                    break;
            }
        }

        private string SectionPermission()
        {
            return currentSection.Contains("ВКЭК") ? "vkek" : currentSection.Contains("ЭК") ? "ec" : "materials";
        }

        private void ApplyPermissions()
        {
            if (!AppConnection.UseApi)
                return;
            toolStripButton1.Enabled = toolStripButton2.Enabled = ApiClient.HasPermission(SectionPermission() + ".edit");
            toolStripButton3.Enabled = ApiClient.HasPermission(SectionPermission() + ".delete");
            справочникиToolStripMenuItem.Enabled = ApiClient.HasPermission("directories.view");
            создатьДокументыToolStripMenuItem.Enabled = ApiClient.HasPermission("documents.generate");
            if (usersMenu != null)
                usersMenu.Visible = ApiClient.HasPermission("users.manage");
        }

        private void LoadMaterials()
        {
            DataTable dt = DatabaseHelper.GetDataTable("get_materials_combined_search", cmd =>
            {
                cmd.Parameters.AddWithValue("@p_material_ids", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_type_ids", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_author_ids", DBNull.Value);
            });
            BindData(dt);
            if (dataGridViewMain.Columns.Contains("Ссылка"))
                dataGridViewMain.Columns["Ссылка"].Visible = false;
            MakeColumnLink("Название");
            var names = new Dictionary<string, string>
            {
                {
                    "material_id",
                    "ID материала"
                },
                {
                    "heading",
                    "Название материала"
                },
                {
                    "date_receipt",
                    "Дата поступления"
                },
                {
                    "act_number",
                    "Номер акта"
                },
                {
                    "ec_check_id",
                    "ID проверки ЭК"
                },
                {
                    "result",
                    "Результат"
                },
                {
                    "date_start",
                    "Дата начала"
                },
                {
                    "date_end",
                    "Дата завершения"
                },
                {
                    "ec_commission_id",
                    "ID комиссии ЭК"
                },
                {
                    "ec_id",
                    "ID секции ЭК"
                },
                {
                    "protocol_number",
                    "Номер протокола"
                },
                {
                    "date",
                    "Дата комиссии"
                },
            };
            UiHelper.ApplyDisplayNames(dataGridViewMain, names);
        }

        private void BindData(DataTable dt)
        {
            bindingSource.DataSource = dt;
            dataGridViewMain.DataSource = bindingSource;
        }

        private void MakeColumnLink(string columnName)
        {
            if (dataGridViewMain.Columns.Contains(columnName) && !(dataGridViewMain.Columns[columnName] is DataGridViewLinkColumn))
            {
                var oldColumn = dataGridViewMain.Columns[columnName];
                var linkColumn = new DataGridViewLinkColumn
                {
                    Name = oldColumn.Name,
                    DataPropertyName = oldColumn.DataPropertyName,
                    HeaderText = oldColumn.HeaderText,
                    SortMode = DataGridViewColumnSortMode.Automatic,
                    ActiveLinkColor = Color.Blue,
                    VisitedLinkColor = Color.Purple
                };
                int index = oldColumn.Index;
                dataGridViewMain.Columns.RemoveAt(index);
                dataGridViewMain.Columns.Insert(index, linkColumn);
            }
        }

        private void DataGridViewMain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridViewMain.Columns[e.ColumnIndex] is DataGridViewLinkColumn)
            {
                string columnName = dataGridViewMain.Columns[e.ColumnIndex].Name;
                if (columnName == "ПросмотрСостава")
                {
                    if (currentSection == "Комиссии ЭК")
                    {
                        int commId = Convert.ToInt32(dataGridViewMain.Rows[e.RowIndex].Cells["ec_commission_id"].Value);
                        DateTime comDate = Convert.ToDateTime(dataGridViewMain.Rows[e.RowIndex].Cells["date"].Value);
                        ShowCommissionComposition(commId, comDate);
                    }
                    else if (currentSection == "Комиссии ВКЭК")
                    {
                        int commId = Convert.ToInt32(dataGridViewMain.Rows[e.RowIndex].Cells["vkek_commission_id"].Value);
                        DateTime comDate = Convert.ToDateTime(dataGridViewMain.Rows[e.RowIndex].Cells["date"].Value);
                        ShowCommissionComposition(commId, comDate);
                    }
                }
                else if (columnName == "СвязанныеПроверки")
                {
                    int matId = Convert.ToInt32(dataGridViewMain.Rows[e.RowIndex].Cells["material_id"].Value);
                    ShowRelatedInfoForm(matId, "ПроверкиЭК");
                }
                else if (columnName == "СвязанныеКомиссии")
                {
                    int matId = Convert.ToInt32(dataGridViewMain.Rows[e.RowIndex].Cells["material_id"].Value);
                    ShowRelatedInfoForm(matId, "КомиссииЭК");
                }
            }
        }

        private void ToolStripButtonAdd_Click(object sender, EventArgs e)
        {
            if (currentSection == "Все материалы")
            {
                using (var form = new MaterialEditForm())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        RefreshCurrentSection();
                }
            }
            else if (currentSection == "Проверки ЭК" || currentSection == "Проверки ВКЭК")
            {
                if (new CheckEditForm(currentSection).ShowDialog() == DialogResult.OK)
                    RefreshCurrentSection();
            }
            else if (currentSection == "Комиссии ЭК" || currentSection == "Комиссии ВКЭК")
            {
                using (var form = new CommissionEditForm(currentSection))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        RefreshCurrentSection();
                }
            }
        }

        private void ToolStripButtonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewMain.SelectedRows.Count == 0)
                return;
            if (currentSection == "Все материалы")
            {
                int id = Convert.ToInt32(dataGridViewMain.SelectedRows[0].Cells["material_id"].Value);
                using (var form = new MaterialEditForm(id))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        RefreshCurrentSection();
                }
            }
            else if (currentSection == "Проверки ЭК" || currentSection == "Проверки ВКЭК")
            {
                string idColumnName = (currentSection == "Проверки ЭК") ? "ec_check_id" : "vkek_check_id";
                int check_id = GetSelectedId(idColumnName);
                if (check_id != -1)
                {
                    using (var form = new CheckEditForm(currentSection, check_id))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                            RefreshCurrentSection();
                    }
                }
            }
            else if (currentSection == "Комиссии ЭК" || currentSection == "Комиссии ВКЭК")
            {
                string idColumnName = (currentSection == "Комиссии ЭК") ? "ec_commission_id" : "vkek_commission_id";
                int comm_id = GetSelectedId(idColumnName);
                if (comm_id != -1)
                {
                    using (var form = new CommissionEditForm(currentSection, comm_id))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                            RefreshCurrentSection();
                    }
                }
            }
        }

        private void ToolStripButtonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewMain.SelectedRows.Count == 0)
                return;
            if (currentSection == "Все материалы")
            {
                int id = Convert.ToInt32(dataGridViewMain.SelectedRows[0].Cells["material_id"].Value);
                if (MessageBox.Show("Удалить выбранный материал?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool success = DatabaseHelper.ExecuteUpdate("delete_material", cmd => cmd.Parameters.AddWithValue("@a", id));
                    if (success)
                        RefreshCurrentSection();
                }
            }
            else if (currentSection == "Проверки ЭК" || currentSection == "Проверки ВКЭК")
            {
                string idColumnName = (currentSection == "Проверки ЭК") ? "ec_check_id" : "vkek_check_id";
                int id = GetSelectedId(idColumnName);
                if (id != -1 && MessageBox.Show("Удалить запись о проверке?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string proc = currentSection == "Проверки ЭК" ? "delete_ec_check" : "delete_vkek_check";
                    if (DatabaseHelper.ExecuteUpdate(proc, cmd => cmd.Parameters.AddWithValue("@p_check_id", id)))
                        RefreshCurrentSection();
                }
            }
            else if (currentSection == "Комиссии ЭК" || currentSection == "Комиссии ВКЭК")
            {
                string idColumnName = (currentSection == "Комиссии ЭК") ? "ec_commission_id" : "vkek_commission_id";
                int comm_id = GetSelectedId(idColumnName);
                if (comm_id != -1 && MessageBox.Show("Удалить выбранную комиссию? Данные о её составе также будут стерты.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string proc = currentSection == "Комиссии ЭК" ? "delete_ec_commission" : "delete_vkek_commission";
                    if (DatabaseHelper.ExecuteUpdate(proc, cmd => cmd.Parameters.AddWithValue("@p_id", comm_id)))
                    {
                        RefreshCurrentSection();
                    }
                }
            }
        }

        private void СправочникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new DirectoriesForm())
            {
                form.ShowDialog();
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (bindingSource.DataSource == null)
                return;
            using (FilterForm filterForm = new FilterForm((DataTable)bindingSource.DataSource))
            {
                if (filterForm.ShowDialog() == DialogResult.OK)
                    bindingSource.Filter = filterForm.ResultFilterString;
            }
        }

        private void LoadECChecks()
        {
            DataTable dt = DatabaseHelper.GetDataTable("get_ec_checks_combined", cmd =>
            {
                cmd.Parameters.AddWithValue("@p_check_id", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_result", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_date_start", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_date_end", DBNull.Value);
            });
            BindData(dt);
        }

        private void LoadVKEKChecks()
        {
            DataTable dt = DatabaseHelper.GetDataTable("get_vkek_checks_combined", cmd =>
            {
                cmd.Parameters.AddWithValue("@p_check_id", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_result", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_date_start", DBNull.Value);
                cmd.Parameters.AddWithValue("@p_date_end", DBNull.Value);
            });
            BindData(dt);
            MakeColumnLink("Название");
            var names = new Dictionary<string, string>
            {
                {
                    "vkek_check_id",
                    "ID проверки ВКЭК"
                },
            };
            UiHelper.ApplyDisplayNames(dataGridViewMain, names);
        }

        private void GetEcCommissions()
        {
            DataTable dt = DatabaseHelper.GetDataTable("get_commissions_for_ec_section1", cmd =>
            {
                cmd.Parameters.AddWithValue("@a_ec_id", DBNull.Value);
            });
            BindData(dt);
        }

        private void GetVkekCommissions()
        {
            DataTable dt = DatabaseHelper.GetDataTable("get_commissions_for_vkek_group1", cmd =>
            {
                cmd.Parameters.AddWithValue("@a_vkek_id", DBNull.Value);
            });
            BindData(dt);
            if (dataGridViewMain.Columns.Contains("act_number"))
            {
                dataGridViewMain.Columns["act_number"].HeaderText = "Номер акта";
                dataGridViewMain.Columns["act_number"].Visible = true;
                dataGridViewMain.Columns["act_number"].DisplayIndex = 3;
            }
        }

        private void LoadFullInfoEC()
        {
            DataTable dt = DatabaseHelper.GetDataTable("get_full_info_for_ec");
            BindData(dt);
        }

        private void DataGridViewMain_CellContextMenuStripNeeded(object sender, DataGridViewCellContextMenuStripNeededEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            dataGridViewMain.CurrentCell = dataGridViewMain.Rows[e.RowIndex].Cells[e.ColumnIndex];
            dataGridViewMain.ClearSelection();
            dataGridViewMain.Rows[e.RowIndex].Selected = true;
            e.ContextMenuStrip = currentSection == "Все материалы" ? materialsContextMenu : currentSection == "Комиссии ЭК" ? ecCommissionContextMenu : currentSection == "Комиссии ВКЭК" ? vkekCommissionContextMenu : null;
        }

        private void ViewEcChecksMenu_Click(object sender, EventArgs e)
        {
            ShowRelatedInfoForm(GetSelectedId("material_id"), "ПроверкиЭК");
        }

        private void ViewEcCommissionsMenu_Click(object sender, EventArgs e)
        {
            ShowRelatedInfoForm(GetSelectedId("material_id"), "КомиссииЭК");
        }

        private void ViewVkekChecksMenu_Click(object sender, EventArgs e)
        {
            ShowRelatedInfoForm(GetSelectedId("material_id"), "ПроверкиВКЭК");
        }

        private void ViewVkekCommissionsMenu_Click(object sender, EventArgs e)
        {
            ShowRelatedInfoForm(GetSelectedId("material_id"), "КомиссииВКЭК");
        }

        private void ViewEcCompositionMenu_Click(object sender, EventArgs e)
        {
            ShowCommissionComposition(GetSelectedId("ec_commission_id"), Convert.ToDateTime(dataGridViewMain.SelectedRows[0].Cells["date"].Value));
        }

        private void ViewVkekCompositionMenu_Click(object sender, EventArgs e)
        {
            ShowCommissionComposition(GetSelectedId("vkek_commission_id"), Convert.ToDateTime(dataGridViewMain.SelectedRows[0].Cells["date"].Value));
        }

        private int GetSelectedId(string columnName)
        {
            if (dataGridViewMain.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dataGridViewMain.SelectedRows[0].Cells[columnName].Value);
            }

            return -1;
        }

        private void ShowRelatedInfoForm(int id, string type)
        {
            DataTable resultData = null;
            if (type == "ПроверкиЭК")
            {
                resultData = DatabaseHelper.GetDataTable("get_ec_checks_by_material", cmd => cmd.Parameters.AddWithValue("@p_material_id", id));
            }
            else if (type == "КомиссииЭК")
            {
                resultData = DatabaseHelper.GetDataTable("get_ec_commissions_by_material", cmd => cmd.Parameters.AddWithValue("@p_material_id", id));
            }
            else if (type == "ПроверкиВКЭК")
            {
                resultData = DatabaseHelper.GetDataTable("get_vkek_checks_by_material", cmd => cmd.Parameters.AddWithValue("@p_material_id", id));
            }
            else if (type == "КомиссииВКЭК")
            {
                resultData = DatabaseHelper.GetDataTable("get_vkek_commissions_by_material", cmd => cmd.Parameters.AddWithValue("@p_material_id", id));
            }

            if (resultData != null)
            {
                new RelatedDataForm(resultData, $"Связанные данные: {type}").ShowDialog();
            }
        }

        private void ShowCommissionComposition(int commissionId, DateTime date)
        {
            if (currentSection == "Комиссии ЭК")
            {
                DataTable dt = DatabaseHelper.GetDataTable("get_ec_composition_by_date", cmd =>
                {
                    cmd.Parameters.AddWithValue("@p_commission_id", commissionId);
                });
                new RelatedDataForm(dt, $"Состав комиссии №{commissionId} на {date.ToShortDateString()}").ShowDialog();
            }
            else if (currentSection == "Комиссии ВКЭК")
            {
                DataTable dt = DatabaseHelper.GetDataTable("get_vkek_composition_by_date", cmd =>
                {
                    cmd.Parameters.AddWithValue("@p_commission_id", commissionId);
                });
                new RelatedDataForm(dt, $"Состав комиссии №{commissionId} на {date.ToShortDateString()}").ShowDialog();
            }
        }

        private void создатьДокументыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var docForm = new GenerateDocsForm())
            {
                docForm.ShowDialog();
            }
        }

        private async void НастройкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm())
            {
                var result = settingsForm.ShowDialog();
                if (result == DialogResult.Abort)
                    await ChangeUserAsync();
            }
        }

        private async Task ChangeUserAsync()
        {
            Hide();
            bindingSource.DataSource = null;
            if (AppConnection.UseApi)
            {
                try
                {
                    await ApiClient.LogoutAsync();
                }
                catch (ApiException)
                {
                }
            }

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    UpdateConnectionTitle();
                    Show();
                    RefreshCurrentSection();
                }
                else
                    Close();
            }
        }
    }
}
