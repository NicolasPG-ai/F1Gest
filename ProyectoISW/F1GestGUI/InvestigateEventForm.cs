using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class InvestigateEventForm : Form
    {
        private readonly IF1GestService service;

        public InvestigateEventForm()
        {
            InitializeComponent();
        }

        public InvestigateEventForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}