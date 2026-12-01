
using System;
using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class MainForm : Form
    {
        private readonly IF1GestService service;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(IF1GestService service) : this()
        {
            this.service = service;
        }

        // CU1 - Nuevo piloto
        private void btnNewDriver_Click(object sender, EventArgs e)
        {
            using (var form = new NewDriverForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // CU2 - Contratar piloto
        private void btnHireDriver_Click(object sender, EventArgs e)
        {
            using (var form = new HireDriverForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // CU3 - Inscribir o quitar piloto
        private void btnRegistration_Click(object sender, EventArgs e)
        {
            using (var form = new AddDriverToRaceForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // CU4 - Añadir evento
        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            using (var form = new AddEventForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // CU5 - Revisar evento
        private void btnReviewEvent_Click(object sender, EventArgs e)
        {
            using (var form = new ReviewEventForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // CU6 - Investigar evento
        private void btnInvestigateEvent_Click(object sender, EventArgs e)
        {
            using (var form = new InvestigateEventForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // CU7 - Penalizar evento
        private void btnPenalizeEvent_Click(object sender, EventArgs e)
        {
            using (var form = new PenalizeEventForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // CU8 - Listado de sanciones
        private void btnListPenalties_Click(object sender, EventArgs e)
        {
            using (var form = new ListPenaltiesForm(service))
            {
                form.ShowDialog(this);
            }
        }

        // Cerrar la aplicación
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
