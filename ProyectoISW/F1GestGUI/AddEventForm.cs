using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class AddEventForm : F1GestFormBase
    {

        public AddEventForm()
        {
            InitializeComponent();
        }

        public AddEventForm(IF1GestService service) : base(service)
        {
            InitializeComponent();
        }
    }
}