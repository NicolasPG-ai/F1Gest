using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class AddDriverToRaceForm : F1GestFormBase
    {

        public AddDriverToRaceForm()
        {
            InitializeComponent();
        }

        public AddDriverToRaceForm(IF1GestService service) : base(service)
        {
            InitializeComponent();
        }
    }
}