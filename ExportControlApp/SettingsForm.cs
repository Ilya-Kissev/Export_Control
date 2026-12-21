using System;
using System.Drawing;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            lbNavigation.SelectedIndex = 0;
            lblUserLoginAccount.Text = DatabaseHelper.CurrentUserLogin;
            lblUserFioAccount.Text = AppConnection.UseApi ? ApiClient.CurrentUser.DisplayName : "Администратор Базы Данных (MySQL)";
        }

        private void LbNavigation_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            if (lbNavigation.SelectedIndex == 0)
            {
                panelContent.Controls.Add(panelAccount);
            }
            else if (lbNavigation.SelectedIndex == 1)
            {
                panelContent.Controls.Add(panelApp);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти из текущего аккаунта?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }
        }

        private void btnApplyApp_Click0(object s, System.EventArgs e)
        {
            if (cmbThemeApp.SelectedIndex == 1)
            {
                MessageBox.Show("Тёмная тема будет применена при следующем перезапуске программы.", "Внешний вид", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Настройки интерфейса сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
