using System.Windows.Forms;

namespace SUBAY.Forms_Core
{
    public partial class ucPlaceholder : UserControl
    {
        public ucPlaceholder()
        {
            InitializeComponent();
        }

        public ucPlaceholder(string screenName) : this()
        {
            lblMessage.Text = "The " + screenName + " screen is under construction.";
        }
    }
}
