using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;
using ExportControl.Contracts;
using System.Globalization;

namespace ExportControlApp_v1._0
{
    public partial class AddControlListForm : Form
    {
        public AddControlListForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Checked && dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppConnection.UseApi)
            {
                ApiClient.PostAsync<SaveResult>("api/business/control-lists", new ControlListSave { DateStart = dtpStart.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), DateEnd = dtpEnd.Checked ? dtpEnd.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "" }).GetAwaiter().GetResult();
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
                        using (var cmdClose = new MySqlCommand("UPDATE vkek_control_lists SET date_end = DATE_SUB(@start, INTERVAL 1 DAY) WHERE date_end IS NULL AND date_start < @start", conn, trans))
                        {
                            cmdClose.Parameters.AddWithValue("@start", dtpStart.Value.Date);
                            cmdClose.ExecuteNonQuery();
                        }

                        using (var cmdInsert = new MySqlCommand("INSERT INTO vkek_control_lists (list_text, date_start, date_end) VALUES ('', @start, @end)", conn, trans))
                        {
                            cmdInsert.Parameters.AddWithValue("@start", dtpStart.Value.Date);
                            cmdInsert.Parameters.AddWithValue("@end", dtpEnd.Checked ? (object)dtpEnd.Value.Date : DBNull.Value);
                            cmdInsert.ExecuteNonQuery();
                        }

                        trans.Commit();
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
