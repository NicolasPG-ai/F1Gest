using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class HireDriverForm : Form
    {
        private readonly IF1GestService service;

        public HireDriverForm()
        {
            InitializeComponent();
        }

        public HireDriverForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}