using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class ReviewEventForm : F1GestFormBase
    {

        public ReviewEventForm()
        {
            InitializeComponent();
        }

        public ReviewEventForm(IF1GestService service) : base(service)
        {
            InitializeComponent();
        }
    }
}