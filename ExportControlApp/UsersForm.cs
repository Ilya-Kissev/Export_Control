using ExportControl.Contracts;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    public sealed partial class UsersForm : Form
    {
        private long editingId;
        private bool loading;
        public bool ReLoginRequired { get; private set; }

        public UsersForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            Reload();
        }

        private void Reload()
        {
            var data = ApiClient.PostAsync<UserAdministration>("api/admin/users/list", new object ()).GetAwaiter().GetResult();
            loading = true;
            try
            {
                users.DataSource = data.Users;
                permissions.Items.Clear();
                foreach (var permission in data.Permissions)
                    permissions.Items.Add(permission);
            }
            finally
            {
                loading = false;
            }

            if (data.Users.Length > 0)
            {
                users.SelectedIndex = 0;
                Edit(data.Users[0]);
            }
        }

        private void Edit(UserAccount user)
        {
            editingId = user == null ? 0 : user.Id;
            login.Text = user == null ? "" : user.Login;
            name.Text = user == null ? "" : user.DisplayName;
            password.Clear();
            active.Checked = user == null || user.IsActive;
            for (int i = 0; i < permissions.Items.Count; i++)
                permissions.SetItemChecked(i, user != null && user.Permissions.Contains(((PermissionOption)permissions.Items[i]).Code));
        }

        private void Save(object sender, EventArgs e)
        {
            bool ownPassword = ApiClient.CurrentUser.UserId == editingId && password.Text.Length != 0;
            bool ownAccess = ApiClient.CurrentUser.UserId == editingId && (!active.Checked || !permissions.CheckedItems.Cast<PermissionOption>().Any(p => p.Code == "users.manage"));
            ApiClient.PostAsync<SaveResult>("api/admin/users/save", new UserSave { Id = editingId, Login = login.Text.Trim(), DisplayName = name.Text.Trim(), Password = password.Text, IsActive = active.Checked, Permissions = permissions.CheckedItems.Cast<PermissionOption>().Select(p => p.Code).ToArray() }).GetAwaiter().GetResult();
            password.Clear();
            MessageBox.Show("Пользователь и права сохранены.", "Пользователи", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (ownPassword || ownAccess)
            {
                ReLoginRequired = true;
                Close();
                return;
            }

            Reload();
        }

        private void create_Click0(object s, System.EventArgs e)
        {
            users.ClearSelected();
            Edit(null);
        }

        private void users_SelectedIndexChanged1(object s, System.EventArgs e)
        {
            if (!loading)
                Edit(users.SelectedItem as UserAccount);
        }
    }
}
