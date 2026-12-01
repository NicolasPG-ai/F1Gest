using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class AddEventForm : Form
    {
        private readonly IF1GestService service;

        public AddEventForm()
        {
            InitializeComponent();
        }

        public AddEventForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}