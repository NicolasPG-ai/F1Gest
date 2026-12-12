
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class ListPenaltiesForm : F1GestFormBase
    {
        private bool loadingRaces = false;

        public ListPenaltiesForm()
        {
            InitializeComponent();
        }

        public ListPenaltiesForm(IF1GestService service) : base(service)
        {
            InitializeComponent();

            this.Load += ListPenaltiesForm_Load;
            btnConsult.Click += BtnConsult_Click;
            btnClose.Click += BtnClose_Click;
            cmbRaces.SelectedIndexChanged += CmbRaces_SelectedIndexChanged;
        }

        private void ListPenaltiesForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            LoadRaces();
        }

        // Configurar la tabla y su origen de datos
        private void ConfigureGrid()
        {
            dgvPenalties.Columns.Clear();
            dgvPenalties.AutoGenerateColumns = false;

            AddColumn("Lap", "Vuelta", 45);
            AddColumn("TimeStamp", "Instante", 125);
            AddColumn("Driver", "Piloto", 55);
            AddColumn("Description", "Descripción", 180);
            AddColumn("Application", "Aplicación", 85);
            AddColumn("Type", "Tipo de castigo", 110);
            AddColumn("Served", "Cumplido en carrera", 100);

            dgvPenalties.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPenalties.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvPenalties.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvPenalties.DataSource = bsPenalties;
        }

        // Crear una columna vinculada a una propiedad
        private void AddColumn(string name, string header, float weight)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            column.Name = name;
            column.HeaderText = header;
            column.DataPropertyName = name;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

            dgvPenalties.Columns.Add(column);
        }

        // Cargar las carreras disponibles
        private void LoadRaces()
        {
            loadingRaces = true;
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

                ClearResults();

                if (races.Count == 0)
                {
                    MessageBox.Show(this,
                        "No hay carreras disponibles.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Error al cargar las carreras: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                loadingRaces = false;
                btnConsult.Enabled = cmbRaces.SelectedIndex >= 0;
            }
        }

        // Limpiar los resultados
        private void ClearResults()
        {
            bsPenalties.DataSource = null;
            lblTotal.Text = "Total de sanciones: 0";
        }

        // Consultar automáticamente al seleccionar una carrera
        private void CmbRaces_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (loadingRaces)
                return;

            ClearResults();

            btnConsult.Enabled = cmbRaces.SelectedIndex >= 0;

            if (btnConsult.Enabled)
                LoadPenalties(false);
        }

        // Permitir también actualizar mediante el botón Consultar
        private void BtnConsult_Click(object sender, EventArgs e)
        {
            LoadPenalties(true);
        }

        // Obtener y vincular las sanciones
        private void LoadPenalties(bool showEmptyMessage)
        {
            if (!(cmbRaces.SelectedValue is int raceId))
                return;

            ClearResults();

            try
            {
                var penalties = service.GetRacePenalties(raceId)
                    .ToList();

                BindingList<object> bindingList =
                    new BindingList<object>();

                foreach (Penalty p in penalties)
                {
                    bindingList.Add(new
                    {
                        Lap = p.NotedEvent.Lap,

                        TimeStamp = p.NotedEvent.TimeStamp
                            .ToString("dd/MM/yyyy HH:mm:ss"),

                        Driver = p.Participation.Contract.Driver.Code,

                        Description = p.NotedEvent.Description,

                        Application = p.Application.ToString(),

                        Type = p.Type.ToString(),

                        Served = p.ServedDuringRace ? "Sí" : "No"
                    });
                }

                bsPenalties.DataSource = bindingList;

                lblTotal.Text =
                    "Total de sanciones: " + bindingList.Count;

                if (bindingList.Count == 0 && showEmptyMessage)
                {
                    MessageBox.Show(this,
                        "No hay pilotos sancionados en esta carrera.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (ServiceException ex)
            {
                ClearResults();

                MessageBox.Show(this,
                    ex.Message,
                    "Error de negocio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                ClearResults();

                MessageBox.Show(this,
                    "Error inesperado: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
