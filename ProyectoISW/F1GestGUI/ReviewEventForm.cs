using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Services;
using F1Gest.Entities;

namespace F1GestGUI
{
    public partial class ReviewEventForm : F1GestFormBase
    {
        private bool loadingEvents = false;

        public ReviewEventForm()
        {
            InitializeComponent();
        }

        public ReviewEventForm(IF1GestService service)
            : base(service)
        {
            InitializeComponent();

            // Asociar eventos
            Load += ReviewEventForm_Load;

            cmbRaces.SelectedIndexChanged += RaceChanged;

            dgvEvents.SelectionChanged += EventSelectionChanged;

            btnInvestigate.Click += (s, e) =>
                ReviewSelectedEvent(UnderInvestigation.Yes);

            btnNotInvestigate.Click += (s, e) =>
                ReviewSelectedEvent(UnderInvestigation.NotNecessary);

            btnCancel.Click += (s, e) => Close();
        }

        // Cargar formulario
        private void ReviewEventForm_Load(
            object sender, EventArgs e)
        {
            try
            {
                // Configurar la representación de carreras
                cmbRaces.FormattingEnabled = true;

                cmbRaces.Format += (s, args) =>
                {
                    if (args.ListItem is Race race)
                    {
                        args.Value =
                            $"{race.Date:dd/MM/yyyy} - {race.Circuit.Name}";
                    }
                };

                // Configurar la tabla
                dgvEvents.AutoGenerateColumns = false;
                dgvEvents.ReadOnly = true;
                dgvEvents.AllowUserToAddRows = false;
                dgvEvents.AllowUserToDeleteRows = false;
                dgvEvents.MultiSelect = false;
                dgvEvents.RowHeadersVisible = false;

                dgvEvents.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvEvents.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvEvents.Columns.Clear();

                dgvEvents.Columns.Add(
                    "colLap", "Vuelta");

                dgvEvents.Columns.Add(
                    "colTimeStamp", "Fecha y hora");

                dgvEvents.Columns.Add(
                    "colIncidentType", "Incidente");

                ClearDetails();

                // Cargar carreras
                cmbRaces.Items.Clear();

                cmbRaces.Items.AddRange(
                    service.GetAllRaces()
                        .Cast<object>()
                        .ToArray()
                );

                if (cmbRaces.Items.Count > 0)
                    cmbRaces.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // Cambiar de carrera
        private void RaceChanged(object sender, EventArgs e)
        {
            ReloadEvents();
        }

        // Cargar eventos pendientes de revisión
        private void ReloadEvents()
        {
            loadingEvents = true;

            try
            {
                dgvEvents.Rows.Clear();
                ClearDetails();

                Race race = cmbRaces.SelectedItem as Race;

                if (race == null)
                    return;

                var events =
                    service.GetPendingReviewEvents(race.Id);

                foreach (Noted noted in events)
                {
                    int index = dgvEvents.Rows.Add(
                        noted.Lap,
                        noted.TimeStamp.ToString(
                            "dd/MM/yyyy HH:mm:ss"),
                        noted.IncidentType.ToString()
                    );

                    // Asociar cada fila al objeto completo
                    dgvEvents.Rows[index].Tag = noted;
                }
            }
            catch (Exception ex)
            {
                dgvEvents.Rows.Clear();
                ShowError(ex.Message);
            }
            finally
            {
                dgvEvents.ClearSelection();
                dgvEvents.CurrentCell = null;
                loadingEvents = false;

                ClearDetails();
            }
        }

        // Obtener el evento seleccionado
        private Noted GetSelectedEvent()
        {
            if (dgvEvents.SelectedRows.Count != 1)
                return null;

            return dgvEvents.SelectedRows[0].Tag as Noted;
        }

        // Mostrar los datos del evento seleccionado
        private void EventSelectionChanged(
            object sender, EventArgs e)
        {
            if (loadingEvents)
                return;

            ClearDetails();

            Noted noted = GetSelectedEvent();

            if (noted == null)
                return;

            try
            {
                txtDescription.Text = noted.Description;

                txtParticipants.Text = string.Join(
                    ", ",
                    noted.InvolvedParticipants.Select(p =>
                        $"{p.Contract.Driver.Code} - " +
                        $"{p.Contract.Driver.Name}")
                );

                btnInvestigate.Enabled = true;
                btnNotInvestigate.Enabled = true;
            }
            catch (Exception ex)
            {
                ClearDetails();
                ShowError(ex.Message);
            }
        }

        // Revisar el evento seleccionado
        private void ReviewSelectedEvent(
            UnderInvestigation decision)
        {
            try
            {
                Noted noted = GetSelectedEvent();

                if (noted == null)
                {
                    throw new ServiceException(
                        "Debe seleccionar un evento.");
                }

                service.ReviewEvent(noted.Id, decision);
            }
            catch (ServiceException ex)
            {
                ShowError(ex.Message);
                return;
            }
            catch (Exception ex)
            {
                ShowError("Error inesperado: " + ex.Message);
                return;
            }

            string message =
                decision == UnderInvestigation.Yes
                ? "El evento queda pendiente de investigación."
                : "El evento no requiere investigación.";

            MessageBox.Show(
                message,
                "Evento revisado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Actualizar los eventos pendientes
            ReloadEvents();
        }

        // Limpiar los detalles de la pantalla
        private void ClearDetails()
        {
            txtDescription.Clear();
            txtParticipants.Clear();

            btnInvestigate.Enabled = false;
            btnNotInvestigate.Enabled = false;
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