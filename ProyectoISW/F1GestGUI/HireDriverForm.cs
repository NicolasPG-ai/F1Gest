using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class HireDriverForm : Form
    {
        private readonly IF1GestService service;

        public HireDriverForm()
        {
            InitializeComponent();
        }

        public HireDriverForm(IF1GestService service) : this()
        {
            this.service = service;

            this.Load += HireDriverForm_Load;
            btnNewDriver.Click += BtnNewDriver_Click;
            btnHire.Click += BtnHire_Click;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void HireDriverForm_Load(object sender, EventArgs e)
        {
            try
            {
                lstTeams.DisplayMember = "Name";
                lstTeams.ValueMember = "Name";
                lstTeams.DataSource = service.GetAllTeams().ToList();

                cmbRole.DataSource = Enum.GetValues(typeof(DriverRole))
                    .Cast<DriverRole>()
                    .ToList();

                dtpStart.Value = DateTime.Today;
                dtpEnd.Value = DateTime.Today.AddYears(1);

                LoadFreeDrivers();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFreeDrivers()
        {
            var drivers = service.GetFreeDriversToday()
                .Select(d => new
                {
                    Code = d.Code,
                    Display = d.Code + " - " + d.Name + " (" + d.Number + ")"
                })
                .ToList();

            lstDrivers.DataSource = null;
            lstDrivers.DisplayMember = "Display";
            lstDrivers.ValueMember = "Code";
            lstDrivers.DataSource = drivers;
        }

        private void BtnNewDriver_Click(object sender, EventArgs e)
        {
            using (var form = new NewDriverForm(service))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        LoadFreeDrivers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al recargar los pilotos: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnHire_Click(object sender, EventArgs e)
        {
            if (lstTeams.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un equipo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lstDrivers.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un piloto sin equipo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string teamName = (string)lstTeams.SelectedValue;
            string driverCode = (string)lstDrivers.SelectedValue;
            DateTime start = dtpStart.Value.Date;
            DateTime endContract = dtpEnd.Value.Date;
            DriverRole role = (DriverRole)cmbRole.SelectedItem;

            try
            {
                service.HireDriver(driverCode, teamName, start, endContract, role);

                MessageBox.Show("Piloto " + driverCode + " contratado por " + teamName + ".",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadFreeDrivers();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}