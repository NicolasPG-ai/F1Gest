using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class PenalizeEventForm : F1GestFormBase
    {

        public PenalizeEventForm()
        {
            InitializeComponent();
        }

        public PenalizeEventForm(IF1GestService service) : base(service)
        {
            InitializeComponent();

            this.Load += PenalizeEventForm_Load;
            cmbRaces.SelectedIndexChanged += CmbRaces_SelectedIndexChanged;
            cmbEvents.SelectedIndexChanged += CmbEvents_SelectedIndexChanged;
            btnPunish.Click += BtnPunish_Click;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void PenalizeEventForm_Load(object sender, EventArgs e)
        {
            try
            {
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

                cmbApplication.DataSource = Enum.GetValues(typeof(PenaltyApplication))
                    .Cast<PenaltyApplication>()
                    .Where(a => a != PenaltyApplication.None)
                    .ToList();

                cmbPenaltyType.DataSource = Enum.GetValues(typeof(PenaltyType))
                    .Cast<PenaltyType>()
                    .Where(t => t != PenaltyType.NoFurtherAction)
                    .ToList();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void BtnPunish_Click(object sender, EventArgs e)
        {
            if (!(cmbEvents.SelectedItem is Noted selectedEvent))
            {
                MessageBox.Show("Selecciona un evento investigado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbParticipants.SelectedValue == null)
            {
                MessageBox.Show("Selecciona el piloto implicado a sancionar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int participationId = (int)cmbParticipants.SelectedValue;
                PenaltyApplication application = (PenaltyApplication)cmbApplication.SelectedItem;
                PenaltyType penaltyType = (PenaltyType)cmbPenaltyType.SelectedItem;

                service.PunishEvent(
                    selectedEvent.Id,
                    participationId,
                    application,
                    penaltyType
                );

                MessageBox.Show("Castigo registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void cmbEvents_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}