using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class NewDriverForm : Form
    {
        private readonly IF1GestService service;

        public NewDriverForm()
        {
            InitializeComponent();
        }

        public NewDriverForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}