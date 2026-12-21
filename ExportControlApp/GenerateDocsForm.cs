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
    public partial class GenerateDocsForm : Form
    {
        public GenerateDocsForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            string defaultPath = Properties.Settings.Default.DefaultExportPath;
            txtOutputDir.Text = !string.IsNullOrEmpty(defaultPath) && Directory.Exists(defaultPath) ? defaultPath : Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            for (int i = 0; i < clbDocs.Items.Count; i++)
                clbDocs.SetItemChecked(i, true);
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            DataTable dt = DatabaseHelper.GetDataTable("SELECT material_id, CONCAT('[ID: ', material_id, '] ', heading) as display FROM materials", cmd => cmd.CommandType = CommandType.Text);
            cmbMaterial.DataSource = dt;
            cmbMaterial.DisplayMember = "display";
            cmbMaterial.ValueMember = "material_id";
        }

        private void ProcessDocuments(bool printOut)
        {
            if (cmbMaterial.SelectedValue == null)
                return;
            int materialId = Convert.ToInt32(cmbMaterial.SelectedValue);
            string outputDir = txtOutputDir.Text.Trim();
            if (!Directory.Exists(outputDir))
            {
                MessageBox.Show("Указанная директория не существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string matSql = @"
                SELECT m.heading, m.additional_authors,
                (SELECT GROUP_CONCAT(CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) SEPARATOR ', ')
                 FROM author_material am
                 JOIN author a ON am.author_id = a.author_id
                 JOIN natural_person np ON a.natperson_id = np.natperson_id
                 WHERE am.material_id = m.material_id) as sys_authors
                FROM materials m WHERE material_id = @id";
            DataTable dtMat = DatabaseHelper.GetDataTable(matSql, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", materialId);
            });
            if (dtMat.Rows.Count == 0)
                return;
            DataRow matRow = dtMat.Rows[0];
            string paperTitle = matRow["heading"].ToString();
            string sysAuthors = matRow["sys_authors"].ToString();
            string addAuthors = matRow["additional_authors"].ToString();
            string allAuthors = string.Join(", ", new[] { sysAuthors, addAuthors }.Where(s => !string.IsNullOrWhiteSpace(s)));
            Word.Application wordApp = null;
            try
            {
                wordApp = new Word.Application
                {
                    Visible = false
                };
                if (clbDocs.CheckedItems.Contains("Заключение"))
                    GenerateConclusion(wordApp, materialId, outputDir, printOut);
                if (clbDocs.CheckedItems.Contains("Акт"))
                    GenerateAct(wordApp, materialId, outputDir, printOut);
                if (clbDocs.CheckedItems.Contains("Протокол ЭК"))
                    GenerateProtocol(wordApp, "ЭК", materialId, paperTitle, allAuthors, outputDir, printOut);
                if (clbDocs.CheckedItems.Contains("Протокол ВКЭК"))
                    GenerateProtocol(wordApp, "ВКЭК", materialId, paperTitle, allAuthors, outputDir, printOut);
                MessageBox.Show("Документы успешно сформированы" + (printOut ? " и отправлены на печать!" : "!"), "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при работе с Word: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (wordApp != null)
                {
                    wordApp.Quit(Word.WdSaveOptions.wdDoNotSaveChanges);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
                }
            }
        }

        private void GenerateAct(Word.Application wordApp, int materialId, string outputDir, bool printOut)
        {
            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "akt.docx");
            if (!File.Exists(templatePath))
            {
                MessageBox.Show("Шаблон akt.docx не найден в папке с программой!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string prorectorFio = "", prorectorJobTitle = "", statusProrector = "";
            string sqlProrector = @"SELECT CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) as fio,
                                           p.post_name, p.division 
                            FROM natural_person np
                            JOIN natperson_post npp ON np.natperson_id = npp.natperson_id
                            JOIN post p ON npp.post_id = p.post_id
                            WHERE p.post_id = 6 OR p.post_name = 'Проректор' LIMIT 1";
            DataTable dtPr = DatabaseHelper.GetDataTable(sqlProrector, cmd => cmd.CommandType = CommandType.Text);
            if (dtPr.Rows.Count > 0)
            {
                prorectorFio = dtPr.Rows[0]["fio"].ToString();
                prorectorJobTitle = $"{dtPr.Rows[0]["post_name"]} {dtPr.Rows[0]["division"]}".Trim();
            }

            string sqlStatusProrector = @"SELECT vrt.name 
                                          FROM vkek_role vr
                                          JOIN vkek_role_types vrt ON vr.vkek_role_type_id = vrt.vkek_role_type_id
                                          JOIN natperson_post npp ON vr.natperson_post_id = npp.natperson_post_id
                                          WHERE npp.post_id = 6 AND NOW() BETWEEN vr.date_start AND COALESCE(vr.date_end, '9999-12-31')
                                          LIMIT 1";
            DataTable dtStatus = DatabaseHelper.GetDataTable(sqlStatusProrector, cmd => cmd.CommandType = CommandType.Text);
            if (dtStatus.Rows.Count > 0)
            {
                statusProrector = dtStatus.Rows[0]["name"].ToString();
            }

            string dd = "«__»", mm = "___________", gggg = "20__", date2 = "_________", actNumber = "___";
            int vkekCommId = -1;
            DateTime? checkDateEnd = null;
            string sqlVkekInfo = @"SELECT ch.date_end, comm.act_number, comm.vkek_commission_id
                                   FROM vkek_check ch
                                   JOIN vkek_commission comm ON ch.vkek_check_id = comm.vkek_check_id
                                   WHERE ch.material_id = @id ORDER BY ch.vkek_check_id DESC LIMIT 1";
            DataTable dtVkekInfo = DatabaseHelper.GetDataTable(sqlVkekInfo, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", materialId);
            });
            if (dtVkekInfo.Rows.Count > 0)
            {
                DataRow chRow = dtVkekInfo.Rows[0];
                if (chRow["vkek_commission_id"] != DBNull.Value)
                    vkekCommId = Convert.ToInt32(chRow["vkek_commission_id"]);
                if (chRow["act_number"] != DBNull.Value)
                    actNumber = chRow["act_number"].ToString();
                if (chRow["date_end"] != DBNull.Value)
                {
                    DateTime dEnd = Convert.ToDateTime(chRow["date_end"]);
                    checkDateEnd = dEnd;
                    date2 = dEnd.ToString("dd.MM.yyyy");
                    dd = dEnd.Day.ToString("00");
                    string[] months =
                    {
                        "",
                        "января",
                        "февраля",
                        "марта",
                        "апреля",
                        "мая",
                        "июня",
                        "июля",
                        "августа",
                        "сентября",
                        "октября",
                        "ноября",
                        "декабря"
                    };
                    mm = months[dEnd.Month];
                    gggg = dEnd.Year.ToString();
                }
            }

            string controlListText = "Списки контролируемой продукции не найдены (или не заполнены)";
            DateTime targetDateForList = checkDateEnd ?? DateTime.Today;
            string sqlControlList = @"SELECT list_text FROM vkek_control_lists 
                                      WHERE date_start <= @dt AND (date_end IS NULL OR date_end >= @dt)
                                      ORDER BY date_start DESC LIMIT 1";
            DataTable dtCL = DatabaseHelper.GetDataTable(sqlControlList, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@dt", targetDateForList);
            });
            if (dtCL.Rows.Count > 0 && dtCL.Rows[0]["list_text"] != DBNull.Value)
            {
                string fetchedText = dtCL.Rows[0]["list_text"].ToString();
                if (!string.IsNullOrWhiteSpace(fetchedText))
                {
                    controlListText = fetchedText;
                }
            }

            string fioExpVKEK = "", jobTitleExpVKEK = "";
            if (vkekCommId != -1)
            {
                string sqlVkekExpert = @"SELECT CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) as fio,
                                                p.post_name, p.division
                                         FROM vkek_role_in_commission vrc
                                         JOIN vkek_role vr ON vrc.vkek_role_id = vr.vkek_role_id
                                         JOIN natperson_post npp ON vr.natperson_post_id = npp.natperson_post_id
                                         JOIN natural_person np ON npp.natperson_id = np.natperson_id
                                         JOIN post p ON npp.post_id = p.post_id
                                         WHERE vrc.vkek_commission_id = @cid AND vr.vkek_role_type_id = 3
                                         LIMIT 1";
                DataTable dtExpert = DatabaseHelper.GetDataTable(sqlVkekExpert, cmd =>
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@cid", vkekCommId);
                });
                if (dtExpert.Rows.Count > 0)
                {
                    fioExpVKEK = dtExpert.Rows[0]["fio"].ToString();
                    jobTitleExpVKEK = $"{dtExpert.Rows[0]["post_name"]} {dtExpert.Rows[0]["division"]}".Trim();
                }
            }

            string paperTitle = "", allAuthors = "", fieldVal = "", jnameVal = "", pagesVal = "0", figVal = "0";
            string sqlMat = @"SELECT mt.type_name, m.heading, m.additional_authors,
                                     m.field, m.jname, m.pages, m.fig,
                              (SELECT GROUP_CONCAT(CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) SEPARATOR ', ')
                               FROM author_material am
                               JOIN author a ON am.author_id = a.author_id
                               JOIN natural_person np ON a.natperson_id = np.natperson_id
                               WHERE am.material_id = m.material_id) as sys_authors
                              FROM materials m
                              LEFT JOIN material_types mt ON m.material_type_id = mt.material_type_id
                              WHERE m.material_id = @id";
            DataTable dtMat = DatabaseHelper.GetDataTable(sqlMat, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", materialId);
            });
            if (dtMat.Rows.Count > 0)
            {
                DataRow mRow = dtMat.Rows[0];
                paperTitle = $"{mRow["type_name"]} {mRow["heading"]}".Trim();
                string sysAuth = mRow["sys_authors"].ToString();
                string addAuth = mRow["additional_authors"].ToString();
                allAuthors = string.Join(", ", new[] { sysAuth, addAuth }.Where(s => !string.IsNullOrWhiteSpace(s)));
                if (mRow.Table.Columns.Contains("field") && mRow["field"] != DBNull.Value)
                    fieldVal = mRow["field"].ToString();
                if (mRow.Table.Columns.Contains("jname") && mRow["jname"] != DBNull.Value)
                    jnameVal = mRow["jname"].ToString();
                if (mRow.Table.Columns.Contains("pages") && mRow["pages"] != DBNull.Value)
                    pagesVal = mRow["pages"].ToString();
                if (mRow.Table.Columns.Contains("fig") && mRow["fig"] != DBNull.Value)
                    figVal = mRow["fig"].ToString();
            }

            Word.Document doc = null;
            try
            {
                doc = wordApp.Documents.Open(templatePath, ReadOnly: true);
                ReplaceText(doc, "{job_title_prorector}", prorectorJobTitle);
                ReplaceText(doc, "{status_prorector}", statusProrector);
                ReplaceText(doc, "{fio_prorector}", prorectorFio);
                ReplaceText(doc, "{dd}", dd);
                ReplaceText(doc, "{mm}", mm);
                ReplaceText(doc, "{gggg}", gggg);
                ReplaceText(doc, "{date2}", date2);
                ReplaceText(doc, "{number}", actNumber);
                ReplaceText(doc, "{PaperTitle}", paperTitle);
                ReplaceText(doc, "{Authors}", allAuthors);
                ReplaceText(doc, "{Field}", fieldVal);
                ReplaceText(doc, "{JName}", jnameVal);
                ReplaceText(doc, "{pages}", pagesVal);
                ReplaceText(doc, "{fig}", figVal);
                ReplaceText(doc, "{fio_exp_VKEK}", fioExpVKEK);
                ReplaceText(doc, "{job_title_exp_VKEK}", jobTitleExpVKEK);
                ReplaceText(doc, "{control_list}", controlListText);
                string safeTitle = string.Join("_", paperTitle.Split(Path.GetInvalidFileNameChars())).Trim();
                if (safeTitle.Length > 50)
                    safeTitle = safeTitle.Substring(0, 50);
                string savePath = Path.Combine(outputDir, $"Акт_№{actNumber}_{safeTitle}.docx");
                doc.SaveAs2(savePath);
                if (printOut)
                    doc.PrintOut();
            }
            finally
            {
                if (doc != null)
                {
                    doc.Close(Word.WdSaveOptions.wdDoNotSaveChanges);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                }
            }
        }

        private void GenerateProtocol(Word.Application wordApp, string type, int materialId, string paperTitle, string allAuthors, string outputDir, bool printOut)
        {
            string templateName = type == "ЭК" ? "protEK.docx" : "protVKEK.docx";
            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, templateName);
            if (!File.Exists(templatePath))
            {
                MessageBox.Show($"Шаблон {templateName} не найден в папке с программой!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string commSql = type == "ЭК" ? @"SELECT ec.ec_commission_id, ec.protocol_number, ec.date,
            (SELECT GROUP_CONCAT(CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) SEPARATOR ', ')
             FROM ec_role_in_commission erc
             JOIN ec_role er ON erc.ec_role_id = er.ec_role_id
             JOIN natperson_post npp ON er.natperson_post_id = npp.natperson_post_id
             JOIN natural_person np ON npp.natperson_id = np.natperson_id
             WHERE erc.ec_commission_id = ec.ec_commission_id AND er.ec_role_type_id = 3) as experts
            FROM ec_commission ec 
            WHERE ec.material_id = @id 
            ORDER BY ec.date DESC, ec.ec_commission_id DESC LIMIT 1" : @"SELECT vc.vkek_commission_id, vc.protocol_number, vc.date,
            (SELECT GROUP_CONCAT(CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) SEPARATOR ', ')
             FROM vkek_role_in_commission vrc
             JOIN vkek_role vr ON vrc.vkek_role_id = vr.vkek_role_id
             JOIN natperson_post npp ON vr.natperson_post_id = npp.natperson_post_id
             JOIN natural_person np ON npp.natperson_id = np.natperson_id
             WHERE vrc.vkek_commission_id = vc.vkek_commission_id AND vr.vkek_role_type_id = 3) as experts
            FROM vkek_commission vc 
            WHERE vc.material_id = @id 
            ORDER BY vc.date DESC, vc.vkek_commission_id DESC LIMIT 1";
            DataTable dtComm = DatabaseHelper.GetDataTable(commSql, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", materialId);
            });
            if (dtComm.Rows.Count == 0)
            {
                MessageBox.Show($"Для выбранного материала нет зарегистрированной комиссии {type}. Протокол не создан.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataRow commRow = dtComm.Rows[0];
            string dateStr = Convert.ToDateTime(commRow["date"]).ToString("dd.MM.yyyy");
            string protocolNum = commRow["protocol_number"].ToString();
            string experts = commRow["experts"].ToString();
            if (string.IsNullOrWhiteSpace(experts))
            {
                experts = "___________ (список экспертов пуст в БД)";
            }

            Word.Document doc = null;
            try
            {
                doc = wordApp.Documents.Open(templatePath, ReadOnly: true);
                ReplaceText(doc, "{date2}", dateStr);
                ReplaceText(doc, "{number}", protocolNum);
                ReplaceText(doc, "{PaperTitle_}", paperTitle);
                ReplaceText(doc, "{Authors}", allAuthors);
                if (type == "ЭК")
                    ReplaceText(doc, "{fio_exp_EK}", experts);
                else
                    ReplaceText(doc, "{fio_exp_VKEK}", experts);
                string safeTitle = string.Join("_", paperTitle.Split(Path.GetInvalidFileNameChars())).Trim();
                if (safeTitle.Length > 50)
                    safeTitle = safeTitle.Substring(0, 50);
                string savePath = Path.Combine(outputDir, $"Протокол_{type}_№{protocolNum}_{safeTitle}.docx");
                doc.SaveAs2(savePath);
                if (printOut)
                {
                    doc.PrintOut();
                }
            }
            finally
            {
                if (doc != null)
                {
                    doc.Close(Word.WdSaveOptions.wdDoNotSaveChanges);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                }
            }
        }

        private void GenerateConclusion(Word.Application wordApp, int materialId, string outputDir, bool printOut)
        {
            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "exp.docx");
            if (!File.Exists(templatePath))
            {
                MessageBox.Show("Шаблон exp.docx не найден в папке с программой!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string prorectorFio = "";
            string prorectorJobTitle = "";
            string sqlProrector = @"SELECT CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) as fio,
                                           p.post_name, p.division 
                            FROM natural_person np
                            JOIN natperson_post npp ON np.natperson_id = npp.natperson_id
                            JOIN post p ON npp.post_id = p.post_id
                            WHERE p.post_name = 'Проректор' LIMIT 1";
            DataTable dtPr = DatabaseHelper.GetDataTable(sqlProrector, cmd => cmd.CommandType = CommandType.Text);
            if (dtPr.Rows.Count > 0)
            {
                prorectorFio = dtPr.Rows[0]["fio"].ToString();
                prorectorJobTitle = $"{dtPr.Rows[0]["post_name"]} {dtPr.Rows[0]["division"]}".Trim();
            }

            string paperTitle = "", allAuthors = "";
            string sqlMat = @"SELECT mt.type_name, m.heading, m.additional_authors,
                      (SELECT GROUP_CONCAT(CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) SEPARATOR ', ')
                       FROM author_material am
                       JOIN author a ON am.author_id = a.author_id
                       JOIN natural_person np ON a.natperson_id = np.natperson_id
                       WHERE am.material_id = m.material_id) as sys_authors
                      FROM materials m
                      LEFT JOIN material_types mt ON m.material_type_id = mt.material_type_id
                      WHERE m.material_id = @id";
            DataTable dtMat = DatabaseHelper.GetDataTable(sqlMat, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", materialId);
            });
            if (dtMat.Rows.Count > 0)
            {
                DataRow mRow = dtMat.Rows[0];
                paperTitle = $"{mRow["type_name"]} {mRow["heading"]}".Trim();
                string sysAuth = mRow["sys_authors"].ToString();
                string addAuth = mRow["additional_authors"].ToString();
                allAuthors = string.Join(", ", new[] { sysAuth, addAuth }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }

            string sectionName = "", date1 = "", date2 = "";
            string dd = "«__»", mm = "___________", gggg = "20__";
            string containsEK = "СОДЕРЖАТСЯ", requiresEK = "ТРЕБУЕТСЯ", possibleEK = "НЕ ВОЗМОЖНЫМ";
            string statusDirectorEK = "", fioDirectorEK = "", fioExpEK = "";
            string sqlEcCheck = @"SELECT ch.date_start, ch.date_end, ch.result, 
                                 comm.ec_commission_id, sec.name as section_name
                          FROM ec_check ch
                          LEFT JOIN ec_commission comm ON ch.ec_check_id = comm.ec_check_id
                          LEFT JOIN ec_sections sec ON comm.ec_id = sec.ec_id
                          WHERE ch.material_id = @id ORDER BY ch.date_start DESC LIMIT 1";
            DataTable dtEcCheck = DatabaseHelper.GetDataTable(sqlEcCheck, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", materialId);
            });
            if (dtEcCheck.Rows.Count > 0)
            {
                DataRow chRow = dtEcCheck.Rows[0];
                if (chRow["section_name"] != DBNull.Value)
                    sectionName = chRow["section_name"].ToString();
                if (chRow["date_start"] != DBNull.Value)
                    date1 = Convert.ToDateTime(chRow["date_start"]).ToString("dd.MM.yyyy");
                if (chRow["date_end"] != DBNull.Value)
                {
                    DateTime dEnd = Convert.ToDateTime(chRow["date_end"]);
                    date2 = dEnd.ToString("dd.MM.yyyy");
                    dd = dEnd.Day.ToString("00");
                    string[] months =
                    {
                        "",
                        "января",
                        "февраля",
                        "марта",
                        "апреля",
                        "мая",
                        "июня",
                        "июля",
                        "августа",
                        "сентября",
                        "октября",
                        "ноября",
                        "декабря"
                    };
                    mm = months[dEnd.Month];
                    gggg = dEnd.Year.ToString();
                }

                if (chRow["result"].ToString() == "+")
                {
                    containsEK = "НЕ СОДЕРЖАТСЯ";
                    requiresEK = "НЕ ТРЕБУЕТСЯ";
                    possibleEK = "ВОЗМОЖНЫМ";
                }

                if (chRow["ec_commission_id"] != DBNull.Value)
                {
                    int ecCommId = Convert.ToInt32(chRow["ec_commission_id"]);
                    string sqlEcRoles = @"SELECT ert.name as role_name, ert.ec_role_type_id,
                                  CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) as fio
                                  FROM ec_role_in_commission erc
                                  JOIN ec_role er ON erc.ec_role_id = er.ec_role_id
                                  JOIN ec_role_types ert ON er.ec_role_type_id = ert.ec_role_type_id
                                  JOIN natperson_post npp ON er.natperson_post_id = npp.natperson_post_id
                                  JOIN natural_person np ON npp.natperson_id = np.natperson_id
                                  WHERE erc.ec_commission_id = @cid";
                    DataTable dtEcRoles = DatabaseHelper.GetDataTable(sqlEcRoles, cmd =>
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@cid", ecCommId);
                    });
                    List<string> expListEK = new List<string>();
                    foreach (DataRow r in dtEcRoles.Rows)
                    {
                        int roleType = Convert.ToInt32(r["ec_role_type_id"]);
                        if (roleType == 1)
                        {
                            statusDirectorEK = r["role_name"].ToString();
                            fioDirectorEK = r["fio"].ToString();
                        }
                        else if (roleType == 3)
                        {
                            expListEK.Add(r["fio"].ToString());
                        }
                    }

                    fioExpEK = string.Join(", ", expListEK);
                }
            }

            string containsVKEK = "СОДЕРЖАТСЯ", requiresVKEK = "ТРЕБУЕТСЯ", possibleVKEK = "НЕ ВОЗМОЖНЫМ";
            string statusDirectorVKEK = "", fioDirectorVKEK = "", fioExpVKEK = "";
            string sqlVkekCheck = @"SELECT ch.result, comm.vkek_commission_id
                            FROM vkek_check ch
                            LEFT JOIN vkek_commission comm ON ch.vkek_check_id = comm.vkek_check_id
                            WHERE ch.material_id = @id ORDER BY ch.vkek_check_id DESC LIMIT 1";
            DataTable dtVkekCheck = DatabaseHelper.GetDataTable(sqlVkekCheck, cmd =>
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", materialId);
            });
            if (dtVkekCheck.Rows.Count > 0)
            {
                DataRow chRow = dtVkekCheck.Rows[0];
                if (chRow["result"].ToString() == "+")
                {
                    containsVKEK = "НЕ СОДЕРЖАТСЯ";
                    requiresVKEK = "НЕ ТРЕБУЕТСЯ";
                    possibleVKEK = "ВОЗМОЖНЫМ";
                }

                if (chRow["vkek_commission_id"] != DBNull.Value)
                {
                    int vkekCommId = Convert.ToInt32(chRow["vkek_commission_id"]);
                    string sqlVkekRoles = @"SELECT vrt.name as role_name, vrt.vkek_role_type_id,
                                    CONCAT(np.surname, ' ', LEFT(np.name, 1), '.', IFNULL(CONCAT(LEFT(np.patronymic, 1), '.'), '')) as fio
                                    FROM vkek_role_in_commission vrc
                                    JOIN vkek_role vr ON vrc.vkek_role_id = vr.vkek_role_id
                                    JOIN vkek_role_types vrt ON vr.vkek_role_type_id = vrt.vkek_role_type_id
                                    JOIN natperson_post npp ON vr.natperson_post_id = npp.natperson_post_id
                                    JOIN natural_person np ON npp.natperson_id = np.natperson_id
                                    WHERE vrc.vkek_commission_id = @cid";
                    DataTable dtVkekRoles = DatabaseHelper.GetDataTable(sqlVkekRoles, cmd =>
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@cid", vkekCommId);
                    });
                    List<string> expListVKEK = new List<string>();
                    foreach (DataRow r in dtVkekRoles.Rows)
                    {
                        int roleType = Convert.ToInt32(r["vkek_role_type_id"]);
                        if (roleType == 1 || roleType == 2)
                        {
                            statusDirectorVKEK = r["role_name"].ToString();
                            fioDirectorVKEK = r["fio"].ToString();
                        }
                        else if (roleType == 3)
                        {
                            expListVKEK.Add(r["fio"].ToString());
                        }
                    }

                    fioExpVKEK = string.Join(", ", expListVKEK);
                }
            }

            Word.Document doc = null;
            try
            {
                doc = wordApp.Documents.Open(templatePath, ReadOnly: true);
                ReplaceText(doc, "{job_title_prorector}", prorectorJobTitle);
                ReplaceText(doc, "{fio_prorector}", prorectorFio);
                ReplaceText(doc, "{section}", sectionName);
                ReplaceText(doc, "{date1}", date1);
                ReplaceText(doc, "{date2}", date2);
                ReplaceText(doc, "{dd}", dd);
                ReplaceText(doc, "{mm}", mm);
                ReplaceText(doc, "{gggg}", gggg);
                ReplaceText(doc, "{PaperTitle}", paperTitle);
                ReplaceText(doc, "{Authors}", allAuthors);
                ReplaceText(doc, "{Contains_EK}", containsEK);
                ReplaceText(doc, "{Requires_EK}", requiresEK);
                ReplaceText(doc, "{Possible_EK}", possibleEK);
                ReplaceText(doc, "{status_director_EK}", statusDirectorEK);
                ReplaceText(doc, "{fio_director_EK}", fioDirectorEK);
                ReplaceText(doc, "{fio_exp_EK}", fioExpEK);
                ReplaceText(doc, "{Contains_VKEK}", containsVKEK);
                ReplaceText(doc, "{Requires_VKEK}", requiresVKEK);
                ReplaceText(doc, "{Possible_VKEK}", possibleVKEK);
                ReplaceText(doc, "{status_director_VKEK}", statusDirectorVKEK);
                ReplaceText(doc, "{fio_director_VKEK}", fioDirectorVKEK);
                ReplaceText(doc, "{fio_exp_VKEK}", fioExpVKEK);
                string safeTitle = string.Join("_", paperTitle.Split(Path.GetInvalidFileNameChars())).Trim();
                if (safeTitle.Length > 50)
                    safeTitle = safeTitle.Substring(0, 50);
                string savePath = Path.Combine(outputDir, $"Заключение_{safeTitle}.docx");
                doc.SaveAs2(savePath);
                if (printOut)
                {
                    doc.PrintOut();
                }
            }
            finally
            {
                if (doc != null)
                {
                    doc.Close(Word.WdSaveOptions.wdDoNotSaveChanges);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                }
            }
        }

        private void ReplaceText(Word.Document doc, string findText, string replaceText)
        {
            if (replaceText == null)
                replaceText = "";
            if (replaceText.Length < 250)
            {
                Word.Find findObject = doc.Content.Find;
                findObject.ClearFormatting();
                findObject.Text = findText;
                findObject.Replacement.ClearFormatting();
                findObject.Replacement.Text = replaceText;
                object replaceAll = Word.WdReplace.wdReplaceAll;
                findObject.Execute(Replace: ref replaceAll);
            }
            else
            {
                Word.Range range = doc.Content;
                range.Find.ClearFormatting();
                range.Find.Text = findText;
                while (range.Find.Execute())
                {
                    range.Text = replaceText;
                    range.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
                }
            }
        }

        private void btnBrowse_Click0(object s, System.EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtOutputDir.Text = fbd.SelectedPath;
                    Properties.Settings.Default.DefaultExportPath = fbd.SelectedPath;
                    Properties.Settings.Default.Save();
                }
            }
        }

        private void btnSave_Click1(object s, System.EventArgs e)
        {
            ProcessDocuments(false);
        }
    }
}
