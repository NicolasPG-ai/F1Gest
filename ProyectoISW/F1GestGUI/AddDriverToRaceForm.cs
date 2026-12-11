using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Services;
using F1Gest.Entities;

namespace F1GestGUI
{
    public partial class AddDriverToRaceForm : F1GestFormBase
    {
        public AddDriverToRaceForm()
        {
            InitializeComponent();
        }

        public AddDriverToRaceForm(IF1GestService service)
            : base(service)
        {
            InitializeComponent();

            // Asociar los eventos no asociados en el diseñador
            cmbRace.SelectedIndexChanged += RaceChanged;
            lstEligibleDrivers.SelectedIndexChanged += DriverSelectionChanged;
            btnRegister.Click += RegisterDriver;
            btnClose.Click += CloseForm;
        }

        // Cargar las carreras al abrir el formulario
        private void AddDriverToRaceForm_Load(object sender, EventArgs e)
        {
            if (service == null)
                return;

            try
            {
                cmbRace.Format += (s, args) =>
                {
                    if (args.ListItem is Race race)
                        args.Value = $"{race.Date:dd/MM/yyyy} - {race.Circuit.Name}";
                };

                cmbRace.FormattingEnabled = true;

                lstEligibleDrivers.DisplayMember = "Name";
                lstRegisteredDrivers.DisplayMember = "Name";

                cmbRace.DataSource = service.GetScheduledRaces().ToList();

                RefreshDrivers();
            }
            catch (ServiceException ex)
            {
                ShowError(ex.Message);
            }
        }

        // Actualizar las listas al cambiar de carrera
        private void RaceChanged(object sender, EventArgs e)
        {
            try
            {
                RefreshDrivers();
            }
            catch (ServiceException ex)
            {
                ShowError(ex.Message);
            }
        }

        // Recuperar los pilotos de la carrera seleccionada
        private void RefreshDrivers()
        {
            lstEligibleDrivers.DataSource = null;
            lstRegisteredDrivers.DataSource = null;

            lstEligibleDrivers.Items.Clear();
            lstRegisteredDrivers.Items.Clear();

            if (cmbRace.SelectedItem is Race race)
            {
                lstEligibleDrivers.DataSource =
                    service.GetEligibleDrivers(race.Id).ToList();

                lstEligibleDrivers.DisplayMember = "Name";

                lstRegisteredDrivers.DataSource =
                    service.GetRegisteredDrivers(race.Id).ToList();

                lstRegisteredDrivers.DisplayMember = "Name";
            }

            lstEligibleDrivers.ClearSelected();
            lstRegisteredDrivers.ClearSelected();

            UpdateButtons();
        }

        // Selección de un piloto inscribible
        private void DriverSelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        // Selección de un piloto inscrito
        private void lstRegisteredDrivers_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        // Habilitar o deshabilitar los botones
        private void UpdateButtons()
        {
            btnRegister.Enabled =
                cmbRace.SelectedItem is Race &&
                lstEligibleDrivers.SelectedItem is Driver;

            btnRemove.Enabled =
                cmbRace.SelectedItem is Race &&
                lstRegisteredDrivers.SelectedItem is Driver;
        }

        // Inscribir piloto
        private void RegisterDriver(object sender, EventArgs e)
        {
            ChangeRegistration(true);
        }

        // Quitar piloto
        private void button1_Click(object sender, EventArgs e)
        {
            ChangeRegistration(false);
        }

        // Ejecutar la inscripción o eliminación
        private void ChangeRegistration(bool register)
        {
            Race race = cmbRace.SelectedItem as Race;

            Driver driver = register
                ? lstEligibleDrivers.SelectedItem as Driver
                : lstRegisteredDrivers.SelectedItem as Driver;

            if (race == null || driver == null)
                return;

            try
            {
                service.SetRaceRegistration(
                    race.Id, driver.Code, register);

                RefreshDrivers();
            }
            catch (ServiceException ex)
            {
                ShowError(ex.Message);
            }
        }

        // Mostrar errores de la lógica de negocio
        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Cerrar el formulario
        private void CloseForm(object sender, EventArgs e)
        {
            Close();
        }
    }
}