namespace F1GestGUI
{
    partial class ListPenaltiesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRace = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.cmbRaces = new System.Windows.Forms.ComboBox();
            this.btnConsult = new System.Windows.Forms.Button();
            this.dgvPenalties = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.bsPenalties = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPenalties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsPenalties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(260, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(556, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Listado de pilotos sancionados";
            this.lblTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblRace
            // 
            this.lblRace.AutoSize = true;
            this.lblRace.Location = new System.Drawing.Point(25, 85);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(55, 16);
            this.lblRace.TabIndex = 1;
            this.lblRace.Text = "Carrera:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(25, 470);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(135, 16);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Total de sanciones: 0";
            // 
            // cmbRaces
            // 
            this.cmbRaces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaces.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRaces.FormattingEnabled = true;
            this.cmbRaces.Location = new System.Drawing.Point(105, 80);
            this.cmbRaces.Name = "cmbRaces";
            this.cmbRaces.Size = new System.Drawing.Size(680, 33);
            this.cmbRaces.TabIndex = 3;
            // 
            // btnConsult
            // 
            this.btnConsult.Location = new System.Drawing.Point(810, 77);
            this.btnConsult.Name = "btnConsult";
            this.btnConsult.Size = new System.Drawing.Size(190, 35);
            this.btnConsult.TabIndex = 4;
            this.btnConsult.Text = "Consultar";
            this.btnConsult.UseVisualStyleBackColor = true;
            // 
            // dgvPenalties
            // 
            this.dgvPenalties.AllowUserToAddRows = false;
            this.dgvPenalties.AllowUserToDeleteRows = false;
            this.dgvPenalties.AllowUserToResizeRows = false;
            this.dgvPenalties.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPenalties.BackgroundColor = System.Drawing.Color.White;
            this.dgvPenalties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPenalties.Location = new System.Drawing.Point(25, 130);
            this.dgvPenalties.MultiSelect = false;
            this.dgvPenalties.Name = "dgvPenalties";
            this.dgvPenalties.ReadOnly = true;
            this.dgvPenalties.RowHeadersVisible = false;
            this.dgvPenalties.RowHeadersWidth = 51;
            this.dgvPenalties.RowTemplate.Height = 24;
            this.dgvPenalties.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPenalties.Size = new System.Drawing.Size(975, 320);
            this.dgvPenalties.TabIndex = 5;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(880, 460);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Cerrar";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // ListPenaltiesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1032, 503);
            this.Controls.Add(this.dgvPenalties);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnConsult);
            this.Controls.Add(this.cmbRaces);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblRace);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ListPenaltiesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "F1Gest - Listado de sanciones";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPenalties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsPenalties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.ComboBox cmbRaces;
        private System.Windows.Forms.Button btnConsult;
        private System.Windows.Forms.DataGridView dgvPenalties;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.BindingSource bsPenalties;
    }
}