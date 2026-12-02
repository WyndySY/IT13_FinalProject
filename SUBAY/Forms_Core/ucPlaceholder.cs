using System.Windows.Forms;

namespace SUBAY.Forms_Core
{
    /// <summary>
    /// A temporary "coming soon" screen, shown for menu items
    /// whose real screen has not been built yet.
    /// </summary>
    public partial class ucPlaceholder : UserControl
    {
        // Visual Studio's designer needs a constructor with no parameters.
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
