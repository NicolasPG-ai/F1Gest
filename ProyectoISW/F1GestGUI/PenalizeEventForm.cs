using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class PenalizeEventForm : Form
    {
        private readonly IF1GestService service;

        public PenalizeEventForm()
        {
            InitializeComponent();
        }

        public PenalizeEventForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}