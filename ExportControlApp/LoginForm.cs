using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            btnLogin.Enabled = false;
            try
            {
                bool success;
                if (AppConnection.UseApi)
                {
                    if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
                        throw new ApiException("Введите логин и пароль АИС.");
                    await ApiClient.LoginAsync(login, password);
                    DatabaseHelper.CurrentUserLogin = ApiClient.CurrentUser.Login;
                    success = true;
                }
                else
                    success = DatabaseHelper.AuthenticateUser(login, password);
                if (success && !IsDisposed)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception exception)when (exception is ApiException || exception is System.Configuration.ConfigurationErrorsException)
            {
                MessageBox.Show(this, exception.Message, "Вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                if (!IsDisposed)
                {
                    txtPassword.Clear();
                    btnLogin.Enabled = true;
                }
            }
        }
    }
}
