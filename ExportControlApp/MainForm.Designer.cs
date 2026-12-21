namespace ExportControlApp_v1._0
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name = "disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

#region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Все материалы");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Материалы", new System.Windows.Forms.TreeNode[] { treeNode1 });
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Проверки ВКЭК");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Проверки ЭК");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Проверки", new System.Windows.Forms.TreeNode[] { treeNode3, treeNode4 });
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Комиссии ЭК");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Комиссии ВКЭК");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Комиссии", new System.Windows.Forms.TreeNode[] { treeNode6, treeNode7 });
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.components = new System.ComponentModel.Container();
            this.materialsContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ecCommissionContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.vkekCommissionContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.viewEcChecksMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.viewEcCommissionsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.viewVkekChecksMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.viewVkekCommissionsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.viewEcCompositionMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.viewVkekCompositionMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.создатьДокументыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справочникиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.настройкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.treeViewNav = new System.Windows.Forms.TreeView();
            this.dataGridViewMain = new System.Windows.Forms.DataGridView();
            this.toolStripActions = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMain)).BeginInit();
            this.toolStripActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(15, 16);
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.файлToolStripMenuItem, this.справочникиToolStripMenuItem, this.настройкиToolStripMenuItem, this.usersMenu });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.ShowItemToolTips = true;
            this.menuStrip1.Size = new System.Drawing.Size(800, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.создатьДокументыToolStripMenuItem });
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(59, 26);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // создатьДокументыToolStripMenuItem
            // 
            this.создатьДокументыToolStripMenuItem.Name = "создатьДокументыToolStripMenuItem";
            this.создатьДокументыToolStripMenuItem.Size = new System.Drawing.Size(227, 26);
            this.создатьДокументыToolStripMenuItem.Text = "Создать документы";
            this.создатьДокументыToolStripMenuItem.Click += new System.EventHandler(this.создатьДокументыToolStripMenuItem_Click);
            // 
            // справочникиToolStripMenuItem
            // 
            this.справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            this.справочникиToolStripMenuItem.Size = new System.Drawing.Size(117, 26);
            this.справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // настройкиToolStripMenuItem
            // 
            this.настройкиToolStripMenuItem.Name = "настройкиToolStripMenuItem";
            this.настройкиToolStripMenuItem.Size = new System.Drawing.Size(98, 26);
            this.настройкиToolStripMenuItem.Text = "Настройки";
            this.usersMenu.Name = "usersMenu";
            this.usersMenu.Text = "Пользователи и права";
            this.usersMenu.Visible = false;
            this.usersMenu.Click += new System.EventHandler(this.UsersMenu_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 30);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.treeViewNav);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dataGridViewMain);
            this.splitContainer1.Panel2.Controls.Add(this.toolStripActions);
            this.splitContainer1.Size = new System.Drawing.Size(800, 420);
            this.splitContainer1.SplitterDistance = 154;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 1;
            // 
            // treeViewNav
            // 
            this.treeViewNav.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.treeViewNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewNav.Location = new System.Drawing.Point(0, 0);
            this.treeViewNav.Name = "treeViewNav";
            treeNode1.Name = "Все материалы";
            treeNode1.Text = "Все материалы";
            treeNode2.Name = "Материалы";
            treeNode2.Text = "Материалы";
            treeNode3.Name = "Проверки ВКЭК";
            treeNode3.Text = "Проверки ВКЭК";
            treeNode4.Name = "Проверки ЭК";
            treeNode4.Text = "Проверки ЭК";
            treeNode5.Name = "Проверки";
            treeNode5.Text = "Проверки";
            treeNode6.Name = "Комиссии ЭК";
            treeNode6.Text = "Комиссии ЭК";
            treeNode7.Name = "Комиссии ВКЭК";
            treeNode7.Text = "Комиссии ВКЭК";
            treeNode8.Name = "Комиссии";
            treeNode8.Text = "Комиссии";
            this.treeViewNav.Nodes.AddRange(new System.Windows.Forms.TreeNode[] { treeNode2, treeNode5, treeNode8 });
            this.treeViewNav.ShowPlusMinus = false;
            this.treeViewNav.Size = new System.Drawing.Size(154, 420);
            this.treeViewNav.TabIndex = 0;
            this.treeViewNav.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewNav_AfterSelect);
            // 
            // dataGridViewMain
            // 
            this.dataGridViewMain.AllowUserToAddRows = false;
            this.dataGridViewMain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMain.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewMain.Location = new System.Drawing.Point(0, 27);
            this.dataGridViewMain.Name = "dataGridViewMain";
            this.dataGridViewMain.ReadOnly = true;
            this.dataGridViewMain.RowHeadersWidth = 51;
            this.dataGridViewMain.RowTemplate.Height = 24;
            this.dataGridViewMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMain.Size = new System.Drawing.Size(642, 393);
            this.dataGridViewMain.TabIndex = 1;
            // 
            // toolStripActions
            // 
            this.toolStripActions.BackColor = System.Drawing.SystemColors.ControlLight;
            this.toolStripActions.ImageScalingSize = new System.Drawing.Size(15, 16);
            this.toolStripActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolStripButton1, this.toolStripButton2, this.toolStripButton3, this.toolStripButton4 });
            this.toolStripActions.Location = new System.Drawing.Point(0, 0);
            this.toolStripActions.Name = "toolStripActions";
            this.toolStripActions.Size = new System.Drawing.Size(642, 27);
            this.toolStripActions.TabIndex = 0;
            this.toolStripActions.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(80, 24);
            this.toolStripButton1.Text = "Добавить";
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(82, 24);
            this.toolStripButton2.Text = "Изменить";
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(69, 24);
            this.toolStripButton3.Text = "Удалить";
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(64, 24);
            this.toolStripButton4.Text = "Фильтр";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // MainForm
            // 
            this.materialsContextMenu.Name = "materialsContextMenu";
            this.materialsContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.viewEcChecksMenu, this.viewEcCommissionsMenu, this.viewVkekChecksMenu, this.viewVkekCommissionsMenu });
            this.ecCommissionContextMenu.Name = "ecCommissionContextMenu";
            this.ecCommissionContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.viewEcCompositionMenu });
            this.vkekCommissionContextMenu.Name = "vkekCommissionContextMenu";
            this.vkekCommissionContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.viewVkekCompositionMenu });
            this.viewEcChecksMenu.Name = "viewEcChecksMenu";
            this.viewEcChecksMenu.Text = "Посмотреть проверки ЭК";
            this.viewEcChecksMenu.Click += new System.EventHandler(this.ViewEcChecksMenu_Click);
            this.viewEcCommissionsMenu.Name = "viewEcCommissionsMenu";
            this.viewEcCommissionsMenu.Text = "Посмотреть комиссии ЭК";
            this.viewEcCommissionsMenu.Click += new System.EventHandler(this.ViewEcCommissionsMenu_Click);
            this.viewVkekChecksMenu.Name = "viewVkekChecksMenu";
            this.viewVkekChecksMenu.Text = "Посмотреть проверки ВКЭК";
            this.viewVkekChecksMenu.Click += new System.EventHandler(this.ViewVkekChecksMenu_Click);
            this.viewVkekCommissionsMenu.Name = "viewVkekCommissionsMenu";
            this.viewVkekCommissionsMenu.Text = "Посмотреть комиссии ВКЭК";
            this.viewVkekCommissionsMenu.Click += new System.EventHandler(this.ViewVkekCommissionsMenu_Click);
            this.viewEcCompositionMenu.Name = "viewEcCompositionMenu";
            this.viewEcCompositionMenu.Text = "Посмотреть состав комиссии на эту дату";
            this.viewEcCompositionMenu.Click += new System.EventHandler(this.ViewEcCompositionMenu_Click);
            this.viewVkekCompositionMenu.Name = "viewVkekCompositionMenu";
            this.viewVkekCompositionMenu.Text = "Посмотреть состав комиссии на эту дату";
            this.viewVkekCompositionMenu.Click += new System.EventHandler(this.ViewVkekCompositionMenu_Click);
            this.dataGridViewMain.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridViewMain_CellContentClick);
            this.dataGridViewMain.CellContextMenuStripNeeded += new System.Windows.Forms.DataGridViewCellContextMenuStripNeededEventHandler(this.DataGridViewMain_CellContextMenuStripNeeded);
            this.справочникиToolStripMenuItem.Click += new System.EventHandler(this.СправочникиToolStripMenuItem_Click);
            this.toolStripButton1.Click += new System.EventHandler(this.ToolStripButtonAdd_Click);
            this.toolStripButton2.Click += new System.EventHandler(this.ToolStripButtonEdit_Click);
            this.toolStripButton3.Click += new System.EventHandler(this.ToolStripButtonDelete_Click);
            this.настройкиToolStripMenuItem.Click += new System.EventHandler(this.НастройкиToolStripMenuItem_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.Text = "Система Экспортного Контроля";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMain)).EndInit();
            this.toolStripActions.ResumeLayout(false);
            this.toolStripActions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

#endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справочникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem настройкиToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TreeView treeViewNav;
        private System.Windows.Forms.ToolStrip toolStripActions;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.DataGridView dataGridViewMain;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripMenuItem создатьДокументыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersMenu;
        private System.Windows.Forms.ContextMenuStrip materialsContextMenu;
        private System.Windows.Forms.ContextMenuStrip ecCommissionContextMenu;
        private System.Windows.Forms.ContextMenuStrip vkekCommissionContextMenu;
        private System.Windows.Forms.ToolStripMenuItem viewEcChecksMenu;
        private System.Windows.Forms.ToolStripMenuItem viewEcCommissionsMenu;
        private System.Windows.Forms.ToolStripMenuItem viewVkekChecksMenu;
        private System.Windows.Forms.ToolStripMenuItem viewVkekCommissionsMenu;
        private System.Windows.Forms.ToolStripMenuItem viewEcCompositionMenu;
        private System.Windows.Forms.ToolStripMenuItem viewVkekCompositionMenu;
    }
}
