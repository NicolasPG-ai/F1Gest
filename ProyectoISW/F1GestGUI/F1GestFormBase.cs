
using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class F1GestFormBase : Form
    {
        protected IF1GestService service = null;

        // Constructor para el diseñador de Visual Studio
        public F1GestFormBase()
        {
            InitializeComponent();
        }

        // Constructor para trabajar con la capa lógica
        public F1GestFormBase(IF1GestService service) : this()
        {
            this.service = service;
        }
    }
}
