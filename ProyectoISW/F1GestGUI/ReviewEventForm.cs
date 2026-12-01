using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class ReviewEventForm : Form
    {
        private readonly IF1GestService service;

        public ReviewEventForm()
        {
            InitializeComponent();
        }

        public ReviewEventForm(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}