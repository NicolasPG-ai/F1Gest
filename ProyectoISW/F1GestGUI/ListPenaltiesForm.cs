
using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class ListPenaltiesForm : Form
    {
        private readonly IF1GestService service;

        public ListPenaltiesForm()
        {
            InitializeComponent();
        }

        public ListPenaltiesForm(IF1GestService service) : this()
        {
            this.service = service;

            // Asociar los eventos
            this.Load += ListPenaltiesForm_Load;
            btnConsult.Click += BtnConsult_Click;
            btnClose.Click += BtnClose_Click;
            cmbRaces.SelectedIndexChanged += CmbRaces_SelectedIndexChanged;
        }

        // Cargar el formulario
        private void ListPenaltiesForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            LoadRaces();
        }

        // Configurar las columnas de la tabla
        private void ConfigureGrid()
        {
            dgvPenalties.Columns.Clear();
            dgvPenalties.AutoGenerateColumns = false;

            dgvPenalties.Columns.Add("Lap", "Vuelta");
            dgvPenalties.Columns.Add("TimeStamp", "Instante");
            dgvPenalties.Columns.Add("Driver", "Piloto");
            dgvPenalties.Columns.Add("Description", "Descripción");
            dgvPenalties.Columns.Add("Application", "Aplicación");
            dgvPenalties.Columns.Add("Type", "Tipo de castigo");
            dgvPenalties.Columns.Add("Served", "Cumplido en carrera");

            // Distribuir el espacio de las columnas
            dgvPenalties.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPenalties.Columns["Lap"].FillWeight = 45;
            dgvPenalties.Columns["TimeStamp"].FillWeight = 125;
            dgvPenalties.Columns["Driver"].FillWeight = 55;
            dgvPenalties.Columns["Description"].FillWeight = 180;
            dgvPenalties.Columns["Application"].FillWeight = 85;
            dgvPenalties.Columns["Type"].FillWeight = 110;
            dgvPenalties.Columns["Served"].FillWeight = 100;

            // Mantener el orden cronológico del servicio
            foreach (DataGridViewColumn column in dgvPenalties.Columns)
            {
                column.SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            dgvPenalties.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvPenalties.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }

        // Obtener todas las carreras disponibles
        private void LoadRaces()
        {
            btnConsult.Enabled = false;

            try
            {
                var races = service.GetAllRaces()
                    .Select(r => new
                    {
                        Id = r.Id,
                        Display = r.Circuit.Name + " - "
                            + r.Date.ToString("dd/MM/yyyy")
                    })
                    .ToList();

                cmbRaces.DisplayMember = "Display";
                cmbRaces.ValueMember = "Id";
                cmbRaces.DataSource = races;
                cmbRaces.SelectedIndex = -1;

                if (races.Count == 0)
                {
                    MessageBox.Show(
                        "No hay carreras disponibles.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las carreras: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Limpiar los resultados al cambiar de carrera
        private void CmbRaces_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            dgvPenalties.Rows.Clear();
            lblTotal.Text = "Total de sanciones: 0";
            btnConsult.Enabled = cmbRaces.SelectedIndex >= 0;
        }

        // Consultar las sanciones de la carrera seleccionada
        private void BtnConsult_Click(object sender, EventArgs e)
        {
            if (!(cmbRaces.SelectedValue is int raceId))
            {
                MessageBox.Show(
                    "Selecciona una carrera.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            dgvPenalties.Rows.Clear();
            lblTotal.Text = "Total de sanciones: 0";

            try
            {
                var penalties = service.GetRacePenalties(raceId)
                    .ToList();

                foreach (Penalty p in penalties)
                {
                    dgvPenalties.Rows.Add(
                        p.NotedEvent.Lap,
                        p.NotedEvent.TimeStamp.ToString(
                            "dd/MM/yyyy HH:mm:ss"),
                        p.Participation.Contract.Driver.Code,
                        p.NotedEvent.Description,
                        p.Application.ToString(),
                        p.Type.ToString(),
                        p.ServedDuringRace ? "Sí" : "No"
                    );
                }

                lblTotal.Text =
                    "Total de sanciones: " + penalties.Count;

                if (penalties.Count == 0)
                {
                    MessageBox.Show(
                        "No hay pilotos sancionados en esta carrera.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (ServiceException ex)
            {
                dgvPenalties.Rows.Clear();

                MessageBox.Show(
                    ex.Message,
                    "Error de negocio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                dgvPenalties.Rows.Clear();

                MessageBox.Show(
                    "Error inesperado: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Cerrar el formulario
        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
