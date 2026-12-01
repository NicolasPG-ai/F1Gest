using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class ListPenaltiesForm : Form
    {
        private readonly IF1GestService service;

        public ListPenaltiesForm()
        {
            InitializeComponent();
        }

        public ListPenaltiesForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}