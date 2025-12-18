using System.Windows.Forms;
using HelpMateApp.UI.Theming;

namespace HelpMateApp.UI
{
    public class BaseForm : Form
    {
        protected override void OnLoad(System.EventArgs e)
        {
            base.OnLoad(e);
            AppStyle.Apply(this);
        }
    }
}