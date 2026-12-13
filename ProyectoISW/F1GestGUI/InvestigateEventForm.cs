using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class InvestigateEventForm : F1GestFormBase
    {

        public InvestigateEventForm()
        {
            InitializeComponent();
        }

        public InvestigateEventForm(IF1GestService service) : base(service)
        {
            InitializeComponent();

            // Suscripción a eventos de controles
            this.Load += InvestigateEventForm_Load;
            cmbRaces.SelectedIndexChanged += CmbRaces_SelectedIndexChanged;
            cmbEvents.SelectedIndexChanged += CmbEvents_SelectedIndexChanged;
            chkSanctionRequired.CheckedChanged += ChkSanctionRequired_CheckedChanged;
            btnConfirm.Click += BtnConfirm_Click;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void InvestigateEventForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Cargar carreras
                var races = service.GetAllRaces().ToList();

                cmbRaces.FormattingEnabled = true;
                cmbRaces.DisplayMember = "";

                cmbRaces.Format += (s, args) =>
                {
                    if (args.ListItem is Race race)
                    {
                        args.Value =
                            $"{race.Circuit.Name} - {race.Date:dd/MM/yyyy}";
                    }
                };

                cmbRaces.ValueMember = "Id";
                cmbRaces.DataSource = races;

                // Cargar enumerados (excluyendo None)
                cmbApplication.DataSource = Enum.GetValues(typeof(PenaltyApplication))
                    .Cast<PenaltyApplication>()
                    .Where(a => a != PenaltyApplication.None)
                    .ToList();

                cmbPenaltyType.DataSource = Enum.GetValues(typeof(PenaltyType))
                    .Cast<PenaltyType>()
                    .Where(t => t != PenaltyType.NoFurtherAction)
                    .ToList();

                grpSanctionDetails.Enabled = chkSanctionRequired.Checked;
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos iniciales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbRaces_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRaces.SelectedItem is Race selectedRace)
            {
                LoadPendingEvents(selectedRace.Id);
            }
        }

        private void LoadPendingEvents(int raceId)
        {
            try
            {
                var events = service.GetPendingInvestigatedEvents(raceId).ToList();
                cmbEvents.DisplayMember = "Description";
                cmbEvents.ValueMember = "Id";
                cmbEvents.DataSource = events;

                if (events.Count == 0)
                {
                    cmbParticipants.DataSource = null;
                }
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CmbEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEvents.SelectedItem is Noted selectedEvent && selectedEvent.InvolvedParticipants != null)
            {
                // Mostramos las participaciones involucradas (ej. código de piloto o dorsal)
                var participants = selectedEvent.InvolvedParticipants
                    .Select(p => new
                    {
                        Id = p.Id,
                        Display = p.Contract?.Driver != null
                            ? $"{p.Contract.Driver.Code} - {p.Contract.Driver.Name}"
                            : $"Participación #{p.Id}"
                    })
                    .ToList();

                cmbParticipants.DisplayMember = "Display";
                cmbParticipants.ValueMember = "Id";
                cmbParticipants.DataSource = participants;
            }
            else
            {
                cmbParticipants.DataSource = null;
            }
        }

        private void ChkSanctionRequired_CheckedChanged(object sender, EventArgs e)
        {
            grpSanctionDetails.Enabled = chkSanctionRequired.Checked;
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (!(cmbEvents.SelectedItem is Noted selectedEvent))
            {
                MessageBox.Show("Selecciona un evento investigado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool sanctionRequired = chkSanctionRequired.Checked;
                int participationId = 0;
                PenaltyApplication application = PenaltyApplication.None;
                PenaltyType penaltyType = PenaltyType.NoFurtherAction;

                if (sanctionRequired)
                {
                    if (cmbParticipants.SelectedValue == null)
                    {
                        MessageBox.Show("Selecciona el piloto implicado a sancionar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    participationId = (int)cmbParticipants.SelectedValue;
                    application = (PenaltyApplication)cmbApplication.SelectedItem;
                    penaltyType = (PenaltyType)cmbPenaltyType.SelectedItem;
                }

                service.InvestigateEvent(
                    selectedEvent.Id,
                    participationId,
                    sanctionRequired,
                    application,
                    penaltyType
                );

                string msg = sanctionRequired
                    ? "Investigación resuelta y sanción aplicada correctamente."
                    : "Investigación resuelta sin sanción (No Further Action).";

                MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar la lista de eventos pendientes de la carrera actual
                if (cmbRaces.SelectedItem is Race currentRace)
                {
                    LoadPendingEvents(currentRace.Id);
                }
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error de negocio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbRaces_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void grpSanctionDetails_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}