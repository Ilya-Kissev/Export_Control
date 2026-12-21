using System.Data;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    public partial class RelatedDataForm : Form
    {
        public RelatedDataForm() : this(new DataTable(), "Связанные данные")
        {
        }

        public RelatedDataForm(DataTable data, string title)
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            Text = title;
            dgv.DataSource = data;
        }
    }
}
