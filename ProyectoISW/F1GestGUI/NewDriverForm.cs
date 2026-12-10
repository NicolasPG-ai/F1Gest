using System;
using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class NewDriverForm : Form
    {
        private readonly IF1GestService service;

        public NewDriverForm()
        {
            InitializeComponent();
        }

        public NewDriverForm(IF1GestService service) : this()
        {
            this.service = service;

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string code = txtCode.Text.Trim();
            string nationality = txtNationality.Text.Trim();
            int number = (int)nudNumber.Value;

            if (name == "" || code == "" || nationality == "")
            {
                MessageBox.Show("Rellena el nombre completo, el código y la nacionalidad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                service.CreateDriver(code, name, nationality, number);

                MessageBox.Show("Piloto " + name + " creado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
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