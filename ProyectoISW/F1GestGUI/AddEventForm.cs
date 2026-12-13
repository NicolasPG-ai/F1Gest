using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Services;
using F1Gest.Entities;

namespace F1GestGUI
{
    public partial class AddEventForm : F1GestFormBase
    {
        public AddEventForm()
        {
            InitializeComponent();
        }

        public AddEventForm(IF1GestService service)
            : base(service)
        {
            InitializeComponent();

            // Asociar eventos
            Load += AddEventForm_Load;

            cmbRaces.SelectedIndexChanged += RaceChanged;

            btnSave.Click += SaveEvent;

            btnCancel.Click += (s, e) => Close();
        }

        // Cargar el formulario
        private void AddEventForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Formato de las carreras
                cmbRaces.FormattingEnabled = true;

                cmbRaces.Format += (s, args) =>
                {
                    if (args.ListItem is Race race)
                    {
                        args.Value =
                            $"{race.Date:dd/MM/yyyy} - {race.Circuit.Name}";
                    }
                };

                // Formato de los pilotos
                clbParticipants.FormattingEnabled = true;

                clbParticipants.Format += (s, args) =>
                {
                    if (args.ListItem is Participation p)
                    {
                        args.Value =
                            $"{p.Contract.Driver.Code} - " +
                            $"{p.Contract.Driver.Name}";
                    }
                };

                // Cargar tipos de incidente
                cmbIncidentType.DataSource =
                    Enum.GetValues(typeof(IncidentType));

                cmbIncidentType.SelectedItem = IncidentType.None;

                
                // Configurar el formato de fecha y hora
                dtpTimeStamp.Format = DateTimePickerFormat.Custom;
                dtpTimeStamp.CustomFormat = "dd/MM/yyyy HH:mm:ss";
                dtpTimeStamp.ShowUpDown = false;

                // Fecha y hora actual por defecto
                dtpTimeStamp.Value = DateTime.Now;

                // Cargar carreras
                cmbRaces.Items.Clear();

                cmbRaces.Items.AddRange(
                    service.GetAllRaces()
                        .Cast<object>()
                        .ToArray()
                );

                btnSave.Enabled = false;

                if (cmbRaces.Items.Count > 0)
                    cmbRaces.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // Cambiar la carrera seleccionada
        private void RaceChanged(object sender, EventArgs e)
        {
            clbParticipants.Items.Clear();
            btnSave.Enabled = false;

            nudLap.Value = 0;
            nudLap.Maximum = 0;

            Race race = cmbRaces.SelectedItem as Race;

            if (race == null)
                return;

            try
            {
                // Limitar las vueltas a las de la carrera
                nudLap.Maximum = race.Laps;

                // Cargar participantes
                var participants =
                    service.GetRaceParticipants(race.Id);

                foreach (Participation p in participants)
                {
                    clbParticipants.Items.Add(p, false);
                }

                btnSave.Enabled =
                    clbParticipants.Items.Count > 0;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // Guardar el evento
        private void SaveEvent(object sender, EventArgs e)
        {
            try
            {
                Race race = cmbRaces.SelectedItem as Race;

                if (race == null)
                    throw new ServiceException(
                        "Debe seleccionar una carrera.");

                // Obtener los identificadores seleccionados
                var participationIds =
                    clbParticipants.CheckedItems
                        .Cast<Participation>()
                        .Select(p => p.Id)
                        .ToList();

                // Invocar la capa lógica
                service.AddEvent(
                    race.Id,
                    txtDescription.Text,
                    (int)nudLap.Value,
                    dtpTimeStamp.Value,
                    (IncidentType)cmbIncidentType.SelectedItem,
                    participationIds
                );

                MessageBox.Show(
                    "El evento se ha registrado correctamente.",
                    "Evento registrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ServiceException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                ShowError("Error inesperado: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}