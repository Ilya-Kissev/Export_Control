using ExportControl.Contracts;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    partial class UsersForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private ListBox users;
        private TextBox login;
        private TextBox name;
        private TextBox password;
        private CheckBox active;
        private CheckedListBox permissions;
        private Panel editor;
        private Label labelDesigner1;
        private Label labelDesigner2;
        private Label labelDesigner3;
        private Label labelDesigner4;
        private Button create;
        private Button save;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.users = new ListBox();
            this.login = new TextBox();
            this.name = new TextBox();
            this.password = new TextBox();
            this.active = new CheckBox();
            this.permissions = new CheckedListBox();
            this.editor = new Panel();
            this.labelDesigner1 = new Label();
            this.labelDesigner2 = new Label();
            this.labelDesigner3 = new Label();
            this.labelDesigner4 = new Label();
            this.create = new Button();
            this.save = new Button();
            this.users.Name = "users";
            this.users.Dock = DockStyle.Left;
            this.users.Width = 260;
            this.users.DisplayMember = "DisplayName";
            this.login.Name = "login";
            this.login.Left = 150;
            this.login.Top = 20;
            this.login.Width = 310;
            this.name.Name = "name";
            this.name.Left = 150;
            this.name.Top = 55;
            this.name.Width = 310;
            this.password.Name = "password";
            this.password.Left = 150;
            this.password.Top = 90;
            this.password.Width = 310;
            this.password.UseSystemPasswordChar = true;
            this.password.MaxLength = 256;
            this.active.Name = "active";
            this.active.Left = 150;
            this.active.Top = 125;
            this.active.Width = 310;
            this.active.Text = "Учётная запись активна";
            this.active.Checked = true;
            this.permissions.Name = "permissions";
            this.permissions.Left = 15;
            this.permissions.Top = 180;
            this.permissions.Width = 455;
            this.permissions.Height = 300;
            this.permissions.CheckOnClick = true;
            this.Text = "Пользователи и права доступа";
            this.Width = 780;
            this.Height = 620;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.editor.Name = "editor";
            this.editor.Dock = DockStyle.Fill;
            this.labelDesigner1.Name = "labelDesigner1";
            this.labelDesigner1.Text = "Логин:";
            this.labelDesigner1.Left = 15;
            this.labelDesigner1.Top = 23;
            this.labelDesigner1.Width = 125;
            this.labelDesigner2.Name = "labelDesigner2";
            this.labelDesigner2.Text = "ФИО:";
            this.labelDesigner2.Left = 15;
            this.labelDesigner2.Top = 58;
            this.labelDesigner2.Width = 125;
            this.labelDesigner3.Name = "labelDesigner3";
            this.labelDesigner3.Text = "Новый пароль:";
            this.labelDesigner3.Left = 15;
            this.labelDesigner3.Top = 93;
            this.labelDesigner3.Width = 125;
            this.labelDesigner4.Name = "labelDesigner4";
            this.labelDesigner4.Text = "Пустое поле сохраняет текущий пароль.";
            this.labelDesigner4.Left = 15;
            this.labelDesigner4.Top = 150;
            this.labelDesigner4.Width = 460;
            this.editor.Controls.AddRange(new Control[] { this.labelDesigner1, this.login, this.labelDesigner2, this.name, this.labelDesigner3, this.password, this.active, this.labelDesigner4, this.permissions });
            this.create.Name = "create";
            this.create.Text = "Новый пользователь";
            this.create.Left = 15;
            this.create.Top = 495;
            this.create.Width = 200;
            this.create.Height = 32;
            this.save.Name = "save";
            this.save.Text = "Сохранить права";
            this.save.Left = 240;
            this.save.Top = 495;
            this.save.Width = 200;
            this.save.Height = 32;
            this.editor.Controls.AddRange(new Control[] { this.create, this.save });
            this.Controls.Add(this.editor);
            this.Controls.Add(this.users);
            this.create.Click += new System.EventHandler(this.create_Click0);
            this.save.Click += new System.EventHandler(this.Save);
            this.users.SelectedIndexChanged += new System.EventHandler(this.users_SelectedIndexChanged1);
            this.Name = "UsersForm";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
