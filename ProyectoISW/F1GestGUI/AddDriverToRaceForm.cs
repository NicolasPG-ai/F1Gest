using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class AddDriverToRaceForm : Form
    {
        private readonly IF1GestService service;

        public AddDriverToRaceForm()
        {
            InitializeComponent();
        }

        public AddDriverToRaceForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}